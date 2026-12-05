using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private RealisticSkateboardController _skateboardControl;

    #region Animations
    Animator _animator;
    private const string ANIMATOR_IS_PUSH_PARAM_KEY = "IsPush";
    private const string ANIMATOR_IS_JUMP_PARAM_KEY = "IsJump";
    private readonly int _animatorIsPushParamHash = Animator.StringToHash(ANIMATOR_IS_PUSH_PARAM_KEY);
    private readonly int _animatorIsJumpParamHash = Animator.StringToHash(ANIMATOR_IS_JUMP_PARAM_KEY);
    #endregion

    [Header("Inputs")]
    private InputSystem_Actions _actions;
    private InputSystem_Actions.PlayerActions _playerActions;
    private float _pumpInput = 0f;
    private float _leanInput = 0f;
    private bool _isJumping = false;

    private void Awake()
    {
        InitializeInputActions();

        _animator = GetComponent<Animator>();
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

    private void OnDisable()
    {
        if (_actions != null)
            _playerActions.Disable();

        _pumpInput = 0f;
        _leanInput = 0f;
        _isJumping = false;
    }

    private void InitializeInputActions()
    {
        if (_actions != null)
            return;

        _actions = new InputSystem_Actions();
        _playerActions = _actions.Player;
        _playerActions.AddCallbacks(this);
    }

    public void SetSkateboardControl(RealisticSkateboardController skateboardControl)
    {
        _skateboardControl = skateboardControl;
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

        if (_skateboardControl != null)
        {
            _skateboardControl.Respawn();
        }
    }
}
