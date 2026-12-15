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

    [Header("Checkpoint")]
    public Vector3 Position;
    public Quaternion Rotation;
    public float HalfWidth = 12f;

    /// <summary>Travel direction through the checkpoint (flattened rotation forward).</summary>
    public Vector3 Forward
    {
      get
      {
        var forward = Vector3.ProjectOnPlane(Rotation * Vector3.forward, Vector3.up);
        return forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
      }
    }

    public Vector3 Right => Vector3.Cross(Vector3.up, Forward).normalized;

    /// <summary>True when moving previous→current crosses the checkpoint (within its width, or into its centre area).</summary>
    public bool HasCrossed(Vector3 previousPosition, Vector3 currentPosition)
    {
      var forward = Forward;
      var previousOffset = new Vector3(previousPosition.x - Position.x, 0f, previousPosition.z - Position.z);
      var currentOffset = new Vector3(currentPosition.x - Position.x, 0f, currentPosition.z - Position.z);

      float previousSigned = Vector3.Dot(previousOffset, forward);
      float currentSigned = Vector3.Dot(currentOffset, forward);

      if (previousSigned < 0f && currentSigned >= 0f)
      {
        float lateral = Mathf.Abs(Vector3.Dot(currentOffset, Right));
        if (lateral <= HalfWidth + _crossingLateralMargin)
          return true;
      }

      return previousSigned <= 0f
        && currentSigned <= 0f
        && currentOffset.sqrMagnitude <= _proximityRadius * _proximityRadius;
    }
  }
}
