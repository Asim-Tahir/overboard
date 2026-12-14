using UnityEngine;
using UnityEngine.InputSystem;

namespace Overboard.Player
{
    public class PlayerCharacterController : BaseCharacterController, InputSystem_Actions.IPlayerActions
    {
        [Header("Inputs")]
        private InputSystem_Actions _actions;
        private InputSystem_Actions.PlayerActions _playerActions;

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
            _actions.Dispose();
            _actions = null;
        }

        private void OnEnable()
        {
            InitializeInputActions();
            _playerActions.Enable();
        }

        protected override void OnDisable()
        {
            if (_actions != null)
                _playerActions.Disable();

            base.OnDisable();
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