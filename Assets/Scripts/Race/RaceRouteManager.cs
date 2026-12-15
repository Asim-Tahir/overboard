using UnityEngine;

namespace Overboard.Race
{
  /// <summary>Holds the selected route. Seeding and leg-length logic lives here.</summary>
  public class RaceRouteManager : MonoBehaviour
  {
    [SerializeField] private RaceRouteSO _route;

    public int CheckpointCount => _route?.Checkpoints != null ? _route.Checkpoints.Length : 0;

    private void OnValidate()
    {
      if (_route == null)
        Debug.LogWarning($"[{nameof(RaceRouteManager)}] no route assigned on {gameObject.name}.", this);
      else if (_route.Checkpoints == null || _route.Checkpoints.Length == 0)
        Debug.LogWarning($"[{nameof(RaceRouteManager)}] route '{_route.name}' has no active checkpoints.", this);
    }

    public RaceRouteCheckpointSO GetCheckpoint(int index)
    {
      var checkpoints = _route?.Checkpoints;

      if (checkpoints == null || checkpoints.Length == 0)
        return null;

      return checkpoints[WrapIndex(index, checkpoints.Length)];
    }

    /// <summary>Straight-line length of the leg ending at the given checkpoint (for distance-based leg fractions).</summary>
    public float GetLegLength(int checkpointIndex)
    {
      var checkpoint = GetCheckpoint(checkpointIndex);
      var previous = GetCheckpoint(checkpointIndex - 1);

      if (checkpoint == null || previous == null)
        return 0f;

      return Vector3.Distance(previous.Position, checkpoint.Position);
    }

    /// <summary>Seeds next checkpoint + checkpoints already passed this lap for a position on the loop.</summary>
    public void GetCheckpointStateAt(Vector3 position, out int nextIndex, out int checkpointsPassedThisLap)
    {
      nextIndex = 0;
      checkpointsPassedThisLap = 0;

      int count = CheckpointCount;
      int bestAhead = -1;
      float bestAheadDistanceSq = float.MaxValue;
      int nearest = -1;
      float nearestDistanceSq = float.MaxValue;

      for (int i = 0; i < count; i++)
      {
        var checkpoint = GetCheckpoint(i);

        if (checkpoint == null)
          continue;

        var toPosition = new Vector3(position.x - checkpoint.Position.x, 0f, position.z - checkpoint.Position.z);
        float distanceSq = toPosition.sqrMagnitude;

        if (distanceSq < nearestDistanceSq)
        {
          nearestDistanceSq = distanceSq;
          nearest = i;
        }

        if (Vector3.Dot(toPosition, checkpoint.Forward) < 0f && distanceSq < bestAheadDistanceSq)
        {
          bestAheadDistanceSq = distanceSq;
          bestAhead = i;
        }
      }

      if (bestAhead >= 0)
      {
        nextIndex = bestAhead;
        checkpointsPassedThisLap = bestAhead;
        return;
      }

      if (nearest >= 0)
      {
        nextIndex = (nearest + 1) % count;
        checkpointsPassedThisLap = nextIndex == 0 ? count : nextIndex;
      }
    }

    private static int WrapIndex(int index, int count)
    {
      return ((index % count) + count) % count;
    }

    private void OnDrawGizmosSelected()
    {
      if (_route?.Checkpoints == null)
        return;

      Gizmos.color = Color.cyan;

      foreach (var checkpoint in _route.Checkpoints)
      {
        if (checkpoint == null)
          continue;

        var center = checkpoint.Position;
        var right = checkpoint.Right;

        Gizmos.DrawLine(center - right * checkpoint.HalfWidth, center + right * checkpoint.HalfWidth);
        Gizmos.DrawLine(center, center + checkpoint.Forward * 4f);
        Gizmos.DrawWireSphere(center, 1f);
      }
    }
  }
}
