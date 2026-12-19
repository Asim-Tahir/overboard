using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[NoAutoStaticsCleanup]
public class GamePrefManager
{
  public static GamePrefManager Instance { get; private set; }

  private const string SAVED_PREF_KEY = "SavedGameData";

  private const int DEFAULT_CHARACTER_INDEX = 0;
  private const int DEFAULT_SKATEBOARD_INDEX = 0;
  private const string DEFAULT_LEVEL = "GameScene";
  private const string DEFAULT_PLAYER_NAME = "";

  [Serializable]
  private class GamePrefData
  {
    public int selectedCharacterIndex = DEFAULT_CHARACTER_INDEX;
    public int selectedSkateboardIndex = DEFAULT_SKATEBOARD_INDEX;
    public string level = DEFAULT_LEVEL;
    public string playerName = DEFAULT_PLAYER_NAME;
  }

  private GamePrefData _prefData = new();

  public int DefaultCharacterIndex => DEFAULT_CHARACTER_INDEX;
  public int DefaultSkateboardIndex => DEFAULT_SKATEBOARD_INDEX;
  public string DefaultLevel => DEFAULT_LEVEL;
  public string DefaultPlayerName => DEFAULT_PLAYER_NAME;

  public int SelectedCharacterIndex => _prefData.selectedCharacterIndex;
  public int SelectedSkateboardIndex => _prefData.selectedSkateboardIndex;
  public string Level => _prefData.level;
  public string PlayerName => _prefData.playerName;

  private GamePrefManager() { }

  public static GamePrefManager GetInstance()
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
  /// Saves the current game state to <see cref="PlayerPrefs"/>.
  /// </summary>
  public void Save()
  {
    string json = JsonUtility.ToJson(_prefData);
    PlayerPrefs.SetString(SAVED_PREF_KEY, json);
    PlayerPrefs.Save();

    Debug.Log("Game state saved to PlayerPrefs.");
  }

  /// <summary>
  /// Deletes the saved game state from <see cref="PlayerPrefs"/>.
  /// </summary>
  public void ClearSaved()
  {
    _prefData = new();

    PlayerPrefs.DeleteKey(SAVED_PREF_KEY);
  }

  /// <summary>
  /// Updates and saves the selected character index.
  /// </summary>
  /// <param name="index">Index of the selected character.</param>
  public void SetSelectedCharacterIndex(int index)
  {
    _prefData.selectedCharacterIndex = index;
    Save();
  }

  /// <summary>
  /// Updates and saves the selected skateboard index.
  /// </summary>
  /// <param name="index">Index of the selected skateboard.</param>
  public void SetSelectedSkateboardIndex(int index)
  {
    _prefData.selectedSkateboardIndex = index;
    Save();
  }

  /// <summary>
  /// Updates and saves the game level.
  /// </summary>
  /// <param name="level">Scene name as level.</param>
  public void SetLevel(string level)
  {
    _prefData.level = level;
    Save();
  }

  /// <summary>
  /// Updates and saves the player name.
  /// </summary>
  /// <param name="playerName">Name shown in the race rankings.</param>
  public void SetPlayerName(string playerName)
  {
    _prefData.playerName = playerName;
    Save();
  }

  /// <summary>
  /// Loads game state from <see cref="PlayerPrefs"/> when saved data exists.
  /// If no saved data exists, the current in-memory game state are unchanged.
  /// </summary>
  public void Load()
  {
    if (!PlayerPrefs.HasKey(SAVED_PREF_KEY)) return;

    string json = PlayerPrefs.GetString(SAVED_PREF_KEY);
    _prefData = JsonUtility.FromJson<GamePrefData>(json);

    Debug.Log("Game state loaded from PlayerPrefs.");
  }
}
