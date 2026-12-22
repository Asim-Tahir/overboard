using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

using Overboard.Race;
using Overboard.Units;

namespace Overboard.Rival
{
  [RequireComponent(typeof(NavMeshAgent))]
  [RequireComponent(typeof(RivalCharacterController))]
  public class RivalBrain : MonoBehaviour
  {
    private string _displayName;

    /// <summary>Name shown in the race rankings, falling back to the object name.</summary>
    public string DisplayName
    {
      get => string.IsNullOrEmpty(_displayName) ? gameObject.name : _displayName;
      set => _displayName = value;
    }

    /// <summary>Starting grid slot (0 = pole), used to seed the initial ranking.</summary>
    public int GridIndex = -1;

    [Header("Route")]
    [SerializeField] private RaceRouteManager _routeManager;
    [SerializeField] private float _basePace = 9f;
    public float BasePace => _basePace;
    [SerializeField] private float _lookaheadDistance = 8f;
    [SerializeField] private float _replanInterval = 1.5f;
    [SerializeField] private float _maxPathDeviation = 4f;

    [Header("Animation")]
    [SerializeField] private float _maxSteerAngle = 120f;

    [Header("Stuck Recovery")]
    [SerializeField] private float _stuckSpeedThreshold = 0.3f;
    [SerializeField] private float _stuckDuration = 2.5f;
    private float _stuckTimer;
    private bool _repathedWhileStuck;

    private NavMeshAgent _agent;
    private RivalCharacterController _characterControl;

    [Header("Skateboard")]
    [HideInInspector] public RivalSkateboardController SkateboardControl;

    private readonly RaceCheckpointProgressTracker _tracker = new();
    public float Progress => _tracker.GetProgress(_legFraction);
    public int CompletedLaps => _tracker.Laps;
    private Vector3 _previousPosition;
    private bool _isRacing;

    private NavMeshPath _path;
    private readonly List<Vector3> _pathCorners = new();
    private readonly List<float> _pathArcLengths = new();
    private NavMeshPathStatus _pathStatus;
    private float _pathLength;
    private float _closestArc;
    private float _pathDeviation;
    private float _legFraction;
    private float _legTravelledBase;
    private int _pathCheckpointIndex = -1;
    private float _replanTimer;
    private bool _hasPath;

    private float _lastPumpInput;
    private float _pumpTimer;
    public float LastSteerAngle { get; private set; }

    private Vector3 BoardVelocity => SkateboardControl != null ? SkateboardControl.Velocity : Vector3.zero;

    private void Awake()
    {
      _path = new NavMeshPath();
      _agent = GetComponent<NavMeshAgent>();
      _characterControl = GetComponent<RivalCharacterController>();
      EnsureSkateboardControl();
    }

    private void Start()
    {
      EnsureSkateboardControl();
    }

    private void Update()
    {
      if (!_isRacing || _agent == null || _routeManager == null)
        return;

      EnsureSkateboardControl();

      float targetSpeed = RaceManager.Instance != null
        ? RaceManager.Instance.GetTargetSpeed(this)
        : _basePace;
      _agent.speed = Mathf.Max(0f, targetSpeed);

      UpdateCheckpointCrossing();
      UpdatePathFollowing();
      UpdateDriving(targetSpeed);
      bool warped = UpdateStuckRecovery();

      if (!warped)
        _previousPosition = transform.position;
    }

    public void Initialize(RaceRouteManager route, float pace)
    {
      if (route == null)
        Debug.LogWarning($"[{nameof(RivalBrain)}] initialized with null route on {gameObject.name}.", this);

      _routeManager = route;
      _basePace = pace;
      EnsureSkateboardControl();

      if (NavMesh.SamplePosition(transform.position, out var hit, 5f, NavMesh.AllAreas))
      {
        SkateboardControl?.WarpTo(hit.position, transform.rotation);
        _agent.Warp(hit.position);

        if (!_agent.isOnNavMesh)
        {
          _agent.enabled = false;
          transform.position = hit.position;
          _agent.enabled = true;
        }
      }

      ResetToRouteStart();
    }

    public void SetBasePace(float pace)
    {
      _basePace = pace;
    }

    public void StartRacing()
    {
      if (_agent == null || _routeManager == null)
        return;

      _isRacing = true;

      if (_agent.isOnNavMesh)
        _agent.isStopped = false;

      _tracker.Reset(_routeManager, transform.position);
      _previousPosition = transform.position;
      _legFraction = 0f;
      ReplanPath();
    }

    public void StopRacing()
    {
      _isRacing = false;

      if (_agent != null && _agent.isOnNavMesh)
        _agent.isStopped = true;

      _characterControl?.SetPushing(false);
      _characterControl?.SetJumping(false);
      SkateboardControl?.ResetAnimation();
      LastSteerAngle = 0f;
    }

    public void ResetToRouteStart()
    {
      _isRacing = false;
      _lastPumpInput = 0f;
      _stuckTimer = 0f;
      _repathedWhileStuck = false;

      _tracker.Reset(_routeManager, transform.position);
      _previousPosition = transform.position;
      ClearPath();
      _replanTimer = 0f;

      if (_agent != null)
      {
        if (_agent.isOnNavMesh)
          _agent.isStopped = true;

        _agent.speed = _basePace;
      }

      _characterControl?.SetPushing(false);
      SkateboardControl?.ResetAnimation();
    }

    private void EnsureSkateboardControl()
    {
      if (SkateboardControl == null)
        SkateboardControl = GetComponentInChildren<RivalSkateboardController>(true);
    }

    private void UpdateCheckpointCrossing()
    {
      int crossed = _tracker.Update(_previousPosition, transform.position);
      if (crossed >= 0)
        ReplanPath();
    }

    private void UpdatePathFollowing()
    {
      _replanTimer += Time.deltaTime;

      if (!_hasPath)
      {
        if (_replanTimer >= _replanInterval)
          ReplanPath();

        return;
      }

      UpdateClosestPointOnPath();

      if (_replanTimer >= _replanInterval || _pathDeviation > _maxPathDeviation)
        ReplanPath();
    }

    private void ReplanPath()
    {
      ReplanPath(transform.position);
    }

    private void ReplanPath(Vector3 fromPosition)
    {
      _replanTimer = 0f;

      if (_routeManager == null || _routeManager.CheckpointCount == 0)
      {
        ClearPath();
        return;
      }

      var checkpoint = _routeManager.GetCheckpoint(_tracker.NextIndex);
      if (checkpoint == null)
      {
        ClearPath();
        return;
      }

      if (_tracker.NextIndex != _pathCheckpointIndex)
      {
        _legTravelledBase = 0f;
        _pathCheckpointIndex = _tracker.NextIndex;
      }
      else if (_hasPath)
      {
        _legTravelledBase += _closestArc;
      }

      if (
        !TrySnapToNavMesh(checkpoint.Position, 3f, out var destination) ||
        !TrySnapToNavMesh(fromPosition, 4f, out var start)
      )
      {
        ClearPath();
        return;
      }

      NavMesh.CalculatePath(start, destination, NavMesh.AllAreas, _path);

      if (
        _path.status == NavMeshPathStatus.PathInvalid &&
        TrySnapToNavMesh(fromPosition, 10f, out var retryStart) &&
        TrySnapToNavMesh(checkpoint.Position, 10f, out var retryDestination) &&
        (retryStart != start || retryDestination != destination)
      )
      {
        start = retryStart;
        destination = retryDestination;
        NavMesh.CalculatePath(start, destination, NavMesh.AllAreas, _path);
      }

      _pathStatus = _path.status;

      _pathCorners.Clear();
      _pathArcLengths.Clear();
      _pathLength = 0f;

      var corners = _path.corners;
      if (corners != null)
      {
        foreach (var corner in corners)
        {
          if (_pathCorners.Count > 0)
            _pathLength += Vector3.Distance(_pathCorners[_pathCorners.Count - 1], corner);

          _pathCorners.Add(corner);
          _pathArcLengths.Add(_pathLength);
        }
      }

      _hasPath = _pathCorners.Count > 0;
      _closestArc = 0f;
      _legFraction = 0f;

      if (_hasPath)
        UpdateClosestPointOnPath();
    }

    private void ClearPath()
    {
      _hasPath = false;
      _pathCorners.Clear();
      _pathArcLengths.Clear();
      _pathLength = 0f;
      _closestArc = 0f;
      _legFraction = 0f;
      _legTravelledBase = 0f;
      _pathCheckpointIndex = -1;
      _pathDeviation = 0f;
    }

    private static bool TrySnapToNavMesh(Vector3 position, float radius, out Vector3 snapped)
    {
      if (NavMesh.SamplePosition(position, out var hit, radius, NavMesh.AllAreas))
      {
        snapped = hit.position;
        return true;
      }

      snapped = position;
      return false;
    }

    private void UpdateClosestPointOnPath()
    {
      _pathDeviation = float.MaxValue;
      _legFraction = 0f;

      if (!_hasPath || _pathCorners.Count == 0)
        return;

      var position = transform.position;
      position.y = 0f;

      if (_pathCorners.Count == 1)
      {
        _closestArc = 0f;
        var only = _pathCorners[0];
        float dx = position.x - only.x;
        float dz = position.z - only.z;
        _pathDeviation = Mathf.Sqrt(dx * dx + dz * dz);
        return;
      }

      float bestDistanceSq = float.MaxValue;
      float bestArc = 0f;

      for (int i = 0; i < _pathCorners.Count - 1; i++)
      {
        var a = _pathCorners[i];
        var b = _pathCorners[i + 1];
        float segmentX = b.x - a.x;
        float segmentZ = b.z - a.z;
        float segmentLengthSq = segmentX * segmentX + segmentZ * segmentZ;
        float t = segmentLengthSq > 0.0001f
          ? Mathf.Clamp01(((position.x - a.x) * segmentX + (position.z - a.z) * segmentZ) / segmentLengthSq)
          : 0f;

        float pointX = a.x + segmentX * t;
        float pointZ = a.z + segmentZ * t;
        float dx = position.x - pointX;
        float dz = position.z - pointZ;
        float distanceSq = dx * dx + dz * dz;

        if (distanceSq < bestDistanceSq)
        {
          bestDistanceSq = distanceSq;
          bestArc = _pathArcLengths[i] + t * Mathf.Sqrt(segmentLengthSq);
        }
      }

      _closestArc = bestArc;
      _pathDeviation = Mathf.Sqrt(bestDistanceSq);

      float legTotal = _legTravelledBase + _pathLength;
      _legFraction = legTotal > 0.0001f
        ? Mathf.Clamp01((_legTravelledBase + bestArc) / legTotal)
        : 0f;
    }

    private Vector3 GetPointAlongPath(float arc)
    {
      if (_pathCorners.Count == 0)
        return transform.position;

      if (_pathCorners.Count == 1 || arc <= 0f)
        return _pathCorners[0];

      float clamped = Mathf.Min(arc, _pathLength);

      for (int i = 1; i < _pathCorners.Count; i++)
      {
        if (clamped > _pathArcLengths[i])
          continue;

        float segmentLength = _pathArcLengths[i] - _pathArcLengths[i - 1];
        float t = segmentLength > 0.0001f ? (clamped - _pathArcLengths[i - 1]) / segmentLength : 0f;
        return Vector3.Lerp(_pathCorners[i - 1], _pathCorners[i], t);
      }

      return _pathCorners[_pathCorners.Count - 1];
    }

    private Vector3 GetTangentAlongPath(float arc, Vector3 fallback)
    {
      var tangent = GetPointAlongPath(arc + 2f) - GetPointAlongPath(arc);
      tangent.y = 0f;
      return tangent.sqrMagnitude > 0.0001f ? tangent.normalized : fallback;
    }

    private Vector3 GetAimPoint()
    {
      if (!_hasPath || _pathCorners.Count == 0)
      {
        var checkpoint = _routeManager != null ? _routeManager.GetCheckpoint(_tracker.NextIndex) : null;

        if (checkpoint == null)
          return transform.position;

        var toCheckpoint = checkpoint.Position - transform.position;
        toCheckpoint.y = 0f;

        if (toCheckpoint.sqrMagnitude <= 0.0001f)
          return transform.position;

        var aimPoint = transform.position + toCheckpoint.normalized * (_lookaheadDistance * 2f);
        return TrySnapToNavMesh(aimPoint, 5f, out var snapped) ? snapped : aimPoint;
      }

      if (_pathCorners.Count == 1)
        return _pathCorners[0];

      return GetPointAlongPath(_closestArc + _lookaheadDistance);
    }

    private void UpdateDriving(float targetSpeed)
    {
      float steerAngle = 0f;
      var aimPoint = GetAimPoint();
      var toTarget = aimPoint - transform.position;
      toTarget.y = 0f;

      if (toTarget.sqrMagnitude > 0.01f)
      {
        var forward = SkateboardControl != null ? SkateboardControl.DeckForward : Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        if (forward.sqrMagnitude > 0.0001f)
          steerAngle = Vector3.SignedAngle(forward.normalized, toTarget.normalized, Vector3.up);
      }

      LastSteerAngle = steerAngle;

      float lean = _maxSteerAngle > 0f ? Mathf.Clamp(steerAngle / _maxSteerAngle, -0.8f, 0.8f) : 0f;
      SkateboardControl?.SetLeanInput(lean);

      float forwardSpeed = SkateboardControl != null ? SkateboardControl.ForwardSpeed : 0f;
      float steerAmount = Mathf.Clamp01(Mathf.Abs(steerAngle) / 90f);
      float cornerTarget = SpeedConversions.ToKilometersPerHour(targetSpeed * (1f - 0.65f * steerAmount));
      bool braking = forwardSpeed > cornerTarget + SpeedConversions.ToKilometersPerHour(1f);
      bool pumping = !braking && forwardSpeed < cornerTarget - SpeedConversions.ToKilometersPerHour(0.3f);

      float desiredPump = braking ? -1f : pumping ? 1f : 0f;
      if (desiredPump != _lastPumpInput)
      {
        _lastPumpInput = desiredPump;
        _pumpTimer = 0f;
        SkateboardControl?.SetPumpInput(desiredPump);
      }
      else if (desiredPump != 0f)
      {
        _pumpTimer += Time.deltaTime;
        if (_pumpTimer >= 0.4f)
        {
          _pumpTimer = 0f;
          SkateboardControl?.SetPumpInput(desiredPump);
        }
      }

      _characterControl?.SetPushing(pumping);
    }

    private bool UpdateStuckRecovery()
    {
      bool moving = BoardVelocity.sqrMagnitude > _stuckSpeedThreshold * _stuckSpeedThreshold;

      if (moving)
      {
        _stuckTimer = 0f;
        _repathedWhileStuck = false;
        return false;
      }

      _stuckTimer += Time.deltaTime;
      if (_stuckTimer < _stuckDuration)
        return false;

      if (!_repathedWhileStuck)
      {
        _repathedWhileStuck = true;
        ReplanPath();
        return false;
      }

      var checkpoint = _routeManager != null ? _routeManager.GetCheckpoint(_tracker.NextIndex) : null;
      var fallbackDirection = checkpoint != null ? checkpoint.Forward : transform.forward;
      Vector3 warpPoint;

      if (_hasPath && _pathCorners.Count > 0)
      {
        float arc = Mathf.Min(_closestArc + _lookaheadDistance * 2f, _pathLength);
        warpPoint = GetPointAlongPath(arc);
        fallbackDirection = GetTangentAlongPath(arc, fallbackDirection);
      }
      else
      {
        warpPoint = checkpoint != null ? checkpoint.Position : transform.position;
      }

      bool warped = false;

      if (NavMesh.SamplePosition(warpPoint, out var hit, 5f, NavMesh.AllAreas))
      {
        var direction = new Vector3(fallbackDirection.x, 0f, fallbackDirection.z);
        var rotation = direction.sqrMagnitude > 0.0001f
          ? Quaternion.LookRotation(direction.normalized, Vector3.up)
          : transform.rotation;

        SkateboardControl?.WarpTo(hit.position, rotation);

        if (_agent != null && _agent.isOnNavMesh)
          _agent.Warp(hit.position);

        _tracker.Update(transform.position, hit.position);
        _previousPosition = hit.position;
        ReplanPath(hit.position);
        warped = true;
      }

      _stuckTimer = 0f;
      _repathedWhileStuck = false;
      return warped;
    }
  }
}
