using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

public class GameSceneInitializer : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _cinemachineCamera;
    [SerializeField] private List<Transform> _spawnPoints;

    [SerializeField] private CharacterSO _fallbackPlayer;
    [SerializeField] private RealisticSkateboardSO _fallbackPlayerSkateboard;

    private int _playerSpawnpointIndex = 0;
    private Transform _playerSpawnPoint;

    private GameObject _playerInstance;
    private GameObject _playerSkateboardInstance;
    private Rigidbody _deckRigidbody;

    private void Awake()
    {
        SelectPlayerSpawnpoint();

        SpawnPlayer();
        SpawnPlayerSkateboard();

        if (_playerInstance != null && _playerSkateboardInstance != null)
            _deckRigidbody = FindRigidbodyChild(_playerSkateboardInstance.transform, "Deck");

        if (
            _playerInstance != null &&
            _playerSkateboardInstance != null &&
            _playerInstance.TryGetComponent<PlayerController>(out var playerControl) &&
            _playerSkateboardInstance.TryGetComponent<RealisticSkateboardController>(out var skateboardController)
        )
            playerControl.SetSkateboardControl(skateboardController);

        SetupCameraTracking();
        ConnectPlayerToSkateboard();
    }

    private void OnValidate()
    {
        if (_cinemachineCamera == null)
            Debug.LogWarning("Assign a cinemachine camera.", this);

        if (_spawnPoints == null || _spawnPoints.Count == 0)
            Debug.LogWarning("Assign spawn points.", this);

        if (_fallbackPlayerSkateboard == null)
            Debug.LogWarning("Assign a fallback skateboard.", this);

        if (_fallbackPlayer == null)
            Debug.LogWarning("Assign a fallback character.", this);
    }

    private void SpawnPlayer()
    {
        if (_playerSpawnPoint == null)
            return;

        GameObject characterPrefab = null;

        var selectedCharacter = CharacterSelectionManager.SelectedCharacter;
        if (selectedCharacter != null && selectedCharacter.PlayablePrefab != null)
        {
            characterPrefab = selectedCharacter.PlayablePrefab;
        }
        else if (_fallbackPlayer != null && _fallbackPlayer.PlayablePrefab != null)
        {
            characterPrefab = _fallbackPlayer.PlayablePrefab;
        }

        if (characterPrefab == null)
        {
            Debug.LogError("No character prefab to spawn. Assign a character or fallback character.");
            return;
        }

        _playerInstance = Instantiate(
            characterPrefab,
            _playerSpawnPoint.position,
            _playerSpawnPoint.rotation
        );
        _playerInstance.name = "Player";

        if (!_playerInstance.TryGetComponent<Animator>(out _))
        {
            _playerInstance.AddComponent<Animator>();
        }

        if (!_playerInstance.TryGetComponent<PlayerController>(out _))
        {
            _playerInstance.AddComponent<PlayerController>();
        }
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
            _playerSkateboardInstance = Instantiate(
                skateboardToSpawn.PlayablePrefab,
                _playerSpawnPoint.position,
                _playerSpawnPoint.rotation
            );
            _playerSkateboardInstance.name = "Player Skateboard";

            if (_playerSkateboardInstance.TryGetComponent<RealisticSkateboardMaterialController>(out var skateboardMaterialControl))
            {
                skateboardMaterialControl.AssignMaterials(skateboardToSpawn);
            }
        }
        else
        {
            Debug.LogError("The skateboard to create were not found! Assign the fallback player.");
        }
    }

    private void SelectPlayerSpawnpoint()
    {
        if (_spawnPoints == null || _spawnPoints.Count == 0) return;

        _playerSpawnpointIndex = Random.Range(0, _spawnPoints.Count);
        _playerSpawnPoint = _spawnPoints[_playerSpawnpointIndex];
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
        if (_playerInstance == null || _playerSkateboardInstance == null || _deckRigidbody == null)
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
