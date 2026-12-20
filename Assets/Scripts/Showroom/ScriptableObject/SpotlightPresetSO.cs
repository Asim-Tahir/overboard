using NaughtyAttributes;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

using Overboard.Attributes;

using ShowIfAttribute = Overboard.Attributes.ShowIfAttribute;

namespace Overboard.Showroom.Spotlight
{
  [CreateAssetMenu(fileName = "SpotlightPresetSO", menuName = "Presets/Showroom/Spotlight")]
  public class SpotlightPresetSO : ScriptableObject
  {
    public enum LightAppearanceEnum
    {
      ColorPalette = 0,
      Color = 1,
      FilterAndTemperature = 2,
    }

    [Header("Basic Info")]
    public string Name;

    [
      Foldout("Shape"),
      MinMaxSlider(0f, 179f),
      Label("Inner / Outer Spot Angle")
    ]
    public Vector2 SpotAngle = new(0, 10);

    private DropdownList<LightAppearanceEnum> _lightAppearanceValues => new()
  {
    { "Color Palette", LightAppearanceEnum.ColorPalette },
    { "Color", LightAppearanceEnum.Color },
    { "Filter and Temperature", LightAppearanceEnum.FilterAndTemperature }
  };

    [
      Foldout("Emission"),
      Dropdown(nameof(_lightAppearanceValues)),
    ]
    public LightAppearanceEnum LightAppearance;

    [
      ShowIf(nameof(LightAppearance), new string[] { nameof(LightAppearanceEnum.Color), nameof(LightAppearanceEnum.ColorPalette) }),
      DisableIf(nameof(LightAppearance), LightAppearanceEnum.ColorPalette),
      Foldout("Emission")
    ]
    public Color Color = Color.white;

    [
      ShowIf(nameof(LightAppearance), nameof(LightAppearanceEnum.FilterAndTemperature)),
      Foldout("Emission"),
      KelvinRange(1500f, 20000f),
      Label("Temperature")
    ]
    public float ColorTemperature = 1500f;

    [
      ShowIf(nameof(LightAppearance), nameof(LightAppearanceEnum.FilterAndTemperature)),
      Foldout("Emission")
    ]
    public Color Filter = Color.white;

    /// <summary>Light intensity in candela (physical falloff: brightness drops with the square of distance). Retune when the truss height or import scale changes — halving the distance needs a quarter of the intensity for the same look.</summary>
    [
      Foldout("Emission"),
      Min(0f)
    ]
    public float Intensity = 0f;

    /// <summary>Light range in meters: distance at which the light's influence fades out. Scale linearly with truss height/import scale.</summary>
    [
      Foldout("Emission"),
      Min(0f)
    ]
    public float Range = 0f;

    [
      Foldout("Light Anchor"),
      Angle(-180, 179f, start: 180f)
    ]
    public int Orbit = 0;

    [
      Foldout("Light Anchor"),
      Angle(-180, 179, start: 270f)
    ]
    public int Elevation = 0;

    [
      Foldout("Light Anchor"),
      Angle(-180, 179f, start: 0f)
    ]
    public int Roll = 0;

#if UNITY_EDITOR
    private void OnValidate()
    {
      SceneView.RepaintAll();

      if (!Application.isPlaying) return;

      foreach (var spotlightDriver in Object.FindObjectsByType<SpotlightDriver>(FindObjectsInactive.Include))
      {
        if (spotlightDriver.Preset == this)
          spotlightDriver.ApplyPreset(this);
      }
    }
#endif
  }
}