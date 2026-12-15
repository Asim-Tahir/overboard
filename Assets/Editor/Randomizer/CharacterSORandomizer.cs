using UnityEditor;
using UnityEngine;

public class CharacterSORandomizer
{
    [MenuItem("Tools/Character/Randomize All Character Stats")]
    private static void RandomizeAll()
    {
        var guids = AssetDatabase.FindAssets("t:CharacterSO");
        int randomized = 0;

        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var character = AssetDatabase.LoadAssetAtPath<CharacterSO>(path);
            if (character == null) continue;

            character.Speed = Mathf.Round(Random.Range(12f, 18f) * 10f) / 10f;
            character.Handling = Mathf.Round(Random.Range(16f, 24f) * 10f) / 10f;

            EditorUtility.SetDirty(character);
            randomized++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Randomized stats for {randomized} CharacterSO assets.");
    }

    [MenuItem("Tools/Character/Randomize All Character Stats", validate = true)]
    private static bool ValidateRandomizeAll()
    {
        return AssetDatabase.FindAssets("t:CharacterSO").Length > 0;
    }
}
