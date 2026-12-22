using UnityEngine;

namespace Overboard.Skateboard
{
    /// <summary>Spins the wheel mesh with its collider and reports whether it touches the ground.</summary>
    [RequireComponent(typeof(WheelCollider))]
    public class SkateboardWheelController : MonoBehaviour
    {
        [SerializeField] private Transform _wheelVisual;

        public bool IsGrounded { get; private set; }

        private WheelCollider _wheelCollider;
        private Vector3 _pivot;
        private float _spinAngle;

        private void Awake()
        {
            _wheelCollider = GetComponent<WheelCollider>();

            if (_wheelVisual == null || _wheelVisual.parent == null)
                return;

            if (_wheelVisual.TryGetComponent<Renderer>(out var renderer))
                _pivot = _wheelVisual.parent.InverseTransformPoint(renderer.bounds.center);
        }

        private void FixedUpdate()
        {
            IsGrounded = _wheelCollider != null && _wheelCollider.isGrounded;

            if (_wheelCollider == null || _wheelVisual == null)
                return;

            _spinAngle = Mathf.Repeat(_spinAngle + _wheelCollider.rpm * 6f * Time.fixedDeltaTime, 360f);

            var spin = Quaternion.AngleAxis(_spinAngle, Vector3.right);
            _wheelVisual.SetLocalPositionAndRotation(_pivot - spin * _pivot, spin);
        }
    }
}
