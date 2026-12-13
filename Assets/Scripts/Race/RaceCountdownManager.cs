using System;
using System.Collections;
using NaughtyAttributes;
using TMPro;
using UnityEngine;

namespace Overboard.Race
{
  public class RaceCountdownManager : MonoBehaviour
  {
    public int CountdownCount = 3;

    [SerializeField, Required] private TextMeshProUGUI _countdownText;
    [SerializeField, Required] private GameObject _countdownPanel;
    [SerializeField] private float _secondsPerCount = 1f;

    private bool _countdownStarted = false;
    private Coroutine _countdownCoroutine;

    public event Action OnRaceCountdownStart;
    public event Action OnRaceCountdownEnd;

    private void Awake()
    {
      SetPanelVisible(false);
    }

    private void OnValidate()
    {
      if (_countdownText == null)
      {
        Debug.LogWarning($"[{nameof(RaceCountdownManager)}] countdown text is missing on {gameObject.name}.", this);
      }

      if (_countdownPanel == null)
      {
        Debug.LogWarning($"[{nameof(RaceCountdownManager)}] countdown panel is missing on {gameObject.name}.", this);
      }
    }

    private void OnDisable()
    {
      if (_countdownCoroutine != null)
      {
        StopCoroutine(_countdownCoroutine);
        _countdownCoroutine = null;
      }

      _countdownStarted = false;

      if (_countdownText != null)
      {
        _countdownText.enabled = false;
      }

      SetPanelVisible(false);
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

    private void SetPanelVisible(bool visible)
    {
      if (_countdownPanel != null && _countdownPanel.activeSelf != visible)
      {
        _countdownPanel.SetActive(visible);
      }
    }

    private IEnumerator CountdownRoutine()
    {
      _countdownStarted = true;

      OnRaceCountdownStart?.Invoke();

      SetPanelVisible(true);
      _countdownText.enabled = true;

      for (int i = CountdownCount; i > 0; i--)
      {
        _countdownText.SetText("{0}", i);
        _countdownText.rectTransform.localScale = Vector3.one * 1.5f;

        float elapsed = 0f;
        while (elapsed < _secondsPerCount)
        {
          elapsed += Time.unscaledDeltaTime;
          float t = Mathf.Clamp01(elapsed / _secondsPerCount);
          _countdownText.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, t);
          yield return null;
        }
      }

      _countdownText.text = string.Empty;
      _countdownText.enabled = false;
      SetPanelVisible(false);

      _countdownStarted = false;
      _countdownCoroutine = null;

      OnRaceCountdownEnd?.Invoke();
    }
  }
}
