using System;
using System.Collections;
using UnityEngine;
using Overboard.UI.Countdown;

namespace Overboard.Race
{
  [RequireComponent(typeof(CountdownUIController))]
  public class RaceCountdownManager : MonoBehaviour
  {
    public int CountdownCount = 4;

    [SerializeField, Tooltip("Seconds to wait before the countdown appears.")]
    private float _startDelay = 1f;

    [SerializeField] private float _secondsPerCount = 1f;

    private bool _countdownStarted = false;
    private Coroutine _countdownCoroutine;
    private CountdownUIController _controller;

    public event Action OnRaceCountdownStart;
    public event Action OnRaceCountdownEnd;

    private void Awake()
    {
      _controller = GetComponent<CountdownUIController>();
    }

    private void OnValidate()
    {
      _startDelay = Mathf.Max(0f, _startDelay);
      _secondsPerCount = Mathf.Max(0.01f, _secondsPerCount);
    }

    private void OnDisable()
    {
      if (_countdownCoroutine != null)
      {
        StopCoroutine(_countdownCoroutine);
        _countdownCoroutine = null;
      }

      _countdownStarted = false;

      if (_controller != null)
      {
        _controller.ClearCountdown();
      }
    }

    public void StartCountdown()
    {
      if (_countdownStarted)
      {
        return;
      }

      if (_countdownCoroutine != null)
      {
        StopCoroutine(_countdownCoroutine);
      }

      _countdownCoroutine = StartCoroutine(CountdownRoutine());
    }

    private IEnumerator CountdownRoutine()
    {
      _countdownStarted = true;

      if (_startDelay > 0f)
      {
        yield return new WaitForSecondsRealtime(_startDelay);
      }

      OnRaceCountdownStart?.Invoke();

      if (_controller != null)
      {
        _controller.SetPanelVisible(true);
      }

      for (int i = CountdownCount; i > 0; i--)
      {
        if (_controller != null)
        {
          _controller.SetCountdownValue(i);
        }

        float elapsed = 0f;
        while (elapsed < _secondsPerCount)
        {
          elapsed += Time.unscaledDeltaTime;
          float t = Mathf.Clamp01(elapsed / _secondsPerCount);

          if (_controller != null)
          {
            _controller.SetCountdownProgress(t);
          }

          yield return null;
        }

        if (_controller != null)
        {
          _controller.SetCountdownProgress(1f);
        }
      }

      if (_controller != null)
      {
        _controller.ClearCountdown();
      }

      _countdownStarted = false;
      _countdownCoroutine = null;

      OnRaceCountdownEnd?.Invoke();
    }
  }
}
