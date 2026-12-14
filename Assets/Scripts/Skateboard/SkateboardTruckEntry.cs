using System;
using UnityEngine;

using Overboard.Skateboard.Enums;

namespace Overboard.Skateboard
{
  [Serializable]
  public class SkateboardTruckEntry
  {
    public Rigidbody Hanger;

    [Tooltip("Normal = turn opposite the lean, Reversed = flip the turn")]
    public SkateboardTruckRotationDirection RotationDirection;

    [HideInInspector] public Quaternion BaseLocalRotation;
  }
}