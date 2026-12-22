using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;

using Overboard.Race;
using Overboard.Skateboard;

namespace Overboard.Player
{
    /// <summary>
    /// Spawns the player (character + physics skateboard) at a random free
    /// spawnpoint claimed from the shared <see cref="SpawnpointPool"/>, then
    /// wires camera tracking and character-to-deck constraints. Claims in
    /// Awake so rivals spawning later distribute around the player's pick.
    /// </summary>
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private SpawnpointPool _spawnpointPool;
        [SerializeField] private CinemachineCamera _cinemachineCamera;

        [SerializeField] private CharacterSO _fallbackPlayer;
        [SerializeField] private SkateboardSO _fallbackPlayerSkateboard;

        private Transform _playerSpawnPoint;
        public Transform PlayerSpawnPoint => _playerSpawnPoint;
        private CharacterSO _selectedCharacter;
        /// <summary>Character the player actually spawned as, including the fallback used when no selection is available.</summary>
        public CharacterSO SelectedCharacter => _selectedCharacter;
        private SkateboardSO _selectedSkateboard;
        /// <summary>Skateboard the player actually spawned with, including the fallback used when no selection is available.</summary>
        public SkateboardSO SelectedSkateboard => _selectedSkateboard;

        private GameObject _playerInstance;
        private GameObject _playerSkateboardInstance;
        private Rigidbody _deckRigidbody;


        private void Awake()
        {
            Spawn();
        }

        private void Start()
        {
            if (RaceManager.Instance != null && _playerInstance != null)
            {
                int gridIndex = _spawnpointPool != null ? _spawnpointPool.GetSpawnpointIndex(_playerSpawnPoint) : -1;
                RaceManager.Instance.RegisterPlayer(_playerInstance.transform, gridIndex);
            }
        }

        private void Spawn()
        {
            SelectPlayerSpawnpoint();

            SpawnPlayer();
            SpawnPlayerSkateboard();

            if (_playerInstance != null && _playerSkateboardInstance != null)
                _deckRigidbody = FindRigidbodyChild(_playerSkateboardInstance.transform, "Deck");

            if (
                _playerInstance != null &&
                _playerSkateboardInstance != null &&
                _playerInstance.TryGetComponent<PlayerCharacterController>(out var playerControl) &&
                _playerSkateboardInstance.TryGetComponent<PlayerSkateboardController>(out var skateboardControl)
            )
            {
                playerControl.SkateboardControl = skateboardControl;
                skateboardControl.ApplyStats(_selectedSkateboard, _selectedCharacter);
            }

            SetupCameraTracking();
            ConnectPlayerToSkateboard();
        }

        private void OnDestroy()
        {
            if (_spawnpointPool != null)
                _spawnpointPool.ReleaseSpawnPoint(_playerSpawnPoint);
        }

        private void OnValidate()
        {
            if (_spawnpointPool == null)
                Debug.LogWarning("Assign a spawnpoint pool.", this);

            if (_cinemachineCamera == null)
                Debug.LogWarning("Assign a cinemachine camera.", this);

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
                _selectedCharacter = selectedCharacter;
            }
            else if (_fallbackPlayer != null && _fallbackPlayer.PlayablePrefab != null)
            {
                characterPrefab = _fallbackPlayer.PlayablePrefab;
                _selectedCharacter = _fallbackPlayer;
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

            if (!_playerInstance.TryGetComponent<PlayerCharacterController>(out _))
            {
                _playerInstance.AddComponent<PlayerCharacterController>();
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
            _selectedSkateboard = skateboardToSpawn;

            if (skateboardToSpawn != null && skateboardToSpawn.PlayablePrefab != null)
            {
                _playerSkateboardInstance = Instantiate(
                    skateboardToSpawn.PlayablePrefab,
                    _playerSpawnPoint.position,
                    _playerSpawnPoint.rotation
                );
                _playerSkateboardInstance.name = "Player Skateboard";

                if (_playerSkateboardInstance.TryGetComponent<SkateboardMaterialController>(out var skateboardMaterialControl))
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
            _playerSpawnPoint = _spawnpointPool != null ? _spawnpointPool.ClaimSpawnPoint(random: true) : null;

            if (_playerSpawnPoint == null && _spawnpointPool != null && _spawnpointPool.SpawnPoints.Count > 0)
            {
                Debug.LogWarning("No free spawnpoint in the shared pool; reusing a claimed spawnpoint for the player.", this);
                var points = _spawnpointPool.SpawnPoints;
                _playerSpawnPoint = points[Random.Range(0, points.Count)];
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
            if (_playerInstance == null || _playerSkateboardInstance == null || _deckRigidbody == null)
            {
                Debug.LogError("Player or skateboard is missing; can't connect player to skateboard via constraints");
                return;
            }

            #region Position Constrains
            var playerSkateboardControl = _playerSkateboardInstance.GetComponentInChildren<BaseSkateboardController>(true);
            var riderSource = playerSkateboardControl != null ? playerSkateboardControl.LeanTransform : _deckRigidbody.transform;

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
                sourceTransform = riderSource,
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
                sourceTransform = riderSource,
                weight = 1f
            });
            playerRotationConstraint.weight = 0.972f;
            playerRotationConstraint.constraintActive = true;
            playerRotationConstraint.locked = true;
            #endregion
        }

    }
}
