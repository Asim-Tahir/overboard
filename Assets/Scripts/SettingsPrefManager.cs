using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Overboard.Settings
{
  [NoAutoStaticsCleanup]
  public class SettingsPrefManager
  {
    public static SettingsPrefManager Instance { get; private set; }

    private const string SAVED_PREF_KEY = "SavedSettingsData";

    private const float DEFAULT_MUSIC_VOLUME = 0.75f;
    private const float DEFAULT_SFX_VOLUME = 0.75f;
    private const bool DEFAULT_MUSIC_MUTED = false;
    private const bool DEFAULT_SFX_MUTED = false;

    [Serializable]
    private class SettingsPrefData
    {
      public float musicVolume = DEFAULT_MUSIC_VOLUME;
      public float sfxVolume = DEFAULT_SFX_VOLUME;
      public bool musicMuted = DEFAULT_MUSIC_MUTED;
      public bool sfxMuted = DEFAULT_SFX_MUTED;
    }

    private SettingsPrefData _prefData = new();

    public float DefaultMusicVolume => DEFAULT_MUSIC_VOLUME;
    public float DefaultSFXVolume => DEFAULT_SFX_VOLUME;
    public bool DefaultMusicMuted => DEFAULT_MUSIC_MUTED;
    public bool DefaultSFXMuted => DEFAULT_SFX_MUTED;

    public float MusicVolume => _prefData.musicVolume;
    public float SFXVolume => _prefData.sfxVolume;
    public bool MusicMuted => _prefData.musicMuted;
    public bool SFXMuted => _prefData.sfxMuted;

    private SettingsPrefManager() { }

    public static SettingsPrefManager GetInstance()
    {
      if (Instance == null)
      {
        Instance = new();
        return Instance;
      }
      else
      {
        return Instance;
      }
    }

    /// <summary>
    /// Saves the current settings to <see cref="PlayerPrefs"/>.
    /// </summary>
    public void Save()
    {
      string json = JsonUtility.ToJson(_prefData);
      PlayerPrefs.SetString(SAVED_PREF_KEY, json);
      PlayerPrefs.Save();

      Debug.Log("Settings saved to PlayerPrefs.");
    }

    /// <summary>
    /// Deletes the saved settings from <see cref="PlayerPrefs"/>.
    /// </summary>
    public void ClearSaved()
    {
      _prefData = new();

      PlayerPrefs.DeleteKey(SAVED_PREF_KEY);
    }

    /// <summary>
    /// Updates and saves the music volume.
    /// </summary>
    /// <param name="volume">A normalized volume value from 0 to 1.</param>
    public void SetMusicVolume(float volume)
    {
      if (volume == _prefData.musicVolume) return;

      _prefData.musicVolume = Mathf.Clamp01(volume);
      Save();
    }

    /// <summary>
    /// Updates and saves the sound-effects volume.
    /// </summary>
    /// <param name="volume">A normalized volume value from 0 to 1.</param>
    public void SetSFXVolume(float volume)
    {
      if (volume == _prefData.sfxVolume) return;

      _prefData.sfxVolume = Mathf.Clamp01(volume);
      Save();
    }

    /// <summary>
    /// Updates and saves the music mute state.
    /// </summary>
    /// <param name="muted">Whether music playback is muted.</param>
    public void SetMusicMuted(bool muted)
    {
      if (muted == _prefData.musicMuted) return;

      _prefData.musicMuted = muted;
      Save();
    }

    /// <summary>
    /// Updates and saves the sound-effects mute state.
    /// </summary>
    /// <param name="muted">Whether sound effects are muted.</param>
    public void SetSFXMuted(bool muted)
    {
      if (muted == _prefData.sfxMuted) return;

      _prefData.sfxMuted = muted;
      Save();
    }

    /// <summary>
    /// Loads settings from <see cref="PlayerPrefs"/> when saved data exists.
    /// If no saved data exists, the current in-memory settings are unchanged.
    /// </summary>
    public void Load()
    {
      if (!PlayerPrefs.HasKey(SAVED_PREF_KEY)) return;

      string json = PlayerPrefs.GetString(SAVED_PREF_KEY);
      _prefData = JsonUtility.FromJson<SettingsPrefData>(json);

      Debug.Log("Settings loaded from PlayerPrefs.");
    }
  }
}
