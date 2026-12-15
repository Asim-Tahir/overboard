using UnityEngine;

[CreateAssetMenu(fileName = "CharacterSO", menuName = "Character/Base")]
public class CharacterSO : ScriptableObject
{
    [Header("Basic Info")]
    public string Name;

    [Header("Prefabs")]
    public GameObject PreviewPrefab;
    public GameObject PlayablePrefab;

    [Header("Stats")]
    [Range(12f, 18f)] public float Speed = 14f;
    [Range(16f, 24f)] public float Handling = 18f;

    [ContextMenu("Randomize Stats")]
    private void RandomizeStats()
    {
        Speed = Mathf.Round(Random.Range(12f, 18f) * 10f) / 10f;
        Handling = Mathf.Round(Random.Range(16f, 24f) * 10f) / 10f;

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
