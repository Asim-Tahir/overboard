using UnityEngine;

namespace Overboard.Race
{
  /// <summary>Tracks in-order checkpoint crossings for one racer: next checkpoint, crossings this lap, completed laps.</summary>
  public class RaceCheckpointProgressTracker
  {
    private RaceRouteManager _routeManager;

    public int NextIndex { get; private set; }
    public int CheckpointsPassedThisLap { get; private set; }
    public int Laps { get; private set; }

    public void Reset(RaceRouteManager routeManager, Vector3 position)
    {
      _routeManager = routeManager;
      Laps = 0;

      if (_routeManager == null || _routeManager.CheckpointCount == 0)
      {
        NextIndex = 0;
        CheckpointsPassedThisLap = 0;
        return;
      }

      _routeManager.GetCheckpointStateAt(position, out int nextIndex, out int checkpointsPassedThisLap);
      NextIndex = nextIndex;
      CheckpointsPassedThisLap = checkpointsPassedThisLap;
    }

    /// <summary>Advances if previous→current crosses the next checkpoint; returns crossed index or -1.</summary>
    public int Update(Vector3 previousPosition, Vector3 currentPosition)
    {
      if (_routeManager == null || _routeManager.CheckpointCount == 0)
        return -1;

      var checkpoint = _routeManager.GetCheckpoint(NextIndex);
      if (checkpoint == null || !checkpoint.HasCrossed(previousPosition, currentPosition))
        return -1;

      int crossed = NextIndex;

      if (crossed == 0 && CheckpointsPassedThisLap >= _routeManager.CheckpointCount)
      {
        Laps++;
        CheckpointsPassedThisLap = 1;
      }
      else
      {
        CheckpointsPassedThisLap++;
      }

      NextIndex = (crossed + 1) % _routeManager.CheckpointCount;
      return crossed;
    }

    /// <summary>Loop progress 0..1 within the current lap, given fraction along the leg to the next checkpoint.</summary>
    public float GetProgress(float legFraction)
    {
      if (_routeManager == null || _routeManager.CheckpointCount == 0)
        return 0f;

      int count = _routeManager.CheckpointCount;
      int baseIndex = NextIndex == 0 ? count - 1 : CheckpointsPassedThisLap - 1;
      baseIndex = Mathf.Clamp(baseIndex, 0, count - 1);

      return Mathf.Clamp01((baseIndex + Mathf.Clamp01(legFraction)) / count);
    }
  }
}
