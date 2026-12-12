using System;
using UnityEngine;

[Serializable]
public class SkateboardTruckEntry
{
  public Rigidbody Hanger;

  [Tooltip("Normal = turn opposite the lean, Reversed = flip the turn")]
  public SkateboardTruckRotationDirection RotationDirection;

  [HideInInspector] public Quaternion BaseLocalRotation;
}