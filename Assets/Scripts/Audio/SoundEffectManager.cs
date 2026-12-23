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

    private AudioSource _audioSource;

    [Header("UI Sound Effects")]
    [SerializeField] private AudioClip _uiCloseClip;
    [SerializeField] private AudioClip _uiPopClip;

    private void Awake()
    {
      if (Instance == null)
      {
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _audioSource = GetComponent<AudioSource>();
      }
      else
      {
        Destroy(gameObject);
      }
    }

    private void OnDestroy()
    {
      if (Instance == this)
      {
        Instance = null;
      }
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
