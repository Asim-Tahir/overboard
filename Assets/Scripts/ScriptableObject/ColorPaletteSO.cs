using UnityEngine;

[CreateAssetMenu(fileName = "ColorPalette", menuName = "Color Palette/Base")]
public class ColorPaletteSO : ScriptableObject
{
  [Header("Basic Info")]
  public string Name;

  [Header("Swatches")]
  public Color[] Colors;
}
