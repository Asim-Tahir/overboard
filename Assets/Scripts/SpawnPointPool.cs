using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shared spawnpoint pool for the scene. Spawners claim points from this
/// pool; a claimed point is never handed out twice, so every racer gets a
/// distinct spawnpoint. Claim state lives on this component instance, so it
/// resets naturally with the scene.
/// </summary>
public class SpawnpointPool : MonoBehaviour
{
  [Tooltip("Spawnpoints racers are placed at. If empty, direct children are used.")]
  [SerializeField] private List<Transform> _spawnpoints = new();

  private readonly HashSet<Transform> _claimedSpawnPoints = new();

  public IReadOnlyList<Transform> SpawnPoints => _spawnpoints;

  private void OnValidate()
  {
    if (_spawnpoints == null || _spawnpoints.Count == 0)
      Debug.LogWarning($"[{nameof(SpawnpointPool)}] no spawnpoints assigned on {gameObject.name}.", this);
  }

  private void Awake()
  {
    if (_spawnpoints != null && _spawnpoints.Count > 0)
      return;

    _spawnpoints.Clear();
    foreach (Transform child in transform)
      _spawnpoints.Add(child);
  }

  public Transform ClaimSpawnPoint(bool random = false)
  {
    var free = new List<Transform>();
    foreach (var spawnpoint in _spawnpoints)
    {
      if (spawnpoint != null && !_claimedSpawnPoints.Contains(spawnpoint))
        free.Add(spawnpoint);
    }

    if (free.Count == 0)
      return null;

    var claimed = random ? free[Random.Range(0, free.Count)] : free[0];
    _claimedSpawnPoints.Add(claimed);
    return claimed;
  }

  public void ReleaseSpawnPoint(Transform spawnpoint)
  {
    if (spawnpoint != null)
      _claimedSpawnPoints.Remove(spawnpoint);
  }

  public bool IsSpawnPointClaimed(Transform spawnpoint)
  {
    return spawnpoint != null && _claimedSpawnPoints.Contains(spawnpoint);
  }

  /// <summary>Grid slot of a spawnpoint (0 = first/pole), or -1 when it is not in the pool.</summary>
  public int GetSpawnpointIndex(Transform spawnpoint)
  {
    return spawnpoint != null ? _spawnpoints.IndexOf(spawnpoint) : -1;
  }
}
