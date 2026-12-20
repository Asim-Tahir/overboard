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
            if (_spotlightPrefab == null) return;

            var spotlightPresets = GetSpotlightPresets();
            if (spotlightPresets == null || spotlightPresets.Length == 0) return;

            if (!TryGetSpotlightLocalPositions(out var localPositions, logWarnings: true)) return;

            for (var i = 0; i < localPositions.Length; i++)
            {
                var spotlightInstance = Instantiate(_spotlightPrefab, transform);
                spotlightInstance.name = $"Spotlight_{i + 1}";
                spotlightInstance.transform.localPosition = localPositions[i];

                var spotlightPreset = spotlightPresets[i];

                if (spotlightInstance.TryGetComponent<SpotlightDriver>(out var spotlightDriver) && spotlightPreset != null)
                {
                    spotlightDriver.ApplyPreset(spotlightPreset);
                }
            }
        }

        private SpotlightPresetSO[] GetSpotlightPresets()
        {
            return _lightingTrussPreset != null ? _lightingTrussPreset.SpotlightPresets : null;
        }

        private bool TryGetSpotlightLocalPositions(out Vector3[] localPositions, bool logWarnings)
        {
            localPositions = null;

            var spotlightPresets = GetSpotlightPresets();
            var spotlightCount = spotlightPresets != null ? spotlightPresets.Length : 0;

            if (spotlightCount <= 0) return false;

            if (!TryGetTrussLocalBounds(out var trussBounds))
            {
                if (logWarnings)
                {
                    Debug.LogWarning($"{nameof(LightingTrussDriver)}: no renderer found to calculate the truss bounds.", this);
                }

                return false;
            }

            var trussLength = trussBounds.max.x - trussBounds.min.x;
            var startOffset = Mathf.Max(0f, _lightingTrussPreset.StartOffset);
            var endOffset = Mathf.Max(0f, _lightingTrussPreset.EndOffset);

            var offsetTotal = startOffset + endOffset;
            if (offsetTotal > trussLength && offsetTotal > 0f)
            {
                if (logWarnings)
                {
                    Debug.LogWarning($"{nameof(LightingTrussDriver)}: spotlight offsets ({offsetTotal}) are larger than the truss ({trussLength}); clamping them proportionally.", this);
                }

                var offsetScale = trussLength / offsetTotal;
                startOffset *= offsetScale;
                endOffset *= offsetScale;
            }

            var startX = trussBounds.min.x + startOffset;
            var endX = trussBounds.max.x - endOffset;

            localPositions = new Vector3[spotlightCount];
            for (var i = 0; i < spotlightCount; i++)
            {
                var t = spotlightCount == 1 ? 0.5f : (float)i / (spotlightCount - 1);
                localPositions[i] = new Vector3(Mathf.Lerp(startX, endX, t), trussBounds.min.y, trussBounds.center.z);
            }

            return true;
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

        private void OnDrawGizmosSelected()
        {
            if (TryGetTrussLocalBounds(out var trussBounds))
            {
                var previousMatrix = Gizmos.matrix;
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.color = new Color(0.4f, 0.9f, 1f, 0.6f);
                Gizmos.DrawWireCube(trussBounds.center, trussBounds.size);
                Gizmos.matrix = previousMatrix;
            }

            if (Application.isPlaying) return;

            if (!TryGetSpotlightLocalPositions(out var localPositions, logWarnings: false)) return;

            var spotlightPresets = GetSpotlightPresets();
            for (var i = 0; i < localPositions.Length; i++)
            {
                var spotlightPreset = spotlightPresets[i];
                if (spotlightPreset == null) continue;

                var position = transform.TransformPoint(localPositions[i]);
                var rotation = transform.rotation * Quaternion.Euler(spotlightPreset.Elevation, spotlightPreset.Orbit, spotlightPreset.Roll);

                SpotlightGizmo.Draw(position, rotation, spotlightPreset.SpotAngle.y, spotlightPreset.Range);
            }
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
