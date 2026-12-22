using System.Collections.Generic;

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
            var seen = new HashSet<string>();
            int randomized = 0;

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var skateboard = AssetDatabase.LoadAssetAtPath<SkateboardSO>(path);
                if (skateboard == null || skateboard.name == "Template") continue;

                do
                {
                    skateboard.RandomizeStats();
                }
                while (!seen.Add($"{skateboard.Speed}|{skateboard.Handling}"));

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
