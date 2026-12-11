using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class RealisticSkateboardController : MonoBehaviour, InputSystem_Actions.ISkateboardActions
{
    #region Animation
    private Animator _animator;
    private const string ANIMATOR_LEAN_PARAM_KEY = "Lean";
    private const string ANIMATOR_PUMP_PARAM_KEY = "Pump";
    public const string ANIMATOR_PUSH_PARAM_KEY = "Push";
    public const string ANIMATOR_BRAKE_PARAM_KEY = "Brake";
    private const string ANIMATOR_OLLIE_PARAM_KEY = "Ollie";

    private readonly int _animatorLeanParamHash = Animator.StringToHash(ANIMATOR_LEAN_PARAM_KEY);
    private readonly int _animatorPumpParamHash = Animator.StringToHash(ANIMATOR_PUMP_PARAM_KEY);
    private readonly int _animatorPushParamHash = Animator.StringToHash(ANIMATOR_PUSH_PARAM_KEY);
    private readonly int _animatorBrakeParamHash = Animator.StringToHash(ANIMATOR_BRAKE_PARAM_KEY);
    private readonly int _animatorOllieParamHash = Animator.StringToHash(ANIMATOR_OLLIE_PARAM_KEY);
    #endregion

    [Header("References")]
    [SerializeField] private Rigidbody _deckRigidBody;
    [SerializeField] private TruckEntry[] _truckEntries = new TruckEntry[2];
    [SerializeField] private SkateboardWheelController[] _wheelControls;

    public enum TruckRotationDirection
    {
        Normal = 1,
        Reversed = -1
    }

    [Serializable]
    private class TruckEntry
    {
        public Rigidbody Hanger;

        [Tooltip("Normal = turn opposite the lean, Reversed = flip the turn")]
        public TruckRotationDirection RotationDirection;

        [HideInInspector] public Quaternion BaseLocalRotation;
    }

    [Header("Inputs")]
    private InputSystem_Actions _actions;
    private InputSystem_Actions.SkateboardActions _skateboardActions;
    private bool _isPushing = false;
    private bool _isBraking = false;
    private bool _isOllieing = false;
    private float _pumpInput = 0f;
    private float _leanInput = 0f;

    [Header("Push")]
    [SerializeField] private float _pushDelta = 5f;     // m/s, about 18km/h gained per push with each hold of W or Up arrow key
    [SerializeField] private float _maxSpeed = 14f;     // m/s, about 50 km/h
    private bool _pushPending;
    private float _pendingPushDirection;

    [Header("Lean")]
    [Range(3f, 10f)]
    [SerializeField] private float _maxLeanAngle = 8f;      // degree
    [SerializeField] private float _leanTorqueStrength = 30f; // rad/s²
    [SerializeField] private float _leanDamping = 7f;      // resists roll spin so the deck doesn't wobble
    [SerializeField] private float _leanSmoothing = 4f;      // higher = snappier input response
    private float _smoothedLean;

    [Space(16)]

    [Tooltip("Maximum yaw in degrees at full lean")]
    [Range(8, 15)]
    [SerializeField] private float _truckMaxAngle = 15f;     // degree
    [SerializeField] private float _truckTorqueStrength = 30f; // rad/s²
    [SerializeField] private float _truckTorqueDamping = 20f;

    [Header("Ollie")]
    [SerializeField] private float _ollieTailPopImpulse = 50f; // Kg·m²/s
    [SerializeField] private float _ollieNoseStabilizeImpulse = 5f; // Kg·m²/s
    [SerializeField] private float _ollieNoseStabilizeDelay = 0.2f;
    [SerializeField] private Vector3 _ollieTailOffset = new(0f, 0.21f, -3.2f); // Almost edge of the deck's tail
    [SerializeField] private Vector3 _ollieNoseOffset = new(0f, 0f, 1.2f); // Near center of the mess of the deck
    private bool _ollieActive;
    private bool _ollieNoseStabilizeDone;
    private float _ollieTimer;

    [Header("Respawn")]
    [SerializeField] private float _respawnSmoothDuration = 0.7f;
    [SerializeField] private float _respawnHeightOffset = 2f; // Unity distance unit, each unit about meter

    private bool _isGrounded
    {
        get
        {
            foreach (var wheel in _wheelControls)
            {
                if (wheel != null && wheel.IsGrounded)
                    return true;
            }

            return false;
        }
    }

    private void Awake()
    {
        InitializeInputActions();

        _animator = GetComponent<Animator>();

        for (int i = 0; _truckEntries != null && i < _truckEntries.Length; i++)
        {
            var truckEntry = _truckEntries[i];

            if (truckEntry == null || truckEntry.Hanger == null || _deckRigidBody == null)
                continue;

            truckEntry.BaseLocalRotation = Quaternion.Inverse(_deckRigidBody.rotation) * truckEntry.Hanger.rotation;
        }
    }

    private void OnDestroy()
    {
        if (_actions == null)
            return;

        _skateboardActions.RemoveCallbacks(this);
        _actions.Dispose();
        _actions = null;
    }

    private void OnEnable()
    {
        InitializeInputActions();

        if (_animator == null)
            _animator = GetComponent<Animator>();

        if (_actions != null)
            _skateboardActions.Enable();
    }

    private void OnDisable()
    {
        if (_actions != null)
            _skateboardActions.Disable();

        _pumpInput = 0;
        _leanInput = 0;
        _isOllieing = false;
        _isBraking = false;
        _isPushing = false;
    }

    private void FixedUpdate()
    {
        DoPump();
        DoLean();
        SteerTrucks();
        DoOllie();
    }

    private void OnDrawGizmosSelected()
    {
        DrawOllieGizmos();
    }

    private void DrawOllieGizmos()
    {
        if (_deckRigidBody == null) return;

        Vector3 center = _deckRigidBody.worldCenterOfMass;
        Vector3 tailPosition = GetDeckCenterOfMassOffsetPosition(_ollieTailOffset);
        Vector3 nosePosition = GetDeckCenterOfMassOffsetPosition(_ollieNoseOffset);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(tailPosition, 0.04f);
        Gizmos.DrawLine(center, tailPosition);

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(nosePosition, 0.04f);
        Gizmos.DrawLine(center, nosePosition);
    }

    private void InitializeInputActions()
    {
        if (_actions != null)
            return;

        _actions = new InputSystem_Actions();
        _skateboardActions = _actions.Skateboard;
        _skateboardActions.AddCallbacks(this);
    }

    private Vector3 GetDeckCenterOfMassOffsetPosition(Vector3 offset)
    {
        if (_deckRigidBody == null)
            return Vector3.zero;

        return _deckRigidBody.worldCenterOfMass + _deckRigidBody.transform.TransformDirection(offset);
    }

    public void OnPump(InputAction.CallbackContext context)
    {
        _pumpInput = context.ReadValue<float>();

        _animator.SetFloat(_animatorPumpParamHash, _pumpInput);

        if (context.performed && Mathf.Abs(_pumpInput) > 0f)
        {
            _pushPending = true;
            _pendingPushDirection = Mathf.Sign(_pumpInput);

            if (_pendingPushDirection > 0f)
            {
                _isPushing = true;
                _isBraking = false;

                _animator.SetTrigger(_animatorPushParamHash);
            }
            else
            {
                _isBraking = true;
                _isPushing = false;

                _animator.SetTrigger(_animatorBrakeParamHash);
            }
        }
        else if (context.canceled)
        {
            _isBraking = false;
            _isPushing = false;

            _animator.ResetTrigger(_animatorPushParamHash);
            _animator.ResetTrigger(_animatorBrakeParamHash);
        }
    }

    public void OnLean(InputAction.CallbackContext context)
    {
        _leanInput = context.ReadValue<float>();

        _animator.SetFloat(_animatorLeanParamHash, _leanInput);
    }

    public void OnOllie(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            _isOllieing = true;
            _animator.SetTrigger(_animatorOllieParamHash);
        }
        else if (context.canceled)
        {
            _isOllieing = false;
            _animator.ResetTrigger(_animatorOllieParamHash);
        }
    }

    public void DoPump()
    {
        if (!_pushPending || _deckRigidBody == null || !_isGrounded)
            return;

        _pushPending = false;

        var forward = Vector3.ProjectOnPlane(
            _deckRigidBody.transform.forward,
            Vector3.up
        ).normalized;

        float speedInPushDirection = Vector3.Dot(_deckRigidBody.linearVelocity, forward) * _pendingPushDirection;

        if (speedInPushDirection >= _maxSpeed)
            return;

        float dv = Mathf.Min(_pushDelta, _maxSpeed - speedInPushDirection);

        _deckRigidBody.AddForce(
            _pendingPushDirection * dv * forward,
            ForceMode.VelocityChange
        );
    }

    public void DoLean()
    {
        if (_deckRigidBody == null || !_isGrounded)
            return;

        float interpolationFactor = 1f - Mathf.Exp(-_leanSmoothing * Time.fixedDeltaTime);
        _smoothedLean = Mathf.Lerp(_smoothedLean, _leanInput, interpolationFactor);

        var rollAxis = _deckRigidBody.transform.forward;

        float currentTilt = _deckRigidBody.transform.right.y;
        float targetTilt = Mathf.Sin(-_smoothedLean * _maxLeanAngle * Mathf.Deg2Rad);

        float tiltError = targetTilt - currentTilt;

        var torque = rollAxis * (tiltError * _leanTorqueStrength);

        var rollSpin = Vector3.Project(_deckRigidBody.angularVelocity, rollAxis);
        torque -= rollSpin * _leanDamping;

        _deckRigidBody.AddTorque(torque, ForceMode.Acceleration);
    }

    public void DoOllie()
    {
        if (_deckRigidBody == null || !_isGrounded)
            return;

        if (_isOllieing && !_ollieActive)
        {
            _ollieActive = true;
            _ollieNoseStabilizeDone = false;
            _ollieTimer = 0f;

            var tailPopPosition = GetDeckCenterOfMassOffsetPosition(_ollieTailOffset);

            _deckRigidBody.AddForceAtPosition(
                Vector3.down * _ollieTailPopImpulse,
                tailPopPosition,
                ForceMode.Impulse
            );
        }

        if (!_ollieActive)
            return;

        _ollieTimer += Time.fixedDeltaTime;

        if (!_ollieNoseStabilizeDone && _ollieTimer >= _ollieNoseStabilizeDelay)
        {
            Vector3 noseStabilizePosition = GetDeckCenterOfMassOffsetPosition(_ollieNoseOffset);

            _deckRigidBody.AddForceAtPosition(
                Vector3.down * _ollieNoseStabilizeImpulse,
                noseStabilizePosition,
                ForceMode.Impulse
            );

            _ollieNoseStabilizeDone = true;
        }

        if (!_isOllieing)
            _ollieActive = false;
    }

    private void SteerTrucks()
    {
        if (_deckRigidBody == null || !_isGrounded)
            return;

        for (int i = 0; _truckEntries != null && i < _truckEntries.Length; i++)
        {
            var truckEntry = _truckEntries[i];
            var hanger = truckEntry?.Hanger;
            if (truckEntry?.Hanger == null)
                continue;

            float angle = _smoothedLean * _truckMaxAngle * (float)truckEntry.RotationDirection;
            angle = Mathf.Clamp(angle, -_truckMaxAngle, _truckMaxAngle);

            var deckForward = Vector3.ProjectOnPlane(_deckRigidBody.transform.forward, Vector3.up);
            if (deckForward.sqrMagnitude < 0.0001f)
                deckForward = _deckRigidBody.transform.up;

            var levelDeckRotation = Quaternion.LookRotation(deckForward.normalized, Vector3.up);
            var yaw = Quaternion.AngleAxis(angle, Vector3.up);
            var target = levelDeckRotation * truckEntry.BaseLocalRotation * yaw;

            var delta = target * Quaternion.Inverse(hanger.rotation);
            delta.ToAngleAxis(out float errorDeg, out Vector3 errorAxis);

            if (errorDeg > 180f)
                errorDeg -= 360f;

            if (float.IsNaN(errorAxis.x) || errorAxis.sqrMagnitude < 0.0001f)
                continue;

            var torque = errorAxis.normalized * (errorDeg * Mathf.Deg2Rad * _truckTorqueStrength);
            torque -= hanger.angularVelocity * _truckTorqueDamping;

            hanger.AddTorque(torque, ForceMode.Acceleration);
        }
    }

    public void Respawn()
    {
        if (_deckRigidBody == null || _isGrounded) return;

        var deckForward = Vector3.ProjectOnPlane(_deckRigidBody.transform.forward, Vector3.up);

        if (deckForward.sqrMagnitude < 0.001f)
            deckForward = Vector3.forward;

        var targetPosition = _deckRigidBody.position + Vector3.up * _respawnHeightOffset;

        var targetRotation = Quaternion.LookRotation(deckForward, Vector3.up);

        StartCoroutine(MoveTo(targetPosition, targetRotation));
    }


    private IEnumerator MoveTo(Vector3 targetPosition, Quaternion targetRotation)
    {
        _deckRigidBody.isKinematic = true;

        var startPosition = _deckRigidBody.position;
        var startRotation = _deckRigidBody.rotation;
        float elapsedTime = 0f;

        while (elapsedTime < _respawnSmoothDuration)
        {
            float t = elapsedTime / _respawnSmoothDuration;

            var smoothTargetPosition = Vector3.Lerp(startPosition, targetPosition, t);
            var smoothTargetRotation = Quaternion.Slerp(startRotation, targetRotation, t);

            _deckRigidBody.MovePosition(smoothTargetPosition);
            _deckRigidBody.MoveRotation(smoothTargetRotation);

            elapsedTime += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        _deckRigidBody.MovePosition(targetPosition);
        _deckRigidBody.MoveRotation(targetRotation);
        _deckRigidBody.isKinematic = false;
        _deckRigidBody.linearVelocity = Vector3.zero;
        _deckRigidBody.angularVelocity = Vector3.zero;
    }
}
