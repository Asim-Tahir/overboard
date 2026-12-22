using System;
using System.Collections;
using UnityEngine;

using Overboard.Units;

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
        protected Rigidbody[] _rigidbodies;
        protected WheelCollider[] _wheelColliders;

        [Header("Inputs")]
        protected bool _isPushing = false;
        protected bool _isBraking = false;
        protected bool _isOllieing = false;
        protected float _pumpInput = 0f;
        protected float _leanInput = 0f;

        [Header("Push")]
        /// <summary>Speed gained per push, as a share of top speed (0.25 = four pushes to top speed).</summary>
        [SerializeField, Range(0.05f, 1f)] protected float _pushSpeedShare = 0.25f;
        /// <summary>How long the motor drives after a push, in seconds.</summary>
        [SerializeField] protected float _pushDriveDuration = 0.3f;
        /// <summary>Motor torque per wheel while pushing, in N·m.</summary>
        [SerializeField] protected float _wheelMotorTorque = 7f;
        /// <summary>Brake torque per wheel while braking, in N·m.</summary>
        [SerializeField] protected float _wheelBrakeTorque = 0.5f;
        /// <summary>Wheel friction stiffness while pushing or braking; high so the wheels grip.</summary>
        [SerializeField] protected float _driveFrictionStiffness = 2f;
        /// <summary>Wheel friction stiffness while coasting; low so the board keeps rolling.</summary>
        [SerializeField] protected float _rollingFrictionStiffness = 0.1f;
        /// <summary>Share of top speed available in reverse.</summary>
        [Range(0f, 1f)]
        [SerializeField] protected float _reverseSpeedFactor = 0.35f;
        /// <summary>Reverse torque as a share of push torque.</summary>
        [Range(0f, 1f)]
        [SerializeField] protected float _reverseTorqueFactor = 0.5f;
        /// <summary>Fallback top speed in km/h when the skateboard does not define one.</summary>
        [SerializeField] protected float _defaultMaxSpeed = 10f;
        private float _maxSpeed;
        private float _pushSpeedTarget;
        private float _pushDriveTimer;

        /// <summary>Top speed in km/h.</summary>
        protected float MaxSpeed => _maxSpeed > 0f ? _maxSpeed : _defaultMaxSpeed;

        [Header("Momentum")]
        /// <summary>Rolling resistance, in km/h per second.</summary>
        [SerializeField] protected float _rollingResistance = 0.18f;
        /// <summary>Speed-proportional drag, per second.</summary>
        [SerializeField] protected float _speedDrag = 0f;

        [Header("Lean / Rider Weight")]
        /// <summary>Maximum lean angle, in degrees.</summary>
        [Range(3f, 30f)]
        [SerializeField] protected float _maxLeanAngle = 15f;
        /// <summary>Roll torque from the rider's weight shift, in rad/s².</summary>
        [SerializeField] protected float _leanTorqueStrength = 60f;
        /// <summary>Roll damping (rider balance).</summary>
        [SerializeField] protected float _leanDamping = 10f;
        /// <summary>How hard the rider resists leaning past the maximum angle.</summary>
        [SerializeField] protected float _leanLimitStrength = 300f;
        /// <summary>Damping right at the lean limit, so the board cannot swing past it.</summary>
        [SerializeField] protected float _leanLimitDamping = 10f;
        /// <summary>Lean input smoothing; higher = snappier.</summary>
        [SerializeField] protected float _leanSmoothing = 6f;
        /// <summary>How far the deck and rider visually roll at full lean, in degrees.</summary>
        [SerializeField] protected float _visualLeanAngle = 10f;
        protected float _smoothedLean;
        /// <summary>Visual transform that rolls with lean; the rider follows it.</summary>
        [SerializeField] protected Transform _leanPivot;

        [Header("Pitch / Rider Balance")]
        /// <summary>Pitch torque that keeps the deck level under acceleration, in rad/s² per radian.</summary>
        [SerializeField] protected float _pitchTorqueStrength = 120f;
        /// <summary>Pitch damping (rider balance).</summary>
        [SerializeField] protected float _pitchDamping = 30f;

        [Space(16)]

        [Tooltip("Maximum truck yaw at full deck roll")]
        [Range(8f, 25f)]
        [SerializeField] protected float _truckMaxAngle = 15f;
        /// <summary>How quickly the trucks follow the lean input, per second.</summary>
        [SerializeField] protected float _truckSteerSmoothing = 15f;
        /// <summary>How much of the deck roll the trucks cancel so the wheels stay flat (0-1).</summary>
        [Range(0f, 1f)]
        [SerializeField] protected float _truckCamberCompensation = 1f;

        [Header("Cornering")]
        /// <summary>Yaw acceleration per unit lean per m/s; a board only turns while rolling.</summary>
        [SerializeField] protected float _cornerStiffness = 6f;
        /// <summary>Yaw damping; prevents spin-out.</summary>
        [SerializeField] protected float _cornerDamping = 4f;

        [Header("Ollie")]
        /// <summary>Downward impulse at the tail when popping, in kg·m/s.</summary>
        [SerializeField] protected float _ollieTailPopImpulse = 1f;
        /// <summary>Downward impulse at the nose that levels the deck after the pop, in kg·m/s.</summary>
        [SerializeField] protected float _ollieNoseStabilizeImpulse = 0.5f;
        /// <summary>Delay before the front foot levels the deck, in seconds.</summary>
        [SerializeField] protected float _ollieNoseStabilizeDelay = 0.2f;
        /// <summary>Leveling strength, in rad/s² per radian.</summary>
        [SerializeField] protected float _ollieLevelStrength = 30f;
        /// <summary>Leveling damping, in rad/s² per rad/s.</summary>
        [SerializeField] protected float _ollieLevelDamping = 12f;
        /// <summary>Upward speed of the rider's jump, in km/h.</summary>
        [SerializeField] protected float _ollieJumpImpulse = 25f;
        /// <summary>Share of the jump available at a standstill; it grows to full with speed (0-1).</summary>
        [SerializeField, Range(0f, 1f)] protected float _ollieMinSpeedFactor = 0.3f;
        /// <summary>Share of the landing impact absorbed by the knees (0-1).</summary>
        [SerializeField, Range(0f, 1f)] protected float _ollieLandingAbsorb = 0.6f;
        /// <summary>How long the landing takes to settle flat, in seconds.</summary>
        [SerializeField] protected float _ollieLandingLevelDuration = 0.25f;
        /// <summary>How sharply the landing settles flat, per second.</summary>
        [SerializeField] protected float _ollieLandingLevelSharpness = 25f;
        /// <summary>Tail contact point for the pop.</summary>
        [SerializeField] protected Vector3 _ollieTailOffset = new(0f, 0.3f, -0.5f);
        /// <summary>Front-foot contact point.</summary>
        [SerializeField] protected Vector3 _ollieNoseOffset = new(0f, 0f, 0.35f);
        protected bool _ollieActive;
        protected bool _ollieAirborne;
        protected bool _ollieLanded;
        protected float _ollieLandTimer;
        protected bool _ollieNoseStabilizeDone;
        protected float _ollieTimer;

        [Header("Respawn")]
        [SerializeField] protected float _respawnSmoothDuration = 0.7f;
        /// <summary>Respawn height above the board, in meters.</summary>
        [SerializeField] protected float _respawnHeightOffset = 2f;

        protected bool _isGrounded
        {
            get
            {
                if (_wheelControls == null)
                    return false;

                foreach (var wheel in _wheelControls)
                {
                    if (wheel != null && wheel.IsGrounded)
                        return true;
                }

                return false;
            }
        }

        /// <summary>Current board speed in km/h.</summary>
        public float Speed => _deckRigidBody != null ? SpeedConversions.ToKilometersPerHour(_deckRigidBody.linearVelocity.magnitude) : 0f;

        /// <summary>Transform the rider follows so its lean matches the deck's visual lean.</summary>
        public Transform LeanTransform => _leanPivot != null ? _leanPivot : (_deckRigidBody != null ? _deckRigidBody.transform : transform);

        protected virtual void Awake()
        {
            _animator = GetComponent<Animator>();
            _rigidbodies = GetComponentsInChildren<Rigidbody>(true);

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
            _pushSpeedTarget = 0f;
            _pushDriveTimer = 0f;
            _isOllieing = false;
            _isBraking = false;
            _isPushing = false;
        }

        protected virtual void FixedUpdate()
        {
            DoPush();
            DoResistance();
            DoLean();
            DoPitch();
            SteerTrucks();
            DoCorner();
            DoOllie();
            UpdateLeanVisual();
        }

        private void UpdateLeanVisual()
        {
            if (_leanPivot == null || (_deckRigidBody != null && _leanPivot == _deckRigidBody.transform))
                return;

            _leanPivot.localRotation = Quaternion.AngleAxis(-_smoothedLean * _visualLeanAngle, Vector3.forward);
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
            if (_deckRigidBody == null || !_isGrounded || _pumpInput <= 0f)
                return;

            float forwardSpeed = SpeedConversions.ToKilometersPerHour(Vector3.Dot(_deckRigidBody.linearVelocity, GetHorizontalForward()));

            _pushSpeedTarget = Mathf.Min(MaxSpeed, Mathf.Max(_pushSpeedTarget, forwardSpeed) + MaxSpeed * _pushSpeedShare);
            _pushDriveTimer = _pushDriveDuration;
        }

        /// <summary>Push and brake torque the wheels, up to the top speed.</summary>
        public void DoPush()
        {
            if (_deckRigidBody == null)
                return;

            RefreshWheelColliders();

            var forward = GetHorizontalForward();
            float forwardSpeed = SpeedConversions.ToKilometersPerHour(Vector3.Dot(_deckRigidBody.linearVelocity, forward));

            float motorTorque = 0f;
            float brakeTorque = 0f;

            if (_isGrounded)
            {
                if (_pumpInput > 0f)
                {
                    _pushDriveTimer -= Time.fixedDeltaTime;

                    if (_pushDriveTimer > 0f && forwardSpeed < _pushSpeedTarget)
                    {
                        motorTorque = _wheelMotorTorque * _pumpInput;
                    }
                }
                else if (_pumpInput < 0f)
                {
                    _pushSpeedTarget = forwardSpeed;
                    _pushDriveTimer = 0f;

                    if (forwardSpeed > SpeedConversions.ToKilometersPerHour(0.5f))
                        brakeTorque = _wheelBrakeTorque * Mathf.Abs(_pumpInput);
                    else if (forwardSpeed > -MaxSpeed * _reverseSpeedFactor)
                        motorTorque = _wheelMotorTorque * _pumpInput * _reverseTorqueFactor;
                }
                else
                {
                    _pushSpeedTarget = forwardSpeed;
                    _pushDriveTimer = 0f;
                }
            }

            bool driving = motorTorque != 0f || brakeTorque != 0f;
            float stiffness = driving ? _driveFrictionStiffness : _rollingFrictionStiffness;

            for (int i = 0; _wheelColliders != null && i < _wheelColliders.Length; i++)
            {
                var wheelCollider = _wheelColliders[i];
                if (wheelCollider == null)
                    continue;

                wheelCollider.motorTorque = motorTorque;
                wheelCollider.brakeTorque = brakeTorque;

                var forwardFriction = wheelCollider.forwardFriction;
                forwardFriction.stiffness = stiffness;
                wheelCollider.forwardFriction = forwardFriction;
            }
        }

        private void RefreshWheelColliders()
        {
            if (_wheelControls == null)
                return;

            bool upToDate = _wheelColliders != null && _wheelColliders.Length == _wheelControls.Length;

            for (int i = 0; upToDate && i < _wheelControls.Length; i++)
            {
                var control = _wheelControls[i];

                if (control != null)
                    upToDate = _wheelColliders[i] == control.GetComponent<WheelCollider>();
            }

            if (upToDate && _wheelColliders != null)
                return;

            _wheelColliders = new WheelCollider[_wheelControls.Length];

            for (int i = 0; i < _wheelControls.Length; i++)
            {
                if (_wheelControls[i] != null)
                    _wheelColliders[i] = _wheelControls[i].GetComponent<WheelCollider>();
            }
        }

        /// <summary>Bleeds speed through rolling resistance and drag; braking bleeds it faster.</summary>
        private void DoResistance()
        {
            if (_deckRigidBody == null || !_isGrounded)
                return;

            var horizontalVelocity = Vector3.ProjectOnPlane(_deckRigidBody.linearVelocity, Vector3.up);
            float speed = horizontalVelocity.magnitude;

            if (speed < 0.0001f)
                return;

            float deceleration = SpeedConversions.ToMetersPerSecond(_rollingResistance) + _speedDrag * speed;

            float deltaSpeed = Mathf.Min(deceleration * Time.fixedDeltaTime, speed);

            _deckRigidBody.AddForce(horizontalVelocity / speed * -deltaSpeed, ForceMode.VelocityChange);
        }

        private void AddVelocityChangeToBoard(Vector3 velocityChange)
        {
            if (_rigidbodies == null)
                return;

            foreach (var rigidbody in _rigidbodies)
            {
                if (rigidbody == null || rigidbody.isKinematic)
                    continue;

                rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);
            }
        }

        private Vector3 GetHorizontalForward()
        {
            var forward = Vector3.ProjectOnPlane(_deckRigidBody.transform.forward, Vector3.up);

            return forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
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

            _maxSpeed = skateboard.Speed;
            _truckMaxAngle = Mathf.Clamp(skateboard.Handling * handlingMultiplier * 0.5f, 6f, 12f);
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

            float rollAngle = Mathf.Asin(Mathf.Clamp(currentTilt, -1f, 1f)) * Mathf.Rad2Deg;
            float overshoot = Mathf.Abs(rollAngle) - _maxLeanAngle;

            if (overshoot > 0f)
            {
                float limitTorque = overshoot * _leanLimitStrength * Mathf.Deg2Rad;
                float outwardSpin = Vector3.Dot(rollSpin, rollAxis) * Mathf.Sign(rollAngle);

                if (outwardSpin > 0f)
                    limitTorque += outwardSpin * _leanLimitDamping;

                torque -= rollAxis * (Mathf.Sign(rollAngle) * limitTorque);
            }

            _deckRigidBody.AddTorque(torque, ForceMode.Acceleration);
        }

        /// <summary>Keeps the deck level under acceleration so the board cannot wheelie and bounce.</summary>
        public void DoPitch()
        {
            if (_deckRigidBody == null || !_isGrounded)
                return;

            float pitch = Mathf.Asin(Mathf.Clamp(_deckRigidBody.transform.forward.y, -1f, 1f));
            float pitchRate = Vector3.Dot(_deckRigidBody.angularVelocity, _deckRigidBody.transform.right);

            ApplyPitchTorque(pitch, pitchRate, _pitchTorqueStrength, _pitchDamping);
        }

        /// <summary>Torque about the deck's right axis that drives the pitch angle to zero.</summary>
        private void ApplyPitchTorque(float pitch, float pitchRate, float strength, float damping)
        {
            var axis = _deckRigidBody.transform.right;
            _deckRigidBody.AddTorque(axis * (pitch * strength - pitchRate * damping), ForceMode.Acceleration);
        }

        /// <summary>Tail pop, front-foot leveling, jump and landing absorb.</summary>
        public void DoOllie()
        {
            if (_deckRigidBody == null)
                return;

            if (_isOllieing && !_ollieActive && _isGrounded)
            {
                _ollieActive = true;
                _ollieAirborne = false;
                _ollieNoseStabilizeDone = false;
                _ollieTimer = 0f;

                _deckRigidBody.AddForceAtPosition(
                    Vector3.down * _ollieTailPopImpulse,
                    GetDeckCenterOfMassOffsetPosition(_ollieTailOffset),
                    ForceMode.Impulse
                );

                float forwardSpeed = SpeedConversions.ToKilometersPerHour(Vector3.Dot(_deckRigidBody.linearVelocity, GetHorizontalForward()));
                float speedRatio = MaxSpeed > 0f ? Mathf.Clamp01(forwardSpeed / MaxSpeed) : 0f;
                float jumpScale = Mathf.Lerp(_ollieMinSpeedFactor, 1f, speedRatio);

                AddVelocityChangeToBoard(Vector3.up * SpeedConversions.ToMetersPerSecond(_ollieJumpImpulse * jumpScale));
            }

            if (!_ollieActive)
                return;

            _ollieTimer += Time.fixedDeltaTime;

            if (!_isGrounded)
                _ollieAirborne = true;

            if (!_ollieNoseStabilizeDone && _ollieTimer >= _ollieNoseStabilizeDelay)
            {
                _deckRigidBody.AddForceAtPosition(
                    Vector3.down * _ollieNoseStabilizeImpulse,
                    GetDeckCenterOfMassOffsetPosition(_ollieNoseOffset),
                    ForceMode.Impulse
                );

                _ollieNoseStabilizeDone = true;
            }

            if (_ollieNoseStabilizeDone && _ollieAirborne)
            {
                float pitch = Mathf.Asin(Mathf.Clamp(_deckRigidBody.transform.forward.y, -1f, 1f));
                float pitchRate = Vector3.Dot(_deckRigidBody.angularVelocity, _deckRigidBody.transform.right);

                ApplyPitchTorque(pitch, pitchRate, _ollieLevelStrength, _ollieLevelDamping);
            }

            if (_ollieAirborne && _isGrounded && _deckRigidBody.linearVelocity.y <= 0.5f)
            {
                _ollieAirborne = false;
                _ollieLanded = true;
                _ollieLandTimer = 0f;

                if (_rigidbodies != null)
                {
                    foreach (var rigidbody in _rigidbodies)
                    {
                        if (rigidbody == null || rigidbody.isKinematic)
                            continue;

                        float downwardSpeed = Mathf.Min(0f, Vector3.Dot(rigidbody.linearVelocity, Vector3.up));

                        if (downwardSpeed < 0f)
                            rigidbody.AddForce(
                                Vector3.up * (-downwardSpeed * _ollieLandingAbsorb),
                                ForceMode.VelocityChange
                            );
                    }
                }
            }

            if (_ollieLanded)
            {
                _ollieLandTimer += Time.fixedDeltaTime;

                var heading = Vector3.ProjectOnPlane(_deckRigidBody.transform.forward, Vector3.up);

                if (heading.sqrMagnitude > 0.0001f)
                {
                    heading.Normalize();

                    float blend = 1f - Mathf.Exp(-_ollieLandingLevelSharpness * Time.fixedDeltaTime);
                    _deckRigidBody.rotation = Quaternion.Slerp(_deckRigidBody.rotation, Quaternion.LookRotation(heading, Vector3.up), blend);

                    var angularVelocity = _deckRigidBody.angularVelocity;
                    _deckRigidBody.angularVelocity = Vector3.Lerp(angularVelocity, Vector3.Project(angularVelocity, heading), blend);
                }

                if (_ollieLandTimer >= _ollieLandingLevelDuration)
                    _ollieLanded = false;
            }

            if (!_isOllieing && !_ollieAirborne && !_ollieLanded)
                _ollieActive = false;
        }

        protected void SteerTrucks()
        {
            if (_deckRigidBody == null)
                return;

            float steer = Mathf.Clamp(_smoothedLean, -1f, 1f);
            float rollAngle = Mathf.Asin(Mathf.Clamp(_deckRigidBody.transform.right.y, -1f, 1f)) * Mathf.Rad2Deg;
            float camberAngle = -rollAngle * _truckCamberCompensation;
            float smoothing = 1f - Mathf.Exp(-_truckSteerSmoothing * Time.fixedDeltaTime);

            for (int i = 0; _truckEntries != null && i < _truckEntries.Length; i++)
            {
                var truckEntry = _truckEntries[i];

                if (truckEntry?.Hanger == null)
                    continue;

                float angle = Mathf.Clamp(steer * _truckMaxAngle * (float)truckEntry.RotationDirection, -_truckMaxAngle, _truckMaxAngle);

                var target = truckEntry.BaseLocalRotation
                    * Quaternion.AngleAxis(angle, Vector3.up)
                    * Quaternion.AngleAxis(camberAngle, Vector3.forward);

                var hanger = truckEntry.Hanger;
                hanger.localRotation = Quaternion.Slerp(hanger.localRotation, target, smoothing);
                hanger.localPosition = truckEntry.Pivot - hanger.localRotation * truckEntry.Pivot;
            }
        }

        private void DoCorner()
        {
            if (_deckRigidBody == null || !_isGrounded)
                return;

            var forward = GetHorizontalForward();
            float forwardSpeed = Vector3.Dot(_deckRigidBody.linearVelocity, forward);

            var yawVelocity = Vector3.Project(_deckRigidBody.angularVelocity, Vector3.up);
            var torque = Vector3.up * (_smoothedLean * forwardSpeed * _cornerStiffness) - yawVelocity * _cornerDamping;

            _deckRigidBody.AddTorque(torque, ForceMode.Acceleration);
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