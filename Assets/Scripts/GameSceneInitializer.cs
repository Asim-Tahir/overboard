using UnityEngine;

public class GameSceneInitializer : MonoBehaviour
{
    [SerializeField] private Transform _playerSpawnPoint;

    [SerializeField] private Skateboard _fallbackSkateboard;

    private GameObject _currentInstance;

    private void Awake()
    {
        var skateboardToSpawn = SkateboardSelectionManager.SelectedSkateboard != null ? SkateboardSelectionManager.SelectedSkateboard : _fallbackSkateboard;

        if (skateboardToSpawn != null && skateboardToSpawn.PlayablePrefab != null)
        {
            _currentInstance = Instantiate(
                skateboardToSpawn.PlayablePrefab,
                _playerSpawnPoint.position,
                _playerSpawnPoint.rotation
            );
            _currentInstance.transform.localScale = new Vector3(6, 6, 6);
        }
        else
        {
            Debug.LogError("Doğrulacak kaykay bulunamadı! Fallback kaykay ataması yapın");
        }
    }
}
