using UnityEngine;

namespace Overboard.Race
{
  /// <summary>Gate a racer must cross in its travel direction to advance along a route.</summary>
  public class RaceCheckpoint : MonoBehaviour
  {
    private const float _crossingLateralMargin = 4f;
    private const float _proximityRadius = 8f;

    [SerializeField] private string _segment = "Main";
    [SerializeField] private float _halfWidth = 12f;

    private Vector3 _gateForward;
    private Vector3 _gateRight;

    public string Segment => _segment;
    public float HalfWidth => _halfWidth;
    public Vector3 GatePosition => transform.position;

    /// <summary>Travel direction through the gate (flattened transform forward).</summary>
    public Vector3 GateForward => _gateForward;

    public Vector3 GateRight => _gateRight;

    private void Awake()
    {
      RefreshDirections();
    }

    private void OnValidate()
    {
      RefreshDirections();
    }

    private void RefreshDirections()
    {
      var forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
      _gateForward = forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
      _gateRight = Vector3.Cross(Vector3.up, _gateForward).normalized;
    }

    /// <summary>True when moving from previous to current position crosses the gate plane
    /// within the gate width, or current position is within proximity of the gate centre.</summary>
    public bool HasCrossed(Vector3 previousPosition, Vector3 currentPosition)
    {
      var forward = GateForward;
      var previousOffset = new Vector3(previousPosition.x - GatePosition.x, 0f, previousPosition.z - GatePosition.z);
      var currentOffset = new Vector3(currentPosition.x - GatePosition.x, 0f, currentPosition.z - GatePosition.z);

      float previousSigned = Vector3.Dot(previousOffset, forward);
      float currentSigned = Vector3.Dot(currentOffset, forward);

      if (previousSigned < 0f && currentSigned >= 0f)
      {
        float lateral = Mathf.Abs(Vector3.Dot(currentOffset, GateRight));
        if (lateral <= _halfWidth + _crossingLateralMargin)
          return true;
      }

      return previousSigned <= 0f
        && currentSigned <= 0f
        && currentOffset.sqrMagnitude <= _proximityRadius * _proximityRadius;
    }

    private void OnDrawGizmosSelected()
    {
      var center = GatePosition;
      var right = GateRight;

      Gizmos.color = Color.cyan;
      Gizmos.DrawLine(center - right * _halfWidth, center + right * _halfWidth);
      Gizmos.DrawLine(center, center + GateForward * 4f);
      Gizmos.DrawWireSphere(center, 1f);
    }
  }
}
