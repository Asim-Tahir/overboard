using UnityEngine;

namespace Overboard.Rendering
{
    /// <summary>
    /// Turns off renderers that are too far from the camera to matter.
    /// Small objects are culled sooner than large ones, which works like a
    /// cheap, automatic LOD for the scenery under this transform.
    /// </summary>
    public class DistanceCuller : MonoBehaviour
    {
        [SerializeField, Min(0f), Tooltip("Distance at which small objects stop rendering, in meters.")]
        private float _smallObjectDistance = 120f;

        [SerializeField, Min(0f), Tooltip("Distance at which large objects stop rendering, in meters.")]
        private float _largeObjectDistance = 500f;

        [SerializeField, Min(0f), Tooltip("Objects whose largest bound axis is below this size count as small, in meters.")]
        private float _smallObjectSize = 2f;

        [SerializeField, Min(0.01f), Tooltip("Seconds between visibility updates.")]
        private float _updateInterval = 0.25f;

        private Renderer[] _renderers;
        private float[] _sizes;
        private float _nextUpdate;
        private Camera _camera;

        private void Awake()
        {
            _renderers = GetComponentsInChildren<Renderer>(true);
            _sizes = new float[_renderers.Length];

            for (int i = 0; i < _renderers.Length; i++)
            {
                var size = _renderers[i].bounds.size;
                _sizes[i] = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            }
        }

        private void OnEnable()
        {
            _nextUpdate = 0f;
        }

        private void OnDisable()
        {
            if (_renderers == null)
            {
                return;
            }

            foreach (var renderer in _renderers)
            {
                if (renderer != null)
                {
                    renderer.forceRenderingOff = false;
                }
            }
        }

        private void Update()
        {
            if (Time.unscaledTime < _nextUpdate)
            {
                return;
            }

            _nextUpdate = Time.unscaledTime + _updateInterval;

            if (_camera == null)
            {
                _camera = Camera.main;
            }

            if (_camera == null || _renderers == null)
            {
                return;
            }

            Vector3 cameraPosition = _camera.transform.position;

            for (int i = 0; i < _renderers.Length; i++)
            {
                var renderer = _renderers[i];
                if (renderer == null || !renderer.enabled)
                {
                    continue;
                }

                float limit = _sizes[i] < _smallObjectSize ? _smallObjectDistance : _largeObjectDistance;
                float distance = Mathf.Sqrt(renderer.bounds.SqrDistance(cameraPosition));
                renderer.forceRenderingOff = distance > limit;
            }
        }
    }
}
