using UnityEditor;
using UnityEngine;

using Overboard.Skateboard;

namespace Overboard.Editor.Randomizer
{
    public class SkateboardSORandomizer
    {
        [MenuItem("Tools/Skateboard/Randomize All Skateboard Stats")]
        private static void RandomizeAll()
        {
            var guids = AssetDatabase.FindAssets("t:SkateboardSO");
            int randomized = 0;

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var character = AssetDatabase.LoadAssetAtPath<SkateboardSO>(path);
                if (character == null || character.name == "Template") continue;

                character.Speed = Mathf.Round(Random.Range(10f, 18f) * 10f) / 10f;
                character.Handling = Mathf.Round(Random.Range(16f, 24f) * 10f) / 10f;

                EditorUtility.SetDirty(character);
                randomized++;
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"Randomized stats for {randomized} SkateboardSO assets.");
        }

        [MenuItem("Tools/Skateboard/Randomize All Skateboard Stats", validate = true)]
        private static bool ValidateRandomizeAll()
        {
            return AssetDatabase.FindAssets("t:SkateboardSO").Length > 0;
        }
    }
}
