using NaughtyAttributes;
using UnityEngine;

namespace Overboard.Showroom.Spotlight
{
  public class SpotlightDriver : MonoBehaviour
  {
    [SerializeField, ReadOnly] private SpotlightPresetSO _preset;

    private Light _light;
    private LightAnchor _lightAnchor;

    public SpotlightPresetSO Preset => _preset;

    private void Awake()
    {
      _light = GetComponentInChildren<Light>();
      _lightAnchor = GetComponentInChildren<LightAnchor>();
    }

    public void ApplyPreset(SpotlightPresetSO preset)
    {
      _preset = preset;

      ApplyPresetToLight();
      ApplyPresetToLightAnchor();
    }

    private void ApplyPresetToLight()
    {
      if (_light == null) return;

      _light.colorTemperature = _preset.ColorTemperature;
      _light.intensity = _preset.Intensity;
      _light.range = _preset.Range;
      _light.spotAngle = _preset.SpotAngle.y;
      _light.innerSpotAngle = _preset.SpotAngle.x;
      _light.transform.localEulerAngles = new Vector3(_preset.Elevation, _preset.Orbit, _preset.Roll);

      SetLightColor(_preset.Color, _preset.Filter);
      SetLightUseColorTemperature();
    }

    private void ApplyPresetToLightAnchor()
    {
      if (_lightAnchor == null) return;

      _lightAnchor.yaw = _preset.Orbit;
      _lightAnchor.pitch = _preset.Elevation;
      _lightAnchor.roll = _preset.Roll;
    }

    public void SetLightColor(Color color, Color? filter = null)
    {
      if (_light == null) return;

      var lightColor = color;
      if (filter?.a > 0f)
      {
        lightColor *= (Color)filter;
      }

      _light.color = lightColor;
    }

    private void SetLightUseColorTemperature()
    {
      if (_light == null) return;

      bool useColorTemperature = _preset.LightAppearance switch
      {
        SpotlightPresetSO.LightAppearanceEnum.FilterAndTemperature => true,
        SpotlightPresetSO.LightAppearanceEnum.Color => false,
        SpotlightPresetSO.LightAppearanceEnum.ColorPalette => false,
        _ => false
      };

      _light.useColorTemperature = useColorTemperature;
    }

    private void OnDrawGizmosSelected()
    {
      var light = _light != null ? _light : GetComponentInChildren<Light>(true);

      if (_preset != null)
      {
        var position = light != null ? light.transform.position : transform.position;
        var parentRotation = light != null && light.transform.parent != null
          ? light.transform.parent.rotation
          : transform.rotation;

        var rotation = parentRotation * Quaternion.Euler(_preset.Elevation, _preset.Orbit, _preset.Roll);

        SpotlightGizmo.Draw(position, rotation, _preset.SpotAngle.y, _preset.Range);
        return;
      }

      if (light == null || light.type != LightType.Spot) return;

      SpotlightGizmo.Draw(light.transform.position, light.transform.rotation, light.spotAngle, light.range);
    }
  }
}
