using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    RealisticSkateboardController _skateboardControl;

    [Header("Inputs")]
    private InputSystem_Actions _actions;
    private InputSystem_Actions.PlayerActions _playerActions;
    private Vector2 _moveInput = Vector2.zero;
    private bool _isCrouching = false;

    private void Awake()
    {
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

    private void Start()
    {
        _skateboardControl = GetComponentInChildren<RealisticSkateboardController>();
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

        _moveInput = Vector2.zero;
        _isCrouching = false;
    }

    private void InitializeInputActions()
    {
        if (_actions != null)
            return;

        _actions = new InputSystem_Actions();
        _playerActions = _actions.Player;
        _playerActions.AddCallbacks(this);
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            _isCrouching = true;
        }
        else if (context.canceled)
        {
            _isCrouching = false;
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        // Cinemachine handles camera look.
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    public void OnRespawn(InputAction.CallbackContext context)
    {
        if (_skateboardControl != null)
        {
            _skateboardControl.Respawn();
        }
    }
}
