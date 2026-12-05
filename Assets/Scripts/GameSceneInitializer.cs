using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

public class GameSceneInitializer : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _cinemachineCamera;
    [SerializeField] private Transform _playerSpawnPoint;

    [SerializeField] private RealisticSkateboardSO _fallbackPlayerSkateboard;
    [SerializeField] private GameObject _playerPrefab;

    private GameObject _playerInstance;
    private GameObject _skateboardInstance;
    private Rigidbody _deckRigidbody;

    private void Awake()
    {
        SpawnPlayer();
        SpawnPlayerSkateboard();

        if (_playerInstance != null)
            _deckRigidbody = FindRigidbodyChild(_skateboardInstance.transform, "Deck");

        if (
            _playerInstance != null &&
            _skateboardInstance != null &&
            _playerInstance.TryGetComponent<PlayerController>(out var playerControl) &&
            _skateboardInstance.TryGetComponent<RealisticSkateboardController>(out var skateboardController)
        )
            playerControl.SetSkateboardControl(skateboardController);

        SetupCameraTracking();
        ConnectPlayerToSkateboard();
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
        if (_playerPrefab == null || _playerSpawnPoint == null)
            return;

        _playerInstance = Instantiate(
            _playerPrefab,
            _playerSpawnPoint.position,
            _playerSpawnPoint.rotation
        );
        _playerInstance.name = "Player";
    }

    private void SpawnPlayerSkateboard()
    {
        if (_playerSpawnPoint == null)
        {
            Debug.LogError("Spawn player before spawn player skateboard.");
            return;
        }

        var skateboardToSpawn = SkateboardSelectionManager.SelectedSkateboard != null ? SkateboardSelectionManager.SelectedSkateboard : _fallbackPlayerSkateboard;

        if (skateboardToSpawn != null && skateboardToSpawn.PlayablePrefab != null)
        {
            _skateboardInstance = Instantiate(
                skateboardToSpawn.PlayablePrefab,
                _playerSpawnPoint.position,
                _playerSpawnPoint.rotation
            );
            _skateboardInstance.name = "Player Skateboard";

            if (_skateboardInstance.TryGetComponent<RealisticSkateboardMaterialController>(out var skateboardMaterialControl))
            {
                skateboardMaterialControl.AssignMaterials(skateboardToSpawn);
            }
        }
        else
        {
            Debug.LogError("The skateboard to create were not found! Assign the fallback player.");
        }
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
            Debug.LogError("Camera or skateboard is missing; can't set up camera tracking.");
            return;
        }

        _cinemachineCamera.Follow = _playerInstance.transform;
    }

    private void ConnectPlayerToSkateboard()
    {
        if (_playerInstance == null || _skateboardInstance == null || _deckRigidbody == null)
        {
            Debug.LogError("Player or skateboard is missing; can't connect player to skateboard via constraints");
            return;
        }

        #region Position Constrains
        PositionConstraint playerPositionConstraint;
        if (_playerInstance.TryGetComponent<PositionConstraint>(out var existPlayerPositionConstraint))
        {
            playerPositionConstraint = existPlayerPositionConstraint;
        }
        else
        {
            playerPositionConstraint = _playerInstance.AddComponent<PositionConstraint>();
        }

        playerPositionConstraint.AddSource(new()
        {
            sourceTransform = _deckRigidbody.transform,
            weight = 1f
        });
        playerPositionConstraint.weight = 1f;
        playerPositionConstraint.constraintActive = true;
        playerPositionConstraint.locked = true;
        // playerPositionConstraint.translationOffset = Vector3.zero + (Vector3.up * -0.4f);
        #endregion

        #region Rotation Constrains
        RotationConstraint playerRotationConstraint;
        if (_playerInstance.TryGetComponent<RotationConstraint>(out var existPlayerRotationConstraint))
        {
            playerRotationConstraint = existPlayerRotationConstraint;
        }
        else
        {
            playerRotationConstraint = _playerInstance.AddComponent<RotationConstraint>();
        }

        playerRotationConstraint.AddSource(new()
        {
            sourceTransform = _deckRigidbody.transform,
            weight = 1f
        });
        playerRotationConstraint.weight = 0.972f;
        playerRotationConstraint.constraintActive = true;
        playerRotationConstraint.locked = true;
        #endregion
    }
}
