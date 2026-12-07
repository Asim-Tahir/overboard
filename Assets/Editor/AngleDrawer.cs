using UnityEditor;
using UnityEngine;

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

    float min = angleAttribute.Min;
    float max = angleAttribute.Max;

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

    Color fillColor = ColorForLabel(label.text);

    DrawDial(dialRect, value, min, max, fillColor);
    HandleDialInput(dialRect, property, min, max, angleAttribute.Snap);

    float labelWidth = EditorGUIUtility.labelWidth;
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
      value = SnapAndClamp(value, min, max, angleAttribute.Snap);
      SetValue(property, value);
    }

    EditorGUI.EndProperty();
  }

  private static void DrawDial(
    Rect rect,
    float value,
    float min,
    float max,
    Color fillColor
  )
  {
    Vector2 center = rect.center;
    float radius = rect.width * 0.5f - HandleRadius - 2f;

    // The value's position around the dial is its normalized position
    // between Min and Max. The sweep starts at the top and goes clockwise.
    float fraction = max > min ? Mathf.Clamp01((value - min) / (max - min)) : 0f;
    float sweepDegrees = fraction * 360f;

    DrawClockwiseArc(center, radius, sweepDegrees, fillColor);

    Handles.color = new(0.75f, 0.75f, 0.75f, 1f);
    Handles.DrawWireDisc(center, Vector3.forward, radius);

    Vector2 handlePosition = PointOnDial(center, radius, sweepDegrees);
    Handles.color = Color.white;
    Handles.DrawSolidDisc(handlePosition, Vector3.forward, HandleRadius);

    Handles.color = Color.black;
    Handles.DrawWireDisc(handlePosition, Vector3.forward, HandleRadius);
  }

  private static void DrawClockwiseArc(
    Vector2 center,
    float radius,
    float sweepDegrees,
    Color color
  )
  {
    if (sweepDegrees <= 0f)
      return;

    Handles.color = color;

    int segments = Mathf.Max(
      1,
      Mathf.CeilToInt(ArcSegments * sweepDegrees / 360f)
    );

    for (int i = 0; i < segments; i++)
    {
      float startAngle = sweepDegrees * i / segments;
      float endAngle = sweepDegrees * (i + 1) / segments;

      Vector2 p0 = PointOnDial(center, radius, startAngle);
      Vector2 p1 = PointOnDial(center, radius, endAngle);

      Handles.DrawAAConvexPolygon(
        center,
        p0,
        p1
      );
    }
  }

  private static Vector2 PointOnDial(Vector2 center, float radius, float clockwiseDegrees)
  {
    float radians = clockwiseDegrees * Mathf.Deg2Rad;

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
    float snap
  )
  {
    if (max <= min)
    {
      SetValue(property, min);
      return;
    }

    Vector2 offset = mousePosition - dialRect.center;

    // Convert to clockwise degrees from the top, then to the attribute range.
    float degrees = Mathf.Atan2(offset.x, -offset.y) * Mathf.Rad2Deg;
    if (degrees < 0f)
      degrees += 360f;

    float value = min + (degrees / 360f) * (max - min);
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
