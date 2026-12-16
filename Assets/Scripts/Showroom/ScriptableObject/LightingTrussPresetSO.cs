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
    /// <summary>Inset from the truss start, in truss-local units at the mesh's normal 1x import scale (5 m truss). Retune if the truss import scale changes.</summary>
    public float StartOffset = 0.35f;
    /// <summary>Inset from the truss end, in truss-local units at the mesh's normal 1x import scale (5 m truss). Retune if the truss import scale changes.</summary>
    public float EndOffset = 0.45f;

    [Header("Preset")]
    public SpotlightPresetSO[] SpotlightPresets;
  }
}
