using UnityEngine;

namespace Overboard.Showroom.Spotlight
{
  /// <summary>
  /// Draws a spotlight preview matching the look of Unity's built-in Light gizmo:
  /// the light icon, the spot cone and its range circle.
  /// </summary>
  public static class SpotlightGizmo
  {
    private const int CircleSegments = 64;
    private const int ConeSides = 4;

    private static readonly Color ConeColor = new(254f / 255f, 253f / 255f, 136f / 255f, 128f / 255f);
    private static readonly Color HandleColor = new(254f / 255f, 253f / 255f, 136f / 255f, 1f);

    /// <summary>Draws a spot light preview in world space.</summary>
    /// <param name="position">World position of the light.</param>
    /// <param name="rotation">World orientation of the light, pointing along forward.</param>
    /// <param name="spotAngle">Outer spot angle in degrees.</param>
    /// <param name="range">Light range in world units.</param>
    public static void Draw(Vector3 position, Quaternion rotation, float spotAngle, float range)
    {
      if (range <= 0f)
        return;

      var radius = Mathf.Tan(Mathf.Min(spotAngle * 0.5f, 89f) * Mathf.Deg2Rad) * range;
      var circleCenter = Vector3.forward * range;

      var previousMatrix = Gizmos.matrix;
      var coneMatrix = Matrix4x4.TRS(position, rotation, Vector3.one);
      Gizmos.matrix = coneMatrix;

      Gizmos.color = ConeColor;

      for (var i = 0; i < ConeSides; i++)
      {
        var sideAngle = i * Mathf.PI * 2f / ConeSides;
        Gizmos.DrawLine(Vector3.zero, circleCenter + GetCirclePoint(sideAngle, radius));
      }

      for (var i = 0; i < CircleSegments; i++)
      {
        var startAngle = i * Mathf.PI * 2f / CircleSegments;
        var endAngle = (i + 1) * Mathf.PI * 2f / CircleSegments;

        Gizmos.DrawLine(
          circleCenter + GetCirclePoint(startAngle, radius),
          circleCenter + GetCirclePoint(endAngle, radius)
        );
      }

      Gizmos.matrix = previousMatrix;

      Gizmos.color = HandleColor;
      var handleSize = range * 0.015f;
      DrawHandleDot(coneMatrix.MultiplyPoint3x4(circleCenter), handleSize);

      for (var i = 0; i < ConeSides; i++)
      {
        var sideAngle = i * Mathf.PI * 2f / ConeSides;
        DrawHandleDot(coneMatrix.MultiplyPoint3x4(circleCenter + GetCirclePoint(sideAngle, radius)), handleSize);
      }

      Gizmos.DrawIcon(position, "SpotLight Gizmo", true);
    }

    private static void DrawHandleDot(Vector3 worldPosition, float size)
    {
      var cameraRotation = Camera.current != null ? Camera.current.transform.rotation : Quaternion.identity;

      var previousMatrix = Gizmos.matrix;
      Gizmos.matrix = Matrix4x4.TRS(worldPosition, cameraRotation, Vector3.one);
      Gizmos.DrawCube(Vector3.zero, new Vector3(size, size, 0.0001f));
      Gizmos.matrix = previousMatrix;
    }

    private static Vector3 GetCirclePoint(float angle, float radius)
    {
      return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
    }
  }
}
