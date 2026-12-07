using UnityEngine;

[CreateAssetMenu(fileName = "RealisticSkateboardSO", menuName = "Skateboard/Realistic")]
public class RealisticSkateboardSO : ScriptableObject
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
    [Range(1f, 100f)] public float Speed;
    [Range(1f, 100f)] public float Handling;
}
