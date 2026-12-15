using UnityEngine;

namespace Overboard.Race
{
  [CreateAssetMenu(fileName = "RaceRouteCheckpoint", menuName = "Race/Route Checkpoint")]
  public class RaceRouteCheckpointSO : ScriptableObject
  {
    private const float _crossingLateralMargin = 4f;
    private const float _proximityRadius = 8f;

    [Header("Basic Info")]
    public string Name;

    [Header("Gate")]
    public Vector3 Position;
    public Quaternion Rotation;
    public float HalfWidth = 12f;

    public Vector3 GatePosition => Position;

    /// <summary>Travel direction through the gate (flattened rotation forward).</summary>
    public Vector3 GateForward
    {
      get
      {
        var forward = Vector3.ProjectOnPlane(Rotation * Vector3.forward, Vector3.up);
        return forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
      }
    }

    public Vector3 GateRight => Vector3.Cross(Vector3.up, GateForward).normalized;

    /// <summary>True when moving previous→current crosses the gate (within its width, or into its centre area).</summary>
    public bool HasCrossed(Vector3 previousPosition, Vector3 currentPosition)
    {
      var forward = GateForward;
      var previousOffset = new Vector3(previousPosition.x - GatePosition.x, 0f, previousPosition.z - GatePosition.z);
      var currentOffset = new Vector3(currentPosition.x - GatePosition.x, 0f, currentPosition.z - GatePosition.z);

      float previousSigned = Vector3.Dot(previousOffset, forward);
      float currentSigned = Vector3.Dot(currentOffset, forward);

      if (previousSigned < 0f && currentSigned >= 0f)
      {
        float lateral = Mathf.Abs(Vector3.Dot(currentOffset, GateRight));
        if (lateral <= HalfWidth + _crossingLateralMargin)
          return true;
      }

      return previousSigned <= 0f
        && currentSigned <= 0f
        && currentOffset.sqrMagnitude <= _proximityRadius * _proximityRadius;
    }
  }
}
