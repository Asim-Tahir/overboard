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
                if (character == null) continue;

                character.Speed = Random.Range(1f, 100f);
                character.Handling = Random.Range(1f, 100f);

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
