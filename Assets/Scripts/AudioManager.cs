using UnityEngine;
using UnityEngine.Audio;

using Overboard.Settings;

namespace Overboard.Audio
{
  public class AudioManager : MonoBehaviour
  {
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioMixer _mainMixer;
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _sfxSource;

    private readonly SettingsPrefManager _settingsPrefManager = SettingsPrefManager.GetInstance();

    private const string MIXER_MUSIC_PARAM_KEY = "MusicVolume";
    private const string MIXER_SFX_PARAM_KEY = "SFXVolume";
    private const float MIN_VOLUME = 0.0001f;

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

      _settingsPrefManager.Load();
    }

    private void Start()
    {
      SetMixerVolume(MIXER_MUSIC_PARAM_KEY, _settingsPrefManager.MusicVolume);
      SetMixerVolume(MIXER_SFX_PARAM_KEY, _settingsPrefManager.SFXVolume);
    }

    /// <summary>
    /// Applies and saves the music volume.
    /// </summary>
    /// <param name="sliderValue">A normalized volume value from 0 to 1.</param>
    public void SetMusicVolume(float sliderValue)
    {
      SetMixerVolume(MIXER_MUSIC_PARAM_KEY, sliderValue);
      _settingsPrefManager.SetMusicVolume(sliderValue);
    }

    /// <summary>
    /// Applies and saves the sound-effects volume.
    /// </summary>
    /// <param name="sliderValue">A normalized volume value from 0 to 1.</param>
    public void SetSFXVolume(float sliderValue)
    {
      SetMixerVolume(MIXER_SFX_PARAM_KEY, sliderValue);
      _settingsPrefManager.SetSFXVolume(sliderValue);
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
      if (!clip || _musicSource == null) return;

      _musicSource.clip = clip;
      _musicSource.loop = loop;
      _musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
      if (!clip || _sfxSource == null) return;

      _sfxSource.PlayOneShot(clip);
    }

    private void SetMixerVolume(string parameterName, float sliderValue)
    {
      if (_mainMixer == null) return;

      _mainMixer.SetFloat(parameterName, ToDecibels(sliderValue));
    }

    private static float ToDecibels(float sliderValue)
    {
      return Mathf.Log10(Mathf.Clamp(sliderValue, MIN_VOLUME, 1f)) * 20f;
    }
  }
}
