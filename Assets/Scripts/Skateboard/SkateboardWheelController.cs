using UnityEngine;

namespace Overboard.Skateboard
{
    /// <summary>Checks whether a wheel touches the ground.</summary>
    [RequireComponent(typeof(WheelCollider))]
    public class SkateboardWheelController : MonoBehaviour
    {
        public bool IsGrounded { get; private set; }

        private WheelCollider _wheelCollider;

        private void Awake()
        {
            _wheelCollider = GetComponent<WheelCollider>();
        }

        private void FixedUpdate()
        {
            IsGrounded = _wheelCollider != null && _wheelCollider.isGrounded;
        }
    }
}
