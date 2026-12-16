using System.Collections;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

using Overboard.Settings;

namespace Overboard.Audio
{
  public class AudioManager : MonoBehaviour
  {
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioMixer _mainMixer;
    [SerializeField] private AudioSource _menuMusicSource;
    [SerializeField] private AudioSource _gameMusicSource;
    [SerializeField] private AudioSource _sfxSource;
    [SerializeField] private AudioClip _menuMusic;
    [SerializeField] private AudioClip _gameMusic;
    [SerializeField] private AudioClip _raceStartBeepSFX;
    [SerializeField, Range(0f, 5f)] private float _crossfadeDuration = 1f;
    [SerializeField, Scene, Label("Game Scene")] private string _gameSceneName = "GameScene";

    private readonly SettingsPrefManager _settingsPrefManager = SettingsPrefManager.GetInstance();

    private const string MIXER_MUSIC_PARAM_KEY = "MusicVolume";
    private const string MIXER_SFX_PARAM_KEY = "SFXVolume";
    private const float MIN_VOLUME = 0.0001f;
    private const float MAX_VOLUME = 1f;

    private AudioSource _activeMusicSource;
    private Coroutine _crossfadeRoutine;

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

    private void OnEnable()
    {
      SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
      SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
      ApplyMusicVolume();
      ApplySFXVolume();

      PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Applies and saves the music volume.
    /// </summary>
    /// <param name="sliderValue">A normalized volume value from 0 to 1.</param>
    public void SetMusicVolume(float sliderValue)
    {
      _settingsPrefManager.SetMusicVolume(sliderValue);
      ApplyMusicVolume();
    }

    /// <summary>
    /// Applies and saves the sound-effects volume.
    /// </summary>
    /// <param name="sliderValue">A normalized volume value from 0 to 1.</param>
    public void SetSFXVolume(float sliderValue)
    {
      _settingsPrefManager.SetSFXVolume(sliderValue);
      ApplySFXVolume();
    }

    public void SetMusicMuted(bool muted)
    {
      _settingsPrefManager.SetMusicMuted(muted);
      ApplyMusicVolume();
    }

    public void SetSFXMuted(bool muted)
    {
      _settingsPrefManager.SetSFXMuted(muted);
      ApplySFXVolume();
    }

    public void PlayMenuMusic()
    {
      PlayMusic(_menuMusicSource, _menuMusic);
    }

    public void PlayGameMusic()
    {
      PlayMusic(_gameMusicSource, _gameMusic);
    }

    public void PlaySFX(AudioClip clip)
    {
      if (!clip || _sfxSource == null) return;

      _sfxSource.PlayOneShot(clip);
    }

    public void PlayRaceStartBeepSFX()
    {
      PlaySFX(_raceStartBeepSFX);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
      PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
      if (sceneName == _gameSceneName)
      {
        PlayGameMusic();
      }
      else
      {
        PlayMenuMusic();
      }
    }

    private void PlayMusic(AudioSource source, AudioClip clip)
    {
      if (source == null || clip == null) return;

      if (source == _activeMusicSource && source.isPlaying && source.clip == clip) return;

      AudioSource previousSource = _activeMusicSource;
      _activeMusicSource = source;

      if (_crossfadeRoutine != null)
      {
        StopCoroutine(_crossfadeRoutine);
        _crossfadeRoutine = null;
      }

      source.clip = clip;
      source.loop = true;
      source.volume = 0f;
      source.Play();

      if (previousSource == null || _crossfadeDuration <= 0f)
      {
        source.volume = MAX_VOLUME;

        if (previousSource != null)
        {
          previousSource.Stop();
        }

        return;
      }

      _crossfadeRoutine = StartCoroutine(Crossfade(previousSource, source));
    }

    private IEnumerator Crossfade(AudioSource from, AudioSource to)
    {
      float fromVolume = from.volume;
      float elapsed = 0f;

      while (elapsed < _crossfadeDuration)
      {
        elapsed += Time.unscaledDeltaTime;

        float t = Mathf.Clamp01(elapsed / _crossfadeDuration);

        to.volume = t;
        from.volume = fromVolume * (1f - t);

        yield return null;
      }

      to.volume = MAX_VOLUME;
      from.Stop();

      _crossfadeRoutine = null;
    }

    private void SetMixerVolume(string parameterName, float sliderValue)
    {
      if (_mainMixer == null) return;

      _mainMixer.SetFloat(parameterName, ToDecibels(sliderValue));
    }

    private void ApplyMusicVolume()
    {
      float volume = _settingsPrefManager.MusicMuted ? 0f : _settingsPrefManager.MusicVolume;
      SetMixerVolume(MIXER_MUSIC_PARAM_KEY, volume);
    }

    private void ApplySFXVolume()
    {
      float volume = _settingsPrefManager.SFXMuted ? 0f : _settingsPrefManager.SFXVolume;
      SetMixerVolume(MIXER_SFX_PARAM_KEY, volume);
    }

    private static float ToDecibels(float sliderValue)
    {
      return Mathf.Log10(Mathf.Clamp(sliderValue, MIN_VOLUME, 1f)) * 20f;
    }
  }
}
