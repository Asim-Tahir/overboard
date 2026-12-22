using System;
using UnityEngine;

using Overboard.Skateboard.Enums;

namespace Overboard.Skateboard
{
  [Serializable]
  public class SkateboardTruckEntry
  {
    public Transform Hanger;

    [Tooltip("Steering pivot of the hanger in the deck's local space.")]
    public Vector3 Pivot;

    [Tooltip("Normal = turn opposite the lean, Reversed = flip the turn")]
    public SkateboardTruckRotationDirection RotationDirection;

    [HideInInspector] public Quaternion BaseLocalRotation;
  }
}