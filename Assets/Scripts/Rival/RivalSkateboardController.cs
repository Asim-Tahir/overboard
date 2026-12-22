using UnityEngine;

using Overboard.Skateboard;
using Overboard.Units;

namespace Overboard.Rival
{
  /// <summary>Physics skateboard driven by RivalBrain instead of player input.</summary>
  public class RivalSkateboardController : BaseSkateboardController, ISkateboardController
  {
    [Header("Steering Assist")]
    [
      SerializeField,
      Tooltip("Extra yaw torque per unit lean input. Lean/truck steering alone is too weak for the AI to hold the racing line at speed.")
    ]
    private float _yawAssistStrength = 60f;
    [SerializeField] private float _yawAssistDamping = 10f;

    public Transform DeckTransform => _deckRigidBody != null ? _deckRigidBody.transform : null;

    public Vector3 Velocity => _deckRigidBody != null ? _deckRigidBody.linearVelocity : Vector3.zero;

    public Vector3 DeckForward => _deckRigidBody != null
      ? Vector3.ProjectOnPlane(_deckRigidBody.transform.forward, Vector3.up).normalized
      : Vector3.forward;

    /// <summary>Forward speed in km/h.</summary>
    public float ForwardSpeed => _deckRigidBody != null
      ? SpeedConversions.ToKilometersPerHour(Vector3.Dot(_deckRigidBody.linearVelocity, DeckForward))
      : 0f;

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

    /// <summary>+1 push, -1 brake, 0 coast.</summary>
    public void SetPumpInput(float value)
    {
      _pumpInput = value;

      _animator.SetFloat(_animatorPumpParamHash, _pumpInput);

      if (Mathf.Abs(value) > 0f)
      {
        if (value > 0f)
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
      else
      {
        _isBraking = false;
        _isPushing = false;

        _animator.ResetTrigger(_animatorPushParamHash);
        _animator.ResetTrigger(_animatorBrakeParamHash);
      }
    }

    /// <summary>Lean input, -1..+1.</summary>
    public void SetLeanInput(float value)
    {
      _leanInput = Mathf.Clamp(value, -1f, 1f);

      _animator.SetFloat(_animatorLeanParamHash, _leanInput);
    }

    public void SetOllieHeld(bool held)
    {
      _isOllieing = held;

      if (held)
        _animator.SetTrigger(_animatorOllieParamHash);
      else
        _animator.ResetTrigger(_animatorOllieParamHash);
    }

    /// <summary>Teleports the whole board so the deck lands at the given pose.</summary>
    public void WarpTo(Vector3 deckPosition, Quaternion deckRotation)
    {
      if (_deckRigidBody == null)
        return;

      var root = transform;
      var deckOldPosition = _deckRigidBody.position;
      var deltaRotation = deckRotation * Quaternion.Inverse(_deckRigidBody.rotation);

      foreach (var rigidbody in GetComponentsInChildren<Rigidbody>(true))
      {
        rigidbody.position = deckPosition + deltaRotation * (rigidbody.position - deckOldPosition);
        rigidbody.rotation = deltaRotation * rigidbody.rotation;
        rigidbody.linearVelocity = Vector3.zero;
        rigidbody.angularVelocity = Vector3.zero;
      }

      root.position = deckPosition + deltaRotation * (root.position - deckOldPosition);
      root.rotation = deltaRotation * root.rotation;
    }

    /// <summary>Assigns this board's deck/truck/wheel references.</summary>
    public void AssignWiring(Rigidbody deckRigidBody, SkateboardTruckEntry[] truckEntries, SkateboardWheelController[] wheelControls, Transform leanPivot)
    {
      _deckRigidBody = deckRigidBody;
      _truckEntries = truckEntries;
      _wheelControls = wheelControls;
      _leanPivot = leanPivot;
    }

    public void ResetAnimation()
    {
      SetLeanInput(0f);
      SetPumpInput(0f);
    }
  }
}
