using UnityEngine;

namespace Overboard.Skateboard
{
    /// <summary>Checks whether a wheel touches the ground.</summary>
    [RequireComponent(typeof(SphereCollider))]
    public class SkateboardWheelController : MonoBehaviour
    {
        [SerializeField] private LayerMask _groundLayer = 1 << 3;
        [SerializeField, Range(0f, 1f)] private float _groundNormalThreshold = 0.5f;
        [SerializeField] private float _groundCheckMargin = 0.05f;

        public bool IsGrounded { get; private set; }

        private SphereCollider _sphereCollider;

        private void Awake()
        {
            _sphereCollider = GetComponent<SphereCollider>();
        }

        private void FixedUpdate()
        {
            if (_sphereCollider == null)
            {
                IsGrounded = false;
                return;
            }

            var center = _sphereCollider.transform.TransformPoint(_sphereCollider.center);
            var distance = _sphereCollider.radius + _groundCheckMargin;

            IsGrounded = (
                Physics.Raycast(center, Vector3.down, out var hit, distance, _groundLayer, QueryTriggerInteraction.Ignore) &&
                hit.normal.y > _groundNormalThreshold
            );
        }
    }
}
