using UnityEngine;
using UnityEngine.InputSystem;

using Overboard.Race;
using Overboard.Skateboard;

namespace Overboard.Player
{
  public class PlayerSkateboardController : BaseSkateboardController, ISkateboardController, InputSystem_Actions.ISkateboardActions
  {
    [Header("Inputs")]
    protected InputSystem_Actions _actions;
    protected InputSystem_Actions.SkateboardActions _skateboardActions;
    private bool _inputEnabled = true;
    private RaceManager _raceManager;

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

      GameState.StatusChanged += OnGameStatusChanged;
      _inputEnabled = _skateboardActions.enabled;
      OnGameStatusChanged(GameState.Status);
    }

    private void Start()
    {
      OnGameStatusChanged(GameState.Status);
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
      OnGameStatusChanged(GameState.Status);
    }

    private void OnGameStatusChanged(GameStatus status)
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
        return;

      _inputEnabled = enabled;

      if (enabled)
        _skateboardActions.Enable();
      else
        _skateboardActions.Disable();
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
