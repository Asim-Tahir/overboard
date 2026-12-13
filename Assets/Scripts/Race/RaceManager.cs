using System;
using NaughtyAttributes;
using UnityEngine;

using Overboard.Rival;

namespace Overboard.Race
{

  [RequireComponent(typeof(RaceCountdownManager))]
  public class RaceManager : MonoBehaviour
  {
    public static RaceManager Instance { get; private set; }
    public RaceState State
    {
      get
      {
        return _state;
      }
      private set
      {
        _state = value;

        OnRaceStateChanged?.Invoke(_state);
      }
    }

    private RaceState _state = RaceState.Waiting;
    private RaceCountdownManager _countdownManager;

    [Header("Start Lights")]
    [SerializeField, Required] private StartLightManager _startLightManager;

    [Header("Checkpoints")]
    [SerializeField, Required] private Transform[] _checkpoints = new Transform[2];
    private int _checkpointIndex = 0;
    private Transform _currentCheckpoint => _checkpoints[_checkpointIndex];

    [Header("Rivals")]
    [SerializeField, Required] private RivalBrain[] _rivals;

    #region Events
    public event Action OnRaceStarted;
    public event Action<RaceState> OnRaceStateChanged;
    public event Action OnRaceCountdownStart;
    public event Action OnRaceCountdownEnd;
    public event Action OnRaceFinished;
    #endregion

    private void OnValidate()
    {
      if (_startLightManager == null)
      {
        Debug.LogWarning($"[{nameof(RaceManager)}] start light manager references is empty on {gameObject.name}.", this);
      }
    }

    private void Awake()
    {
      if (Instance == null)
      {
        Instance = this;
        DontDestroyOnLoad(gameObject);
      }
      else
      {
        Destroy(gameObject);
        return;
      }

      _countdownManager = GetComponent<RaceCountdownManager>();
      _rivals = FindObjectsByType<RivalBrain>();
    }

    private void OnEnable()
    {
      _countdownManager.OnRaceCountdownStart += HandleRaceCountdownStart;
      _countdownManager.OnRaceCountdownEnd += HandleRaceCountdownEnd;

      if (_startLightManager != null)
      {
        _startLightManager.OnSequenceEnded += HandleStartLightSequenceEnded;
      }
    }

    private void OnDisable()
    {
      _countdownManager.OnRaceCountdownStart -= HandleRaceCountdownStart;
      _countdownManager.OnRaceCountdownEnd -= HandleRaceCountdownEnd;

      if (_startLightManager != null)
      {
        _startLightManager.OnSequenceEnded -= HandleStartLightSequenceEnded;
      }
    }

    private void Start()
    {
      _countdownManager.StartCountdown();
    }

    private void HandleRaceCountdownStart()
    {
      State = RaceState.Countdown;

      OnRaceCountdownStart?.Invoke();
    }

    private void HandleRaceCountdownEnd()
    {
      OnRaceCountdownEnd?.Invoke();

      if (_startLightManager != null)
      {
        _startLightManager.StartSequence();
      }
    }

    private void HandleStartLightSequenceEnded()
    {
      StartRace();
    }

    public void StartRace()
    {
      State = RaceState.Racing;

      OnRaceStarted?.Invoke();
    }

    public void FinishRace()
    {
      State = RaceState.Finished;

      OnRaceFinished?.Invoke();
    }

    public Transform GetNextCheckpoint()
    {
      _checkpointIndex = (_checkpointIndex + 1) % _checkpoints.Length;
      return _checkpoints[_checkpointIndex];
    }
  }
}
