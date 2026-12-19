using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Overboard.Localization
{
  [AutoStaticsCleanup]
  public partial class L10nPrefManager
  {
    public static L10nPrefManager Instance { get; private set; }

    private const string SAVED_PREF_KEY = "SavedLocalizationData";

    private const string DEFAULT_LOCALE_CODE = "en-US";

    [Serializable]
    private class LocalizationPrefData
    {
      public string localeCode = DEFAULT_LOCALE_CODE;
    }

    private LocalizationPrefData _prefData = new();

    public string DefaultLocaleCode => DEFAULT_LOCALE_CODE;

    public string LocaleCode => _prefData.localeCode;

    private L10nPrefManager() { }

    public static L10nPrefManager GetInstance()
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
    /// Saves the current localization preferences to <see cref="PlayerPrefs"/>.
    /// </summary>
    public void Save()
    {
      string json = JsonUtility.ToJson(_prefData);
      PlayerPrefs.SetString(SAVED_PREF_KEY, json);
      PlayerPrefs.Save();

      Debug.Log("Localization preferences saved to PlayerPrefs.");
    }

    /// <summary>
    /// Deletes the saved localization preferences from <see cref="PlayerPrefs"/>.
    /// </summary>
    public void ClearSaved()
    {
      _prefData = new();

      PlayerPrefs.DeleteKey(SAVED_PREF_KEY);
    }

    /// <summary>
    /// Updates and saves the selected locale code.
    /// </summary>
    /// <param name="localeCode">Locale code such as "tr-TR", or empty to clear the choice.</param>
    public void SetLocaleCode(string localeCode)
    {
      if (localeCode == _prefData.localeCode) return;

      _prefData.localeCode = localeCode;
      Save();
    }

    /// <summary>
    /// Loads localization preferences from <see cref="PlayerPrefs"/> when saved data exists.
    /// If no saved data exists, the current in-memory preferences are unchanged.
    /// </summary>
    public void Load()
    {
      if (!PlayerPrefs.HasKey(SAVED_PREF_KEY)) return;

      string json = PlayerPrefs.GetString(SAVED_PREF_KEY);

      try
      {
        _prefData = JsonUtility.FromJson<LocalizationPrefData>(json) ?? new();
      }
      catch (Exception)
      {
        _prefData = new();
      }

      Debug.Log("Localization preferences loaded from PlayerPrefs.");
    }
  }
}
