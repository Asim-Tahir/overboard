using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Overboard.Audio
{
  /// <summary>
  /// Plays short sound effects for shared UI interactions, such as closing a panel.
  /// Survives scene changes so any UI can play a sound.
  /// </summary>
  [NoAutoStaticsCleanup, RequireComponent(typeof(AudioSource))]
  public class SoundEffectManager : MonoBehaviour
  {
    public static SoundEffectManager Instance { get; private set; }

    [Header("UI Sound Effects")]
    [SerializeField] private AudioClip _uiCloseClip;
    [SerializeField] private AudioClip _uiPopClip;
    [SerializeField] private AudioClip _uiErrorClip;
    [SerializeField] private AudioClip _uiHoverClip;
    [SerializeField] private AudioClip _uiClickClip;

    private AudioSource _audioSource;

    private void Awake()
    {
      if (Instance != null)
      {
        Destroy(gameObject);
        return;
      }

      Instance = this;
      DontDestroyOnLoad(gameObject);

      _audioSource = GetComponent<AudioSource>();
    }

    private void OnDestroy()
    {
      if (Instance == this) Instance = null;
    }

    /// <summary>Plays the sound used when a UI panel or dialog closes.</summary>
    public void PlayClose()
    {
      Play(_uiCloseClip);
    }

    /// <summary>Plays the sound used when a UI panel or dialog pops open.</summary>
    public void PlayPop()
    {
      Play(_uiPopClip);
    }

    /// <summary>Plays the sound used when a UI action fails or shows an error.</summary>
    public void PlayError()
    {
      Play(_uiErrorClip);
    }

    /// <summary>Plays the sound used when the pointer hovers over an interactive UI element.</summary>
    public void PlayHover()
    {
      Play(_uiHoverClip);
    }

    /// <summary>Plays the sound used when an interactive UI element is clicked.</summary>
    public void PlayClick()
    {
      Play(_uiClickClip);
    }

    private void Play(AudioClip clip)
    {
      if (clip == null) return;

      if (_audioSource != null)
      {
        _audioSource.PlayOneShot(clip);
      }
      else
      {
        AudioManager.Instance?.PlaySFX(clip);
      }
    }
  }
}
