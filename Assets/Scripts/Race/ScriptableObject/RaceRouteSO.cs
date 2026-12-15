using System;
using UnityEngine;

namespace Overboard.Race
{
  /// <summary>Route definition as data: ordered checkpoints racers must cross in sequence (closed loop).</summary>
  [CreateAssetMenu(fileName = "RaceRoute", menuName = "Race/Route")]
  public class RaceRouteSO : ScriptableObject
  {
    [Header("Basic Info")]
    public string Name;

    [Header("Checkpoints")]
    public RaceRouteCheckpointSO[] Checkpoints = Array.Empty<RaceRouteCheckpointSO>();
  }
}
