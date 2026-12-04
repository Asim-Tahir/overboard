using Unity.Cinemachine;
using UnityEngine;

public class GameSceneInitializer : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _cinemachineCamera;
    [SerializeField] private Transform _playerSpawnPoint;

    [SerializeField] private RealisticSkateboardSO _fallbackPlayerSkateboard;
    [SerializeField] private GameObject _playerPrefab;

    private GameObject _playerInstance;
    private GameObject _skateboardInstance;

    private void Awake()
    {
        SpawnPlayer();
        SpawnPlayerSkateboard();

        SetupCameraTracking();
    }

    private void OnValidate()
    {
        if (_cinemachineCamera == null)
            Debug.LogWarning("Assign a cinemachine camera.", this);

        if (_playerSpawnPoint == null)
            Debug.LogWarning("Assign a player spawn point.", this);

        if (_fallbackPlayerSkateboard == null)
            Debug.LogWarning("Assign a fallback skateboard.", this);

        if (_playerPrefab == null)
            Debug.LogWarning("Assign a player prefab.", this);
    }

    private void SpawnPlayer()
    {
        if (_playerPrefab == null || _playerSpawnPoint == null || _cinemachineCamera == null)
            return;

        _playerInstance = Instantiate(
            _playerPrefab,
            _playerSpawnPoint.position,
            _playerSpawnPoint.rotation
        );
        _playerInstance.name = "Player";
    }

    private Rigidbody FindRigidbodyChild(Transform parent, string childName)
    {
        foreach (var rb in parent.GetComponentsInChildren<Rigidbody>(false))
        {
            if (rb.gameObject.name == childName)
                return rb;
        }

        return null;
    }

    private void SetupCameraTracking()
    {
        if (_cinemachineCamera == null || _playerInstance == null)
        {
            Debug.LogError("Camera or player is missing; can't set up camera tracking.");
            return;
        }

        var deckRigidbody = FindRigidbodyChild(_playerInstance.transform, "Deck");

        if (deckRigidbody == null)
        {
            Debug.LogError("Couldn't find a Rigidbody on a child named 'Deck'.");
            return;
        }

        _cinemachineCamera.Follow = deckRigidbody.transform;
        _cinemachineCamera.LookAt = _playerInstance.transform;
    }

    private void SpawnPlayerSkateboard()
    {
        if (_playerInstance == null)
        {
            Debug.LogError("Spawn player before spawn player skateboard.");
            return;
        }

        var skateboardToSpawn = SkateboardSelectionManager.SelectedSkateboard != null ? SkateboardSelectionManager.SelectedSkateboard : _fallbackPlayerSkateboard;

        if (skateboardToSpawn != null && skateboardToSpawn.PlayablePrefab != null)
        {
            _skateboardInstance = Instantiate(
                skateboardToSpawn.PlayablePrefab,
                _playerInstance.transform,
                false
            );
            _skateboardInstance.name = "Player Skateboard";

            if (_skateboardInstance.TryGetComponent<RealisticSkateboardMaterialController>(out var skateboardMaterialControl))
            {
                skateboardMaterialControl.AssignMaterials(skateboardToSpawn);
            }
        }
        else
        {
            Debug.LogError("Oluşturulacak oyuncu ve kaykayı bulunamadı! Yedek oyuncu ve kaykayının atamasını yapın.");
        }
    }
}
