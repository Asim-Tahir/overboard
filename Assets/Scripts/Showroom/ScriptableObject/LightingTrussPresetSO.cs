using System;
using UnityEngine;

namespace Overboard.Showroom.Spotlight
{
  [CreateAssetMenu(fileName = "LightingTrussPreset", menuName = "Presets/Showroom/Lighting Truss")]
  public class LightingTrussPresetSO : ScriptableObject
  {
    [Header("Basic Info")]
    public string Name;

    [Header("Offset")]
    public float StartOffset = 1.75f;
    public float EndOffset = 2.25f;

    [Header("Preset")]
    public SpotlightPresetSO[] SpotlightPresets;
  }
}
