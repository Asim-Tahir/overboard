using UnityEngine;

namespace Overboard.Race
{
  /// <summary>Tracks in-order gate crossings for one racer: next gate, crossings this lap, completed laps.</summary>
  public class RaceCheckpointProgressTracker
  {
    private RaceRoute _route;

    public int NextIndex { get; private set; }
    public int CheckpointsPassedThisLap { get; private set; }
    public int Laps { get; private set; }

    public void Reset(RaceRoute route, Vector3 position)
    {
      _route = route;
      Laps = 0;

      if (_route == null || _route.ActiveCheckpointCount == 0)
      {
        NextIndex = 0;
        CheckpointsPassedThisLap = 0;
        return;
      }

      _route.GetCheckpointStateAt(position, out int nextIndex, out int checkpointsPassedThisLap);
      NextIndex = nextIndex;
      CheckpointsPassedThisLap = checkpointsPassedThisLap;
    }

    /// <summary>Advances when the movement from previous to current position crosses the next gate.
    /// Returns the crossed checkpoint index, or -1 when nothing was crossed.</summary>
    public int Update(Vector3 previousPosition, Vector3 currentPosition)
    {
      if (_route == null || _route.ActiveCheckpointCount == 0)
        return -1;

      var gate = _route.GetActiveCheckpoint(NextIndex);
      if (gate == null || !gate.HasCrossed(previousPosition, currentPosition))
        return -1;

      int crossed = NextIndex;

      if (crossed == 0 && CheckpointsPassedThisLap >= _route.ActiveCheckpointCount)
      {
        Laps++;
        CheckpointsPassedThisLap = 1;
      }
      else
      {
        CheckpointsPassedThisLap++;
      }

      NextIndex = (crossed + 1) % _route.ActiveCheckpointCount;
      return crossed;
    }

    /// <summary>Loop progress 0..1 within the current lap, given fraction along the leg to the next gate.</summary>
    public float GetProgress(float legFraction)
    {
      if (_route == null || _route.ActiveCheckpointCount == 0)
        return 0f;

      int count = _route.ActiveCheckpointCount;
      int baseIndex = NextIndex == 0 ? count - 1 : CheckpointsPassedThisLap - 1;
      baseIndex = Mathf.Clamp(baseIndex, 0, count - 1);

      return Mathf.Clamp01((baseIndex + Mathf.Clamp01(legFraction)) / count);
    }
  }
}
