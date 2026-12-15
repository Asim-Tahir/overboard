using UnityEngine;
using UnityEngine.InputSystem;

using Overboard.Skateboard;

namespace Overboard.Player
{
  public class PlayerSkateboardController : BaseSkateboardController, ISkateboardController, InputSystem_Actions.ISkateboardActions
  {
    [Header("Inputs")]
    protected InputSystem_Actions _actions;
    protected InputSystem_Actions.SkateboardActions _skateboardActions;

    [Header("Steering Assist")]
    [SerializeField] private float _yawAssistStrength = 5f;
    [SerializeField] private float _yawAssistDamping = 10f;

    protected override void Awake()
    {
      base.Awake();

      InitializeInputActions();
    }

    protected override void FixedUpdate()
    {
      base.FixedUpdate();

      ApplySteeringAssist();
    }

    private void ApplySteeringAssist()
    {
      if (_deckRigidBody == null || Mathf.Abs(_leanInput) < 0.01f)
        return;

      var yawVelocity = Vector3.Project(_deckRigidBody.angularVelocity, Vector3.up);
      var torque = Vector3.up * (_leanInput * _yawAssistStrength) - yawVelocity * _yawAssistDamping;
      _deckRigidBody.AddTorque(torque, ForceMode.Acceleration);
    }

    private void OnDestroy()
    {
      if (_actions == null)
        return;

      _skateboardActions.RemoveCallbacks(this);
      _actions.Dispose();
      _actions = null;
    }

    protected override void OnEnable()
    {
      base.OnEnable();

      InitializeInputActions();

      if (_actions != null)
        _skateboardActions.Enable();
    }

    protected override void OnDisable()
    {
      if (_actions != null)
        _skateboardActions.Disable();

      base.OnDisable();
    }

    protected void InitializeInputActions()
    {
      if (_actions != null)
        return;

      _actions = new InputSystem_Actions();
      _skateboardActions = _actions.Skateboard;
      _skateboardActions.AddCallbacks(this);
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
  }
}
