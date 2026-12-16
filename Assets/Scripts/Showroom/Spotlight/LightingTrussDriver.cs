using System.Linq;
using UnityEngine;

namespace Overboard.Showroom.Spotlight
{
    public class LightingTrussDriver : MonoBehaviour
    {
        [Header("Spotlight")]
        [SerializeField] private GameObject _spotlightPrefab;
        private SpotlightDriver[] _spotlightDrivers;

        [Header("Lighting Truss")]
        [SerializeField] private LightingTrussPresetSO _lightingTrussPreset;

        public ColorPaletteSO ColorPalette { get; private set; }

        private void Awake()
        {
            SpawnSpotlights();

            _spotlightDrivers = GetComponentsInChildren<SpotlightDriver>();
        }

        private void SpawnSpotlights()
        {
            var spotlightPresets = _lightingTrussPreset != null ? _lightingTrussPreset.SpotlightPresets : null;
            var spotlightCount = spotlightPresets != null ? spotlightPresets.Length : 0;

            if (_spotlightPrefab == null || spotlightCount <= 0) return;

            if (!TryGetTrussLocalBounds(out var trussBounds))
            {
                Debug.LogWarning($"{nameof(LightingTrussDriver)}: no renderer found to calculate the truss bounds.", this);
                return;
            }

            var trussLength = trussBounds.max.x - trussBounds.min.x;
            var startOffset = Mathf.Max(0f, _lightingTrussPreset.StartOffset);
            var endOffset = Mathf.Max(0f, _lightingTrussPreset.EndOffset);

            var offsetTotal = startOffset + endOffset;
            if (offsetTotal > trussLength && offsetTotal > 0f)
            {
                Debug.LogWarning($"{nameof(LightingTrussDriver)}: spotlight offsets ({offsetTotal}) are larger than the truss ({trussLength}); clamping them proportionally.", this);
                var offsetScale = trussLength / offsetTotal;
                startOffset *= offsetScale;
                endOffset *= offsetScale;
            }

            var startX = trussBounds.min.x + startOffset;
            var endX = trussBounds.max.x - endOffset;

            for (var i = 0; i < spotlightCount; i++)
            {
                var t = spotlightCount == 1 ? 0.5f : (float)i / (spotlightCount - 1);

                var spotlightInstance = Instantiate(_spotlightPrefab, transform);
                spotlightInstance.name = $"Spotlight_{i + 1}";
                spotlightInstance.transform.localPosition = new Vector3(
                    Mathf.Lerp(startX, endX, t),
                    trussBounds.min.y,
                    trussBounds.center.z
                );

                var spotlightPreset = spotlightPresets[i];

                if (spotlightInstance.TryGetComponent<SpotlightDriver>(out var spotlightDriver) && spotlightPreset != null)
                {
                    spotlightDriver.ApplyPreset(spotlightPreset);
                }
            }
        }

        private bool TryGetTrussLocalBounds(out Bounds bounds)
        {
            bounds = default;
            var hasBounds = false;

            foreach (var renderer in GetComponentsInChildren<Renderer>())
            {
                var spotlightDriver = renderer.GetComponentInParent<SpotlightDriver>();
                if (spotlightDriver != null && spotlightDriver != this) continue;

                var localBounds = renderer.localBounds;
                var center = localBounds.center;
                var extents = localBounds.extents;

                for (var i = 0; i < 8; i++)
                {
                    var corner = center + Vector3.Scale(
                        extents,
                        new Vector3(
                            (i & 1) == 0 ? -1f : 1f,
                            (i & 2) == 0 ? -1f : 1f,
                            (i & 4) == 0 ? -1f : 1f
                        )
                    );

                    var localCorner = transform.InverseTransformPoint(renderer.transform.TransformPoint(corner));

                    if (!hasBounds)
                    {
                        bounds = new Bounds(localCorner, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                    {
                        bounds.Encapsulate(localCorner);
                    }
                }
            }

            return hasBounds;
        }

        /// <summary>
        /// Set color palette dynamically
        /// </summary>
        /// <param name="colorPalette">Color palette scriptable object data</param>
        public void SetColorPalette(ColorPaletteSO colorPalette)
        {
            ColorPalette = colorPalette;
        }

        /// <summary>
        /// Apply color palette to the spotlights
        /// </summary>
        public void ApplyColorPalette()
        {
            if (
                _spotlightDrivers == null ||
                _spotlightDrivers.Length == 0 ||
                ColorPalette == null ||
                ColorPalette.Colors == null ||
                ColorPalette.Colors.Length == 0
            )
                return;

            var colorPaletteSpotlightDrivers = _spotlightDrivers
                .Where(
                    d => d.Preset.LightAppearance == SpotlightPresetSO.LightAppearanceEnum.ColorPalette
                )
                .ToArray();

            var colorPaletteIndex = 0;
            foreach (var colorPaletteSpotlightDriver in colorPaletteSpotlightDrivers)
            {
                if (colorPaletteSpotlightDriver == null)
                    continue;

                var currentColor = ColorPalette.Colors[colorPaletteIndex];
                colorPaletteSpotlightDriver.SetLightColor(currentColor);

                colorPaletteIndex = (colorPaletteIndex + 1) % ColorPalette.Colors.Length;
            }
        }
    }
}
