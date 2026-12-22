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
    [Range(10f, 17.5f)] public float Handling = 14f;

    [ContextMenu("Randomize Stats")]
    private void RandomizeStats()
    {
        Handling = Mathf.Round(Random.Range(10f, 17.5f) * 10f) / 10f;

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
