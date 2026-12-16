using System;
using System.Collections;
using UnityEngine;

namespace Overboard.Skateboard
{
    [RequireComponent(typeof(Animator))]
    public abstract class BaseSkateboardController : MonoBehaviour, ISkateboardController
    {
        #region Animation
        protected Animator _animator;
        protected const string ANIMATOR_LEAN_PARAM_KEY = "Lean";
        protected const string ANIMATOR_PUMP_PARAM_KEY = "Pump";
        protected const string ANIMATOR_PUSH_PARAM_KEY = "Push";
        protected const string ANIMATOR_BRAKE_PARAM_KEY = "Brake";
        protected const string ANIMATOR_OLLIE_PARAM_KEY = "Ollie";

        protected readonly int _animatorLeanParamHash = Animator.StringToHash(ANIMATOR_LEAN_PARAM_KEY);
        protected readonly int _animatorPumpParamHash = Animator.StringToHash(ANIMATOR_PUMP_PARAM_KEY);
        protected readonly int _animatorPushParamHash = Animator.StringToHash(ANIMATOR_PUSH_PARAM_KEY);
        protected readonly int _animatorBrakeParamHash = Animator.StringToHash(ANIMATOR_BRAKE_PARAM_KEY);
        protected readonly int _animatorOllieParamHash = Animator.StringToHash(ANIMATOR_OLLIE_PARAM_KEY);
        #endregion

        [Header("References")]
        [SerializeField] protected Rigidbody _deckRigidBody;
        [SerializeField] protected SkateboardTruckEntry[] _truckEntries = new SkateboardTruckEntry[2];
        [SerializeField] protected SkateboardWheelController[] _wheelControls;

        [Header("Inputs")]
        protected bool _isPushing = false;
        protected bool _isBraking = false;
        protected bool _isOllieing = false;
        protected float _pumpInput = 0f;
        protected float _leanInput = 0f;

        [Header("Push")]
        /// <summary>Speed gained per push, in m/s (about 18 km/h per push with each hold of W or Up arrow key).</summary>
        [SerializeField] protected float _pushDelta = 5f;
        /// <summary>Top speed, in m/s (about 50 km/h).</summary>
        [SerializeField] protected float _maxSpeed = 14f;
        protected bool _pushPending;
        protected float _pendingPushDirection;

        [Header("Lean")]
        /// <summary>Maximum lean angle, in degrees.</summary>
        [Range(3f, 10f)]
        [SerializeField] protected float _maxLeanAngle = 8f;
        /// <summary>Lean torque strength, in rad/s².</summary>
        [SerializeField] protected float _leanTorqueStrength = 30f;
        /// <summary>Lean damping; resists roll spin so the deck doesn't wobble.</summary>
        [SerializeField] protected float _leanDamping = 7f;
        /// <summary>Lean input smoothing; higher = snappier input response.</summary>
        [SerializeField] protected float _leanSmoothing = 4f;
        protected float _smoothedLean;

        [Space(16)]

        [Tooltip("Maximum yaw in degrees at full lean")]
        [Range(8f, 15f)]
        [SerializeField] protected float _truckMaxAngle = 15f;
        /// <summary>Truck torque strength, in rad/s².</summary>
        [SerializeField] protected float _truckTorqueStrength = 30f;
        [SerializeField] protected float _truckTorqueDamping = 20f;

        [Header("Ollie")]
        /// <summary>Ollie tail pop impulse, in Kg·m²/s.</summary>
        [SerializeField] protected float _ollieTailPopImpulse = 50f;
        /// <summary>Ollie nose stabilize impulse, in Kg·m²/s.</summary>
        [SerializeField] protected float _ollieNoseStabilizeImpulse = 5f;
        [SerializeField] protected float _ollieNoseStabilizeDelay = 0.2f;
        /// <summary>Almost edge of the deck's tail.</summary>
        [SerializeField] protected Vector3 _ollieTailOffset = new(0f, 0.3f, -0.5f);
        /// <summary>Near center of the mess of the deck.</summary>
        [SerializeField] protected Vector3 _ollieNoseOffset = new(0f, 0f, 0.35f);
        protected bool _ollieActive;
        protected bool _ollieNoseStabilizeDone;
        protected float _ollieTimer;

        [Header("Respawn")]
        [SerializeField] protected float _respawnSmoothDuration = 0.7f;
        /// <summary>Respawn height offset, in Unity distance units (each unit about a meter).</summary>
        [SerializeField] protected float _respawnHeightOffset = 2f;

        protected bool _isGrounded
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

        /// <summary>Current board speed in m/s.</summary>
        public float Speed => _deckRigidBody != null ? _deckRigidBody.linearVelocity.magnitude : 0f;

        protected virtual void Awake()
        {
            _animator = GetComponent<Animator>();

            for (int i = 0; _truckEntries != null && i < _truckEntries.Length; i++)
            {
                var truckEntry = _truckEntries[i];

                if (truckEntry == null || truckEntry.Hanger == null || _deckRigidBody == null)
                    continue;

                truckEntry.BaseLocalRotation = Quaternion.Inverse(_deckRigidBody.rotation) * truckEntry.Hanger.rotation;
            }
        }

        protected virtual void OnEnable()
        {
            if (_animator == null)
                _animator = GetComponent<Animator>();
        }

        protected virtual void OnDisable()
        {
            _pumpInput = 0;
            _leanInput = 0;
            _isOllieing = false;
            _isBraking = false;
            _isPushing = false;
        }

        protected virtual void FixedUpdate()
        {
            DoPump();
            DoLean();
            SteerTrucks();
            DoOllie();
        }

        protected virtual void OnDrawGizmosSelected()
        {
            DrawOllieGizmos();
        }

        protected virtual void DrawOllieGizmos()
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

        protected Vector3 GetDeckCenterOfMassOffsetPosition(Vector3 offset)
        {
            if (_deckRigidBody == null)
                return Vector3.zero;

            return _deckRigidBody.worldCenterOfMass + _deckRigidBody.transform.TransformDirection(offset);
        }

        public void OnPushFootLeaveGround()
        {
            if (_deckRigidBody == null || !_isGrounded || _pendingPushDirection <= 0f || (!_pushPending && _pumpInput <= 0f))
                return;

            _pushPending = false;
            ApplyPushForce(_pendingPushDirection);
        }

        public void DoPump()
        {
            if (!_pushPending || _deckRigidBody == null || !_isGrounded)
                return;

            if (_pendingPushDirection > 0f)
                return;

            _pushPending = false;
            ApplyPushForce(_pendingPushDirection);
        }

        private void ApplyPushForce(float direction)
        {
            var forward = Vector3.ProjectOnPlane(
                _deckRigidBody.transform.forward,
                Vector3.up
            ).normalized;

            float speedInPushDirection = Vector3.Dot(_deckRigidBody.linearVelocity, forward) * direction;

            if (speedInPushDirection >= _maxSpeed)
                return;

            float dv = Mathf.Min(_pushDelta, _maxSpeed - speedInPushDirection);

            _deckRigidBody.AddForce(
                direction * dv * forward,
                ForceMode.VelocityChange
            );
        }

        public static float GetSpeedMultiplier(CharacterSO character)
        {
            return character != null ? 0.85f + (character.Speed - 10f) * 0.0375f : 1f;
        }

        public void ApplyStats(SkateboardSO skateboard, CharacterSO character)
        {
            if (skateboard == null)
                return;

            float handlingMultiplier = character != null ? 0.85f + (character.Handling - 10f) * 0.02f : 1f;

            _maxSpeed = skateboard.Speed * GetSpeedMultiplier(character);
            _truckMaxAngle = skateboard.Handling * handlingMultiplier;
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

        protected void SteerTrucks()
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

        protected IEnumerator MoveTo(Vector3 targetPosition, Quaternion targetRotation)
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
}