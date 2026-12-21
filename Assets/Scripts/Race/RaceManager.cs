using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

using Overboard.Rival;
using Overboard.Startlight;
using Overboard.Audio;

namespace Overboard.Race
{
  [RequireComponent(typeof(RaceCountdownManager))]
  [RequireComponent(typeof(RaceRouteManager))]
  [NoAutoStaticsCleanup]
  public class RaceManager : MonoBehaviour
  {
    public static RaceManager Instance { get; private set; }

    #region State
    private RaceState _state = RaceState.Waiting;
    public RaceState State
    {
      get => _state;
      private set
      {
        if (_state == value)
          return;

        _state = value;

        OnRaceStateChanged?.Invoke(_state);
      }
    }
    #endregion

    [Header("Start Lights")]
    [SerializeField, Required] private StartlightManager _startlightManager;

    [
      SerializeField,
      Tooltip("Sequence item index that shows the green light.")
    ]
    private int _greenLightIndex = 3;
    private int _currentLightIndex = 0;

    [Header("Route")]
    private RaceRouteManager _raceRouteManager;
    [SerializeField, Min(1)] private int _lapsToFinish = 3;
    public int LapsToFinish => _lapsToFinish;

    [Header("Pace")]
    [SerializeField, Range(0f, 0.9f)] private float _cornerSlowdown = 0.3f;

    [Header("Rubber Band")]
    [SerializeField] private float _rubberBandPerLap = 4f;
    [SerializeField, Tooltip("Most the rival may be slowed when ahead of the player (m/s).")]
    private float _rubberBandMaxSlowdown = 4f;
    [SerializeField, Tooltip("Most the rival may be sped up when behind the player (m/s). Kept small so a trailing rival never outruns a leading player.")]
    private float _rubberBandMaxSpeedup = 1.5f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip _raceStartBeepSFX;
    [SerializeField] private AudioClip _race321GoSFX;

    #region Rival
    private readonly List<RivalBrain> _rivals = new();
    public IReadOnlyList<RivalBrain> Rivals => _rivals;
    private readonly Dictionary<RivalBrain, int> _rivalsLaps = new();
    #endregion

    #region Player
    private Transform _playerTransform;
    private int _playerGridIndex = -1;
    private float _playerProgress;
    public float PlayerProgress => _playerProgress;
    private int _playerLaps;
    public int PlayerLaps => _playerLaps;
    private readonly RaceCheckpointProgressTracker _playerTracker = new();
    private Vector3 _playerPreviousPosition;
    private bool _playerTrackerReady;
    #endregion

    #region Rankings
    private string _playerDisplayName = "YOU";
    private readonly List<RaceRanking> _rankings = new();
    private static readonly Comparison<RaceRanking> RankingsComparison = CompareRankings;
    private static readonly Comparison<RaceRanking> GridComparison = CompareGrid;

    /// <summary>Live race order, best first (index 0 is P1). Rebuilt every frame.</summary>
    public IReadOnlyList<RaceRanking> Rankings => _rankings;
    #endregion

    private RaceCountdownManager _raceCountdownManager;

    #region Events
    public event Action OnRaceStarted;
    public event Action<RaceState> OnRaceStateChanged;
    public event Action OnRaceCountdownStart;
    public event Action OnRaceCountdownEnd;
    public event Action OnRaceFinished;
    public event Action<RivalBrain, int> OnRivalLapCompleted;
    public event Action<int> OnPlayerLapCompleted;
    #endregion

    private void Awake()
    {
      if (Instance != null && Instance != this)
      {
        Destroy(gameObject);
        return;
      }

      Instance = this;

      _raceRouteManager = GetComponent<RaceRouteManager>();
      _raceCountdownManager = GetComponent<RaceCountdownManager>();

      var gamePrefManager = GamePrefManager.GetInstance();
      gamePrefManager.Load();

      if (!string.IsNullOrEmpty(gamePrefManager.PlayerName))
        _playerDisplayName = gamePrefManager.PlayerName;
    }

    private void OnEnable()
    {
      _raceCountdownManager.OnRaceCountdownStart += HandleRaceCountdownStart;
      _raceCountdownManager.OnRaceCountdownEnd += HandleRaceCountdownEnd;

      if (_startlightManager != null)
      {
        _startlightManager.OnSequenceStarted += HandleStartlightSequenceStarted;
        _startlightManager.OnSequenceItemChanged += HandleStartlightSequenceItemChanged;
      }
    }

    private void OnDisable()
    {
      _raceCountdownManager.OnRaceCountdownStart -= HandleRaceCountdownStart;
      _raceCountdownManager.OnRaceCountdownEnd -= HandleRaceCountdownEnd;

      if (_startlightManager != null)
      {
        _startlightManager.OnSequenceStarted -= HandleStartlightSequenceStarted;
        _startlightManager.OnSequenceItemChanged -= HandleStartlightSequenceItemChanged;
      }
    }

    private void Start()
    {
      foreach (var rival in FindObjectsByType<RivalBrain>())
        RegisterRival(rival);

      _raceCountdownManager.StartCountdown();
    }

    private void OnDestroy()
    {
      if (Instance == this)
        Instance = null;
    }

    private void Update()
    {
      if (_state == RaceState.Racing && _raceRouteManager != null)
      {
        UpdatePlayerProgress();
        UpdateRivalsProgress();
      }

      RefreshRankings();
    }

    private void UpdateRivalsProgress()
    {
      foreach (var rival in _rivals)
      {
        if (rival == null)
          continue;

        int laps = rival.CompletedLaps;
        int notified = _rivalsLaps.TryGetValue(rival, out int seen) ? seen : 0;

        if (laps > notified)
        {
          _rivalsLaps[rival] = laps;
          OnRivalLapCompleted?.Invoke(rival, laps);

          if (_lapsToFinish > 0 && laps >= _lapsToFinish)
          {
            FinishRace();
            return;
          }
        }
      }
    }

    /// <summary>Rebuilds <see cref="Rankings"/> from the player and every registered rival.</summary>
    private void RefreshRankings()
    {
      _rankings.Clear();

      if (_playerTransform != null)
        _rankings.Add(new RaceRanking(
          _playerDisplayName,
          true,
          _playerLaps, _playerProgress,
          IsRacerFinished(_playerLaps),
          _playerGridIndex
        ));

      foreach (var rival in _rivals)
      {
        if (rival == null)
          continue;

        _rankings.Add(new RaceRanking(
          rival.DisplayName,
          false,
          rival.CompletedLaps,
          rival.Progress,
          IsRacerFinished(rival.CompletedLaps),
          rival.GridIndex
        ));
      }

      bool racing = _state == RaceState.Racing || _state == RaceState.Finished;
      _rankings.Sort(racing ? RankingsComparison : GridComparison);
    }

    /// <summary>Before the race starts the ranking is the starting grid: A is P1, B is P2, ...</summary>
    private static int CompareGrid(RaceRanking a, RaceRanking b)
    {
      bool aHasGrid = a.GridIndex >= 0;
      bool bHasGrid = b.GridIndex >= 0;

      if (aHasGrid && bHasGrid && a.GridIndex != b.GridIndex)
        return a.GridIndex.CompareTo(b.GridIndex);

      if (aHasGrid != bHasGrid)
        return aHasGrid ? -1 : 1;

      if (a.IsPlayer != b.IsPlayer)
        return a.IsPlayer ? -1 : 1;

      return string.CompareOrdinal(a.Name, b.Name);
    }

    private bool IsRacerFinished(int laps)
    {
      return _lapsToFinish > 0 && laps >= _lapsToFinish;
    }

    private static int CompareRankings(RaceRanking a, RaceRanking b)
    {
      int byProgress = b.TotalProgress.CompareTo(a.TotalProgress);

      if (byProgress != 0)
        return byProgress;

      // Level racers keep their starting grid order: gridline A is P1, B is P2, ...
      if (a.GridIndex >= 0 && b.GridIndex >= 0 && a.GridIndex != b.GridIndex)
        return a.GridIndex.CompareTo(b.GridIndex);

      // Otherwise the player wins ties.
      if (a.IsPlayer != b.IsPlayer)
        return a.IsPlayer ? -1 : 1;

      return string.CompareOrdinal(a.Name, b.Name);
    }

    private void OnValidate()
    {
      if (_startlightManager == null)
        Debug.LogWarning($"[{nameof(RaceManager)}] {nameof(StartlightManager)} reference is empty on {gameObject.name}.", this);
    }

    public void RegisterPlayer(Transform playerTransform, int gridIndex = -1)
    {
      if (playerTransform == null || _playerTransform == playerTransform)
        return;

      _playerTransform = playerTransform;
      _playerGridIndex = gridIndex;

      if (_state == RaceState.Racing)
        ResetPlayerTracker();
    }

    public void RegisterRival(RivalBrain rival)
    {
      if (rival == null || _rivals.Contains(rival))
        return;

      _rivals.Add(rival);
      _rivalsLaps[rival] = rival.CompletedLaps;

      if (_state == RaceState.Racing)
        rival.StartRacing();
    }

    public void UnregisterRival(RivalBrain rival)
    {
      if (rival == null)
        return;

      _rivals.Remove(rival);
      _rivalsLaps.Remove(rival);
    }

    public int GetLap(RivalBrain rival)
    {
      return rival != null ? rival.CompletedLaps : 0;
    }

    /// <summary>Base pace with corner slowdown and a mild rubber band vs. the player.</summary>
    public float GetTargetSpeed(RivalBrain rival)
    {
      if (rival == null)
        return 0f;

      float speed = rival.BasePace;

      float steer = Mathf.Abs(rival.LastSteerAngle);
      speed *= 1f - _cornerSlowdown * Mathf.Clamp01(steer / 90f);

      float rivalTotal = GetLap(rival) + rival.Progress;
      float playerTotal = _playerLaps + _playerProgress;
      float rubberBand = Mathf.Clamp((playerTotal - rivalTotal) * _rubberBandPerLap, -_rubberBandMaxSlowdown, _rubberBandMaxSpeedup);

      return Mathf.Max(0f, speed + rubberBand);
    }

    public void StartRace()
    {
      if (_state == RaceState.Racing)
        return;

      State = RaceState.Racing;

      ResetPlayerTracker();

      foreach (var rival in _rivals)
      {
        _rivalsLaps[rival] = rival.CompletedLaps;
        rival.StartRacing();
      }

      OnRaceStarted?.Invoke();
    }

    public void FinishRace()
    {
      if (_state == RaceState.Finished)
        return;

      State = RaceState.Finished;

      foreach (var rival in _rivals)
        rival?.StopRacing();

      OnRaceFinished?.Invoke();
    }

    public void ResetRace()
    {
      State = RaceState.Waiting;
      _playerLaps = 0;
      _playerProgress = 0f;
      _playerTrackerReady = false;
      _rivalsLaps.Clear();

      foreach (var rival in _rivals)
      {
        rival?.ResetToRouteStart();
        if (rival != null)
          _rivalsLaps[rival] = rival.CompletedLaps;
      }
    }

    private void ResetPlayerTracker()
    {
      if (_raceRouteManager == null || _playerTransform == null)
      {
        _playerTrackerReady = false;
        return;
      }

      _playerTracker.Reset(_raceRouteManager, _playerTransform.position);
      _playerPreviousPosition = _playerTransform.position;
      _playerLaps = 0;
      _playerProgress = _playerTracker.GetProgress(GetPlayerLegFraction());
      _playerTrackerReady = true;
    }

    private float GetPlayerLegFraction()
    {
      if (_raceRouteManager == null || _playerTransform == null || _raceRouteManager.CheckpointCount == 0)
        return 0f;

      var checkpoint = _raceRouteManager.GetCheckpoint(_playerTracker.NextIndex);
      float legLength = _raceRouteManager.GetLegLength(_playerTracker.NextIndex);

      if (checkpoint == null || legLength < 0.0001f)
        return 0f;

      return Mathf.Clamp01(1f - Vector3.Distance(_playerTransform.position, checkpoint.Position) / legLength);
    }

    private void UpdatePlayerProgress()
    {
      if (_playerTransform == null)
        return;

      if (!_playerTrackerReady)
        ResetPlayerTracker();

      if (!_playerTrackerReady)
        return;

      int lapsBefore = _playerTracker.Laps;
      _playerTracker.Update(_playerPreviousPosition, _playerTransform.position);
      _playerProgress = _playerTracker.GetProgress(GetPlayerLegFraction());
      _playerLaps = _playerTracker.Laps;
      _playerPreviousPosition = _playerTransform.position;

      if (_playerTracker.Laps > lapsBefore)
      {
        OnPlayerLapCompleted?.Invoke(_playerTracker.Laps);

        if (_lapsToFinish > 0 && _playerTracker.Laps >= _lapsToFinish)
          FinishRace();
      }
    }

    private void PlayRaceStartBeepSFX()
    {
      if (AudioManager.Instance == null) return;

      AudioManager.Instance.PlaySFX(_raceStartBeepSFX);
    }

    private void PlayRace321GoSFX()
    {
      if (AudioManager.Instance == null) return;

      AudioManager.Instance.PlaySFX(_race321GoSFX);
    }

    #region Race Countdown Event Handlers
    private void HandleRaceCountdownStart()
    {
      PlayRace321GoSFX();

      State = RaceState.Countdown;
      OnRaceCountdownStart?.Invoke();
    }

    private void HandleRaceCountdownEnd()
    {
      OnRaceCountdownEnd?.Invoke();

      if (_startlightManager != null)
      {
        PlayRaceStartBeepSFX();

        _startlightManager.StartSequence();
      }
    }
    #endregion

    #region Start Light Event Handlers
    private void HandleStartlightSequenceStarted()
    {
      _currentLightIndex = 1;
    }

    private void HandleStartlightSequenceItemChanged(StartlightSequenceItem item)
    {
      if (_currentLightIndex == _greenLightIndex && _state == RaceState.Countdown)
        StartRace();

      _currentLightIndex++;
    }
    #endregion
  }
}
