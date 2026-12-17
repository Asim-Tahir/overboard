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
  [SerializeField] private List<Transform> _spawnPoints = new();

  private readonly HashSet<Transform> _claimedSpawnPoints = new();

  public IReadOnlyList<Transform> SpawnPoints => _spawnPoints;

  private void OnValidate()
  {
    if (_spawnPoints == null || _spawnPoints.Count == 0)
      Debug.LogWarning($"[{nameof(SpawnpointPool)}] no spawnpoints assigned on {gameObject.name}.", this);
  }

  private void Awake()
  {
    if (_spawnPoints != null && _spawnPoints.Count > 0)
      return;

    _spawnPoints.Clear();
    foreach (Transform child in transform)
      _spawnPoints.Add(child);
  }

  public Transform ClaimSpawnPoint(bool random = false)
  {
    var free = new List<Transform>();
    foreach (var spawnPoint in _spawnPoints)
    {
      if (spawnPoint != null && !_claimedSpawnPoints.Contains(spawnPoint))
        free.Add(spawnPoint);
    }

    if (free.Count == 0)
      return null;

    var claimed = random ? free[Random.Range(0, free.Count)] : free[0];
    _claimedSpawnPoints.Add(claimed);
    return claimed;
  }

  public void ReleaseSpawnPoint(Transform spawnPoint)
  {
    if (spawnPoint != null)
      _claimedSpawnPoints.Remove(spawnPoint);
  }

  public bool IsSpawnPointClaimed(Transform spawnPoint)
  {
    return spawnPoint != null && _claimedSpawnPoints.Contains(spawnPoint);
  }

  /// <summary>Grid slot of a spawnpoint (0 = first/pole), or -1 when it is not in the pool.</summary>
  public int GetSpawnPointIndex(Transform spawnPoint)
  {
    return spawnPoint != null ? _spawnPoints.IndexOf(spawnPoint) : -1;
  }
}
