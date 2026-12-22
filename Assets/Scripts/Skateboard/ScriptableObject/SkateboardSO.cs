using UnityEngine;

namespace Overboard.Skateboard
{
    [CreateAssetMenu(fileName = "Skateboard", menuName = "Skateboard/Base")]
    public class SkateboardSO : ScriptableObject
    {
        [Header("Basic Info")]
        public string Name;

        [Header("Prefabs")]
        public GameObject PreviewPrefab;
        public GameObject PlayablePrefab;

        [Header("Customization")]
        public ColorPaletteSO ColorPalette;
        public Material WheelMaterial;
        public Material DeckGripMaterial;
        public Material DeckBottomMaterial;
        public Material DeckSideMaterial;

        [Header("Stats")]
        [Range(10f, 18f)] public float Speed = 14f;
        [Range(16f, 24f)] public float Handling = 20f;

        [ContextMenu("Randomize Stats")]
        public void RandomizeStats()
        {
            float balance = Random.value;

            Speed = Mathf.Round(Mathf.Lerp(14f, 18f, Mathf.Clamp01(balance + Random.Range(-0.1f, 0.1f))) * 10f) / 10f;
            Handling = Mathf.Round(Mathf.Lerp(20f, 24f, Mathf.Clamp01(balance + Random.Range(-0.2f, 0.2f))) * 10f) / 10f;

#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}