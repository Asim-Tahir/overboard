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
    [Range(1f, 100f)] public float Speed;
    [Range(1f, 100f)] public float Handling;

    [ContextMenu("Randomize Stats")]
    private void RandomizeStats()
    {
        Speed = Random.Range(1f, 100f);
        Handling = Random.Range(1f, 100f);

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
