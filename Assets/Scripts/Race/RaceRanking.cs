using UnityEngine;

namespace Overboard.Race
{
  /// <summary>
  /// One racer's live position in the race rankings, ordered best first by
  /// <see cref="RaceManager.Rankings"/>. Progress is measured in laps plus a
  /// 0..1 fraction of the current lap so every racer is directly comparable.
  /// </summary>
  public readonly struct RaceRanking
  {
    public RaceRanking(string name, bool isPlayer, int laps, float lapProgress, bool finished, int gridIndex = -1)
    {
      Name = name;
      IsPlayer = isPlayer;
      Laps = laps;
      LapProgress = Mathf.Clamp01(lapProgress);
      Finished = finished;
      GridIndex = gridIndex;
    }

    public string Name { get; }
    public bool IsPlayer { get; }
    public int Laps { get; }
    public float LapProgress { get; }
    public bool Finished { get; }

    /// <summary>Starting grid slot (0 = pole), used to order racers before they pull apart.</summary>
    public int GridIndex { get; }

    /// <summary>Continuous race progress: completed laps plus the current lap fraction.</summary>
    public float TotalProgress => Laps + LapProgress;
  }
}
