using UnityEngine;

namespace Overboard.Skateboard
{
    [RequireComponent(typeof(SphereCollider))]
    public class SkateboardWheelController : MonoBehaviour
    {
        [SerializeField] private LayerMask _groundLayer = 1 << 3;
        [SerializeField, Range(0f, 1f)] private float _groundNormalThreshold = 0.5f;

        public bool IsGrounded { get; private set; }

        private void OnCollisionStay(Collision collision)
        {
            IsGrounded = false;

            if ((_groundLayer.value & (1 << collision.gameObject.layer)) == 0)
                return;

            int contactCount = collision.contactCount;
            for (int i = 0; i < contactCount; i++)
            {
                if (collision.GetContact(i).normal.y > _groundNormalThreshold)
                {
                    IsGrounded = true;
                    return;
                }
            }
        }

        private void OnCollisionExit(Collision collision)
        {
            if ((_groundLayer.value & (1 << collision.gameObject.layer)) != 0)
                IsGrounded = false;
        }
    }
}