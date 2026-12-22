using System.Collections.Generic;
using NaughtyAttributes;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using Unity.Scripting.LifecycleManagement;

using Overboard.Player;
using Overboard.Race;
using Overboard.Skateboard;
using Overboard.Skateboard.Enums;

namespace Overboard.Rival
{
    /// <summary>Spawns rivals at free spawnpoints.</summary>
    [NoAutoStaticsCleanup]
    public class RivalSpawner : MonoBehaviour
    {
        private const string RIVALS_RESOURCES_FOLDER = "Rivals";
        private const string RIVAL_SKATEBOARD_LAYER_NAME = "Rival Skateboard";

        [SerializeField] private SpawnpointPool _spawnpointPool;

        [SerializeField] private NavMeshSurface _navMeshSurface;

        [SerializeField] private RaceRouteManager _routeManager;
        [SerializeField, Min(1)] private int _rivalCount = 1;

        [
            SerializeField,
            Layer,
            Tooltip("Rival skateboards live on this layer and ignore collisions with each other so rivals cannot pile up and block the racing line.")
        ]
        private int _rivalSkateboardLayer;

        private readonly List<RivalSO> _rivalsPool = new();

        private CharacterSO _playerCharacter;

        private static int _ignoredRivalSkateboardLayer = -1;

        private readonly List<RivalBrain> _spawnedRivals = new();
        private readonly List<Transform> _claimedSpawnpoints = new();
        private readonly List<CharacterSO> _claimedCharacters = new();
        private readonly HashSet<string> _claimedDisplayNames = new();

        private void Awake()
        {
            if (_rivalSkateboardLayer < 0)
                _rivalSkateboardLayer = LayerMask.NameToLayer(RIVAL_SKATEBOARD_LAYER_NAME);
        }

        private void Start()
        {
            if (_ignoredRivalSkateboardLayer != _rivalSkateboardLayer)
            {
                Physics.IgnoreLayerCollision(_rivalSkateboardLayer, _rivalSkateboardLayer, true);
                _ignoredRivalSkateboardLayer = _rivalSkateboardLayer;
            }

            _rivalsPool.AddRange(Resources.LoadAll<RivalSO>(RIVALS_RESOURCES_FOLDER));

            if (_rivalsPool.Count == 0)
                Debug.LogError($"[{nameof(RivalSpawner)}] no RivalSOs found in \"Resources/{RIVALS_RESOURCES_FOLDER}\"; rivals need character and skateboard pairs to spawn.", this);

            _playerCharacter = FindAnyObjectByType<PlayerSpawner>()?.SelectedCharacter;

            SpawnRivals();

            if (RaceManager.Instance == null)
                return;

            foreach (var rival in _spawnedRivals)
                RaceManager.Instance.RegisterRival(rival);
        }

        private void OnDestroy()
        {
            if (_spawnpointPool == null)
                return;

            foreach (var spawnpoint in _claimedSpawnpoints)
                _spawnpointPool.ReleaseSpawnPoint(spawnpoint);
        }

        private void SpawnRivals()
        {
            for (int i = 0; i < _rivalCount; i++)
            {
                var rival = SpawnRival();
                if (rival != null)
                    _spawnedRivals.Add(rival);
            }
        }

        private Transform ResolveRivalStartpoint()
        {
            var claimedSpawnpoint = _spawnpointPool != null ? _spawnpointPool.ClaimSpawnPoint() : null;

            if (claimedSpawnpoint != null)
                _claimedSpawnpoints.Add(claimedSpawnpoint);

            return claimedSpawnpoint;
        }

        private RivalBrain SpawnRival()
        {
            var rival = PickRandomRival();
            var rivalIndex = _spawnedRivals.Count;

            if (rival == null)
            {
                Debug.LogError($"[{nameof(RivalSpawner)}] no RivalSO left pairing a leftover character (the player's character is excluded) with a playable skateboard; add more RivalSOs or character assets.", this);
                return null;
            }

            var character = rival.Character;
            var skateboard = rival.Skateboard;

            var startpoint = ResolveRivalStartpoint();

            if (startpoint == null)
            {
                Debug.LogError($"[{nameof(RivalSpawner)}] no free spawnpoint left in the pool for a rival; add more spawnpoints or reduce Rival Count.", this);
                return null;
            }

            _claimedCharacters.Add(character);

            var root = Instantiate(character.PlayablePrefab, startpoint.position, startpoint.rotation);
            root.name = $"Rival {rivalIndex + 1}";

            Debug.Log($"[{nameof(RivalSpawner)}] rival '{(!string.IsNullOrEmpty(rival.Name) ? rival.Name : character.Name)}' spawned with character '{character.Name}' and skateboard '{(skateboard != null ? skateboard.Name : "none")}' at pace {rival.Pace:F1}.", this);

            if (!root.TryGetComponent<Animator>(out var animator))
                animator = root.AddComponent<Animator>();

            animator.applyRootMotion = false;

            var characterControl = root.TryGetComponent<RivalCharacterController>(out var existingCharacterControl)
                ? existingCharacterControl
                : root.AddComponent<RivalCharacterController>();

            var agent = root.TryGetComponent<NavMeshAgent>(out var existingAgent) ? existingAgent : root.AddComponent<NavMeshAgent>();
            ConfigureRivalAgent(agent);

            var brain = root.TryGetComponent<RivalBrain>(out var existingBrain) ? existingBrain : root.AddComponent<RivalBrain>();
            brain.DisplayName = ClaimDisplayName(character.Name);
            brain.GridIndex = _spawnpointPool != null ? _spawnpointPool.GetSpawnpointIndex(startpoint) : rivalIndex;

            var skateboardControl = SpawnRivalSkateboard(skateboard, root);
            brain.SkateboardControl = skateboardControl;
            characterControl.SkateboardControl = skateboardControl;
            skateboardControl?.ApplyStats(skateboard, rival.Character);

            float paceMultiplier = BaseSkateboardController.GetSpeedMultiplier(rival.Character);
            brain.Initialize(_routeManager, rival.Pace * paceMultiplier);

            return brain;
        }

        private void ConfigureRivalAgent(NavMeshAgent agent)
        {
            if (_navMeshSurface != null && NavMesh.CalculateTriangulation().vertices.Length > 0)
                agent.agentTypeID = _navMeshSurface.agentTypeID;
            agent.speed = 9f;
            agent.acceleration = 8f;
            agent.angularSpeed = 300f;
            agent.stoppingDistance = 0.5f;
            agent.autoBraking = false;
            agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
            agent.updatePosition = false;
            agent.updateRotation = false;

            if (agent.isOnNavMesh)
                agent.isStopped = true;
        }

        /// <summary>Keeps ranking names unique when two rivals share a display name.</summary>
        private string ClaimDisplayName(string baseName)
        {
            string name = string.IsNullOrEmpty(baseName) ? "Rival" : baseName;
            string candidate = name;
            int suffix = 2;

            while (!_claimedDisplayNames.Add(candidate))
                candidate = $"{name} {suffix++}";

            return candidate;
        }

        private RivalSO PickRandomRival()
        {
            var rivalPool = _rivalsPool.FindAll(IsRivalSelectable);
            return rivalPool.Count > 0 ? rivalPool[Random.Range(0, rivalPool.Count)] : null;
        }

        private bool IsRivalSelectable(RivalSO rival)
        {
            if (rival == null || rival.Character == null || rival.Character.PlayablePrefab == null)
                return false;

            if (rival.Character == CharacterSelectionManager.SelectedCharacter)
                return false;

            if (rival.Character == _playerCharacter)
                return false;

            if (_claimedCharacters.Contains(rival.Character))
                return false;

            return rival.Skateboard != null && rival.Skateboard.PlayablePrefab != null;
        }

        private RivalSkateboardController SpawnRivalSkateboard(SkateboardSO skateboard, GameObject rivalRoot)
        {
            if (skateboard == null || skateboard.PlayablePrefab == null)
            {
                Debug.LogWarning($"[{nameof(RivalSpawner)}] rival skateboard pool is empty; rival will have no board.", this);
                return null;
            }

            var board = Instantiate(skateboard.PlayablePrefab, rivalRoot.transform.position, rivalRoot.transform.rotation);
            board.name = $"{rivalRoot.name} Skateboard";

            foreach (var boardTransform in board.GetComponentsInChildren<Transform>(true))
                boardTransform.gameObject.layer = _rivalSkateboardLayer;

            var skateboardControl = board.TryGetComponent<RivalSkateboardController>(out var existingControl)
                ? existingControl
                : board.AddComponent<RivalSkateboardController>();

            Transform leanPivot = null;

            if (board.TryGetComponent<PlayerSkateboardController>(out var playerControl))
            {
                leanPivot = playerControl.LeanTransform;
                DestroyImmediate(playerControl);
            }

            AssignBoardWiring(board, skateboardControl, leanPivot);

            if (board.TryGetComponent<SkateboardMaterialController>(out var materialControl))
                materialControl.AssignMaterials(skateboard);

            AttachCharacterToBoard(rivalRoot, skateboardControl.LeanTransform);

            return skateboardControl;
        }

        private void AssignBoardWiring(GameObject board, RivalSkateboardController skateboardControl, Transform leanPivot)
        {
            var deckRigidBody = FindDeckRigidbody(board);
            var truckEntries = BuildTruckEntries(board, deckRigidBody);
            var wheelControls = BuildWheelControls(board);

            skateboardControl.AssignWiring(deckRigidBody, truckEntries, wheelControls, leanPivot);

            if (deckRigidBody == null)
                Debug.LogWarning($"[{nameof(RivalSpawner)}] no Deck Rigidbody found on rival board '{board.name}'.", this);
        }

        private static Rigidbody FindDeckRigidbody(GameObject board)
        {
            Rigidbody fallback = null;

            foreach (var rigidbody in board.GetComponentsInChildren<Rigidbody>(true))
            {
                if (fallback == null)
                    fallback = rigidbody;

                if (rigidbody.gameObject.name == "Deck")
                    return rigidbody;
            }

            return fallback;
        }

        private static SkateboardTruckEntry[] BuildTruckEntries(GameObject board, Rigidbody deckRigidBody)
        {
            var entries = new List<SkateboardTruckEntry>();
            var wheelCenters = new List<Vector3>();

            foreach (var wheel in board.GetComponentsInChildren<WheelCollider>(true))
                wheelCenters.Add(wheel.center);

            foreach (var hangerName in new[] { "Truck_Hanger_Front", "Truck_Hanger_Rear" })
            {
                var hangerTransform = FindTransformByName(board, hangerName);
                if (hangerTransform == null)
                    continue;

                bool isFront = hangerName.Contains("Front");

                var pivot = Vector3.zero;
                var pivotCount = 0;

                foreach (var center in wheelCenters)
                {
                    if (Mathf.Sign(center.z) != (isFront ? 1f : -1f))
                        continue;

                    pivot += center;
                    pivotCount++;
                }

                if (pivotCount > 0)
                    pivot /= pivotCount;

                entries.Add(new SkateboardTruckEntry
                {
                    Hanger = hangerTransform,
                    Pivot = pivot,
                    RotationDirection = isFront
                        ? SkateboardTruckRotationDirection.Normal
                        : SkateboardTruckRotationDirection.Reversed,
                    BaseLocalRotation = deckRigidBody != null
                        ? Quaternion.Inverse(deckRigidBody.rotation) * hangerTransform.rotation
                        : hangerTransform.rotation
                });
            }

            return entries.ToArray();
        }

        private static SkateboardWheelController[] BuildWheelControls(GameObject board)
        {
            var orderedNames = new[]
            {
                "Wheel_FrontRight",
                "Wheel_RearRight",
                "Wheel_RearLeft",
                "Wheel_FrontLeft"
            };

            var controls = new List<SkateboardWheelController>();

            foreach (var wheelName in orderedNames)
            {
                var wheelTransform = FindTransformByName(board, wheelName);
                if (wheelTransform != null && wheelTransform.TryGetComponent<SkateboardWheelController>(out var wheelControl))
                    controls.Add(wheelControl);
            }

            foreach (var wheelControl in board.GetComponentsInChildren<SkateboardWheelController>(true))
            {
                if (!controls.Contains(wheelControl))
                    controls.Add(wheelControl);
            }

            return controls.ToArray();
        }

        private static Transform FindTransformByName(GameObject root, string targetName)
        {
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name == targetName)
                    return transform;
            }

            return null;
        }

        private void AttachCharacterToBoard(GameObject rivalRoot, Transform deck)
        {
            if (deck == null)
                return;

            var positionConstraint = rivalRoot.TryGetComponent<PositionConstraint>(out var existingPosition)
                ? existingPosition
                : rivalRoot.AddComponent<PositionConstraint>();
            positionConstraint.AddSource(new ConstraintSource
            {
                sourceTransform = deck,
                weight = 1f
            });
            positionConstraint.weight = 1f;
            positionConstraint.constraintActive = true;
            positionConstraint.locked = true;

            var rotationConstraint = rivalRoot.TryGetComponent<RotationConstraint>(out var existingRotation)
                ? existingRotation
                : rivalRoot.AddComponent<RotationConstraint>();
            rotationConstraint.AddSource(new ConstraintSource
            {
                sourceTransform = deck,
                weight = 1f
            });
            rotationConstraint.weight = 0.972f;
            rotationConstraint.constraintActive = true;
            rotationConstraint.locked = true;
        }
    }
}
