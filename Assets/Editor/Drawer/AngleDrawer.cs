using UnityEditor;
using UnityEngine;

using Overboard.Attributes;

namespace Overboard.Editor.Drawer
{
  [CustomPropertyDrawer(typeof(AngleAttribute))]
  public class AngleDrawer : PropertyDrawer
  {
    private const float DialSize = 72f;
    private const float DialTopPadding = 4f;
    private const float LabelRowHeight = 20f;
    private const float BottomPadding = 4f;
    private const float HandleRadius = 5f;
    private const int ArcSegments = 48;

    private static readonly int DragControlHint = "AngleDrawerDragControl".GetHashCode();

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
      return DialTopPadding + DialSize + LabelRowHeight + BottomPadding;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
      AngleAttribute angleAttribute = (AngleAttribute)attribute;

      if (
        property.propertyType != SerializedPropertyType.Float &&
        property.propertyType != SerializedPropertyType.Integer
      )
      {
        EditorGUI.HelpBox(
          position,
          "AngleAttribute supports float and int fields only.",
          MessageType.Error
        );
        return;
      }

      var min = angleAttribute.Min;
      var max = angleAttribute.Max;
      var start = angleAttribute.Start;
      var snap = angleAttribute.Snap;

      if (max < min)
      {
        (max, min) = (min, max);
      }

      EditorGUI.BeginProperty(position, label, property);

      Rect dialRect = new(
        position.x + (position.width - DialSize) * 0.5f,
        position.y + DialTopPadding,
        DialSize,
        DialSize
      );

      Rect valueRow = new(
        position.x,
        dialRect.yMax,
        position.width,
        LabelRowHeight
      );

      float value = GetValue(property);
      value = Mathf.Clamp(value, min, max);

      var sweepDegrees = value;
      var fillColor = ColorForLabel(label.text);

      DrawDial(dialRect, sweepDegrees, start, fillColor);
      HandleDialInput(dialRect, property, min, max, start, snap);

      var labelWidth = EditorGUIUtility.labelWidth;
      Rect labelRect = new(valueRow.x, valueRow.y, labelWidth, valueRow.height);
      Rect fieldRect = new(
        valueRow.x + labelWidth,
        valueRow.y,
        Mathf.Max(0f, valueRow.width - labelWidth),
        valueRow.height
      );

      EditorGUI.LabelField(labelRect, label);

      EditorGUI.BeginChangeCheck();

      if (property.propertyType == SerializedPropertyType.Float)
      {
        value = EditorGUI.FloatField(fieldRect, property.floatValue);
      }
      else
      {
        value = EditorGUI.IntField(fieldRect, property.intValue);
      }

      if (EditorGUI.EndChangeCheck())
      {
        value = SnapAndClamp(value, min, max, snap);
        SetValue(property, value);
      }

      EditorGUI.EndProperty();
    }

    private static void DrawDial(
      Rect rect,
      float sweepDegrees,
      float start,
      Color fillColor
    )
    {
      var center = rect.center;
      var radius = rect.width * 0.5f - HandleRadius - 2f;
      DrawClockwiseArc(center, radius, start, sweepDegrees, fillColor);

      Handles.color = new(0.75f, 0.75f, 0.75f, 1f);
      Handles.DrawWireDisc(center, Vector3.forward, radius);

      var startPosition = PointOnDial(center, radius + HandleRadius, start);
      var startInner = PointOnDial(center, radius - HandleRadius * 0.5f, start);
      Handles.color = Color.white;
      Handles.DrawLine(startInner, startPosition);

      var handlePosition = PointOnDial(center, radius, start + sweepDegrees);

      Handles.color = Color.white;
      var dir = (handlePosition - center).normalized;
      Vector2 perp = new Vector2(-dir.y, dir.x) * 0.5f;
      Handles.DrawAAConvexPolygon(
          center - perp,
          center + perp,
          handlePosition + perp,
          handlePosition - perp
      );

      Handles.color = Color.white;
      Handles.DrawSolidDisc(handlePosition, Vector3.forward, HandleRadius);

      Handles.color = Color.black;
      Handles.DrawWireDisc(handlePosition, Vector3.forward, HandleRadius);
    }

    private static void DrawClockwiseArc(
      Vector2 center,
      float radius,
      float start,
      float sweepDegrees,
      Color color
    )
    {
      if (sweepDegrees == 0f)
        return;

      Handles.color = color;
      var arcStart = sweepDegrees > 0f ? start : start + sweepDegrees;
      var arcSweep = Mathf.Abs(sweepDegrees);

      var segments = Mathf.Max(
        1,
        Mathf.CeilToInt(ArcSegments * arcSweep / 360f)
      );

      for (int i = 0; i < segments; i++)
      {
        var segStart = arcStart + arcSweep * i / segments;
        var segEnd = arcStart + arcSweep * (i + 1) / segments;

        Vector2 p0 = PointOnDial(center, radius, segStart);
        Vector2 p1 = PointOnDial(center, radius, segEnd);

        Handles.DrawAAConvexPolygon(
          center,
          p0,
          p1
        );
      }
    }

    private static Vector2 PointOnDial(Vector2 center, float radius, float clockwiseDegrees)
    {
      var radians = clockwiseDegrees * Mathf.Deg2Rad;

      return new(
        center.x + Mathf.Sin(radians) * radius,
        center.y - Mathf.Cos(radians) * radius
      );
    }

    private static void HandleDialInput(
      Rect dialRect,
      SerializedProperty property,
      float min,
      float max,
      float start,
      float snap
    )
    {
      int controlId = GUIUtility.GetControlID(DragControlHint, FocusType.Passive, dialRect);
      Event currentEvent = Event.current;

      switch (currentEvent.GetTypeForControl(controlId))
      {
        case EventType.MouseDown:
          if (currentEvent.button == 0 && dialRect.Contains(currentEvent.mousePosition))
          {
            GUIUtility.hotControl = controlId;
            UpdateValueFromMouse(
              currentEvent.mousePosition,
              dialRect,
              property,
              min,
              max,
              start,
              snap
            );
            currentEvent.Use();
          }
          break;

        case EventType.MouseDrag:
          if (GUIUtility.hotControl == controlId)
          {
            UpdateValueFromMouse(
              currentEvent.mousePosition,
              dialRect,
              property,
              min,
              max,
              start,
              snap
            );
            currentEvent.Use();
          }
          break;

        case EventType.MouseUp:
          if (GUIUtility.hotControl == controlId && currentEvent.button == 0)
          {
            GUIUtility.hotControl = 0;
            currentEvent.Use();
          }
          break;
      }
    }

    private static void UpdateValueFromMouse(
      Vector2 mousePosition,
      Rect dialRect,
      SerializedProperty property,
      float min,
      float max,
      float start,
      float snap
    )
    {
      if (max <= min)
      {
        SetValue(property, min);
        return;
      }

      var offset = mousePosition - dialRect.center;
      var degrees = Mathf.Atan2(offset.x, -offset.y) * Mathf.Rad2Deg;
      if (degrees < 0f)
        degrees += 360f;

      var sweepDegrees = Mathf.Repeat(degrees - start, 360f);
      if (sweepDegrees > 180f)
        sweepDegrees -= 360f;

      float value = sweepDegrees;
      SetValue(property, SnapAndClamp(value, min, max, snap));
    }

    private static float SnapAndClamp(float value, float min, float max, float snap)
    {
      if (snap > 0f)
        value = min + Mathf.Round((value - min) / snap) * snap;

      return Mathf.Clamp(value, min, max);
    }

    private static float GetValue(SerializedProperty property)
    {
      return property.propertyType == SerializedPropertyType.Float
          ? property.floatValue
          : property.intValue;
    }

    private static void SetValue(SerializedProperty property, float value)
    {
      if (property.propertyType == SerializedPropertyType.Float)
      {
        property.floatValue = value;
      }
      else if (property.propertyType == SerializedPropertyType.Integer)
      {
        property.intValue = Mathf.RoundToInt(value);
      }
    }

    private static Color ColorForLabel(string label)
    {
      Random.State previousState = Random.state;
      Random.InitState(label.GetHashCode());

      Color color = Color.HSVToRGB(
        Random.value,
        0.65f,
        0.95f
      );

      Random.state = previousState;
      return color;
    }
  }
}
