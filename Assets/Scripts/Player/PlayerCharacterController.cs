using UnityEngine;
using UnityEngine.InputSystem;

using Overboard.Race;

namespace Overboard.Player
{
    public class PlayerCharacterController : BaseCharacterController, InputSystem_Actions.IPlayerActions
    {
        [Header("Inputs")]
        private InputSystem_Actions _actions;
        private InputSystem_Actions.PlayerActions _playerActions;
        private bool _inputEnabled = true;
        private RaceManager _raceManager;

        protected override void Awake()
        {
            base.Awake();

            InitializeInputActions();
        }

        private void OnDestroy()
        {
            if (_actions == null)
                return;

            _playerActions.RemoveCallbacks(this);
            _playerActions.Disable();
            _actions.Dispose();
            _actions = null;
        }

        private void OnEnable()
        {
            InitializeInputActions();
            GameState.StatusChanged += OnGameStatusChanged;
            _inputEnabled = _playerActions.enabled;
            ApplyInputState();
        }

        private void Start()
        {
            ApplyInputState();
        }

        protected override void OnDisable()
        {
            GameState.StatusChanged -= OnGameStatusChanged;

            if (_raceManager != null)
            {
                _raceManager.OnRaceStateChanged -= OnRaceStateChanged;
                _raceManager = null;
            }

            base.OnDisable();
        }

        private void OnRaceStateChanged(RaceState state)
        {
            ApplyInputState();
        }

        private void OnGameStatusChanged(GameStatus status)
        {
            ApplyInputState();
        }

        private void ApplyInputState()
        {
            if (_raceManager == null)
            {
                _raceManager = RaceManager.Instance;

                if (_raceManager != null)
                {
                    _raceManager.OnRaceStateChanged += OnRaceStateChanged;
                }
            }

            bool raceAllowsInput = _raceManager == null || _raceManager.State == RaceState.Racing || _raceManager.State == RaceState.Finished;

            SetInputEnabled(!GameState.IsPaused && raceAllowsInput);
        }

        private void SetInputEnabled(bool enabled)
        {
            if (enabled == _inputEnabled || _actions == null)
            {
                return;
            }

            _inputEnabled = enabled;

            if (enabled)
            {
                _playerActions.Enable();
            }
            else
            {
                _playerActions.Disable();
            }
        }

        private void InitializeInputActions()
        {
            if (_actions != null)
                return;

            _actions = new InputSystem_Actions();
            _playerActions = _actions.Player;
            _playerActions.AddCallbacks(this);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                _isJumping = true;
                _animator.SetBool(_animatorIsJumpParamHash, true);
            }
            else if (context.canceled)
            {
                _isJumping = false;
                _animator.SetBool(_animatorIsJumpParamHash, false);
            }
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            // Cinemachine handles camera look.
        }

        public void OnLean(InputAction.CallbackContext context)
        {
            _leanInput = context.ReadValue<float>();
        }

        public void OnPump(InputAction.CallbackContext context)
        {
            _pumpInput = context.ReadValue<float>();

            if (context.performed)
            {
                _animator.SetBool(_animatorIsPushParamHash, _pumpInput > 0f);
            }
            else if (context.canceled)
            {
                _animator.SetBool(_animatorIsPushParamHash, false);
            }
        }

        public void OnRespawn(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            if (SkateboardControl != null)
            {
                SkateboardControl.Respawn();
            }
        }
    }
}