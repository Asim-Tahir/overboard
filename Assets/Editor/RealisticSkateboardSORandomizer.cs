using UnityEditor;
using UnityEngine;

public class RealisticSkateboardSORandomizer
{
    [MenuItem("Tools/Realistic Skateboard/Randomize All Skateboard Stats")]
    private static void RandomizeAll()
    {
        var guids = AssetDatabase.FindAssets("t:RealisticSkateboardSO");
        int randomized = 0;

        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var character = AssetDatabase.LoadAssetAtPath<RealisticSkateboardSO>(path);
            if (character == null) continue;

            character.Speed = Random.Range(1f, 100f);
            character.Handling = Random.Range(1f, 100f);

            EditorUtility.SetDirty(character);
            randomized++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Randomized stats for {randomized} RealisticSkateboardSO assets.");
    }

    [MenuItem("Tools/Realistic Skateboard/Randomize All Skateboard Stats", validate = true)]
    private static bool ValidateRandomizeAll()
    {
        return AssetDatabase.FindAssets("t:RealisticSkateboardSO").Length > 0;
    }
}
