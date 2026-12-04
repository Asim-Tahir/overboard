using UnityEngine;

[CreateAssetMenu(fileName = "SkateboardSO", menuName = "Skateboard/Base")]
public class SkateboardSO : ScriptableObject
{
    [Header("Basic Info")]
    public string Name;

    [Header("Prefabs")]
    public GameObject PreviewPrefab;
    public GameObject PlayablePrefab;

    [Header("Customization")]
    public Material WheelMaterial;
    public Material BoardMaterial;

    [Header("Stats")]
    [Range(1f, 100f)] public float Speed;
    [Range(1f, 100f)] public float Handling;
}
