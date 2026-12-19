using System;
using System.Collections;
using UnityEngine;
using Overboard.UI.Countdown;

namespace Overboard.Race
{
  [RequireComponent(typeof(CountdownUIController))]
  public class RaceCountdownManager : MonoBehaviour
  {
    public int CountdownCount = 3;

    [SerializeField, Tooltip("Seconds to wait before the countdown appears.")]
    private float _startDelay = 1f;

    [SerializeField] private float _secondsPerCount = 1f;

    [SerializeField, Tooltip("How long the GO text stays up after the last count.")]
    private float _goDuration = 1f;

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
      _goDuration = Mathf.Max(0f, _goDuration);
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

      float delayElapsed = 0f;
      while (delayElapsed < _startDelay)
      {
        if (Time.timeScale > 0f)
        {
          delayElapsed += Time.unscaledDeltaTime;
        }

        yield return null;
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
          if (Time.timeScale > 0f)
          {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / _secondsPerCount);

            if (_controller != null)
            {
              _controller.SetCountdownProgress(t);
            }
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
        _controller.SetCountdownText("GO");

        float goElapsed = 0f;
        while (goElapsed < _goDuration)
        {
          if (Time.timeScale > 0f)
          {
            goElapsed += Time.unscaledDeltaTime;
            _controller.SetCountdownProgress(Mathf.Clamp01(goElapsed / Mathf.Max(0.01f, _goDuration)));
          }

          yield return null;
        }

        _controller.ClearCountdown();
      }

      _countdownStarted = false;
      _countdownCoroutine = null;

      OnRaceCountdownEnd?.Invoke();
    }
  }
}
