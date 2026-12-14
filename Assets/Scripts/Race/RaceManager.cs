using System;
using NaughtyAttributes;
using UnityEngine;

using Overboard.Rival;
using Overboard.Startlight;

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
    [SerializeField, Required] private StartlightManager _startlightManager;

    #region Events
    public event Action OnRaceStarted;
    public event Action<RaceState> OnRaceStateChanged;
    public event Action OnRaceCountdownStart;
    public event Action OnRaceCountdownEnd;
    public event Action OnRaceFinished;
    #endregion

    private void OnValidate()
    {
      if (_startlightManager == null)
        Debug.LogWarning($"[{nameof(RaceManager)}] {nameof(StartlightManager)} reference is empty on {gameObject.name}.", this);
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

      if (_startlightManager != null)
      {
        _startlightManager.OnSequenceEnded += HandleStartlightSequenceEnded;
      }
    }

    private void OnDisable()
    {
      _countdownManager.OnRaceCountdownStart -= HandleRaceCountdownStart;
      _countdownManager.OnRaceCountdownEnd -= HandleRaceCountdownEnd;

      if (_startlightManager != null)
      {
        _startlightManager.OnSequenceEnded -= HandleStartlightSequenceEnded;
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
