using UnityEditor;
using UnityEngine;

using Overboard.Attributes;

namespace Overboard.Editor.Drawer
{
  [CustomPropertyDrawer(typeof(KelvinRangeAttribute))]
  public sealed class KelvinRangeDrawer : PropertyDrawer
  {
    private const float UnitWidth = 48f;

    public override float GetPropertyHeight(
      SerializedProperty property,
      GUIContent label
    )
    {
      return EditorGUIUtility.singleLineHeight * 2f
          + EditorGUIUtility.standardVerticalSpacing;
    }

    public override void OnGUI(
      Rect position,
      SerializedProperty property,
      GUIContent label
    )
    {
      bool isFloat = property.propertyType == SerializedPropertyType.Float;
      bool isInt = property.propertyType == SerializedPropertyType.Integer;

      if (!isFloat && !isInt)
      {
        EditorGUI.PropertyField(position, property, label, true);
        return;
      }

      KelvinRangeAttribute range = (KelvinRangeAttribute)attribute;
      float min = range.Min;
      float max = Mathf.Max(range.Max, min);

      EditorGUI.BeginProperty(position, label, property);

      float lineHeight = EditorGUIUtility.singleLineHeight;
      float spacing = EditorGUIUtility.standardVerticalSpacing;
      float labelWidth = EditorGUIUtility.labelWidth;

      Rect firstLine = new(
        position.x,
        position.y,
        position.width,
        lineHeight
      );

      Rect secondLine = new(
        position.x,
        position.y + lineHeight + spacing,
        position.width,
        lineHeight
      );

      Rect labelRect = new(
        firstLine.x,
        firstLine.y,
        labelWidth,
        lineHeight
      );

      Rect gradientRect = new(
        firstLine.x + labelWidth,
        firstLine.y + 2f,
        firstLine.width - labelWidth,
        lineHeight - 4f
      );

      Rect numberRect = new(
        secondLine.x + labelWidth,
        secondLine.y,
        secondLine.width - labelWidth - UnitWidth,
        lineHeight
      );

      Rect unitRect = new(
        numberRect.xMax,
        secondLine.y,
        UnitWidth,
        lineHeight
      );

      EditorGUI.LabelField(labelRect, label);

      float value = isInt ? property.intValue : property.floatValue;
      value = Mathf.Clamp(value, min, max);

      int controlId = GUIUtility.GetControlID(
        FocusType.Passive,
        gradientRect
      );

      DrawKelvinGradient(gradientRect, value, min, max);
      HandleGradientInput(gradientRect, controlId, ref value, min, max);
      value = SnapValue(value, min, max, range.Snap);

      if (isInt)
      {
        int intValue = EditorGUI.IntField(numberRect, Mathf.RoundToInt(value));
        intValue = Mathf.RoundToInt(SnapValue(intValue, min, max, range.Snap));

        property.intValue = Mathf.Clamp(
            intValue,
            Mathf.CeilToInt(min),
            Mathf.FloorToInt(max)
        );
      }
      else
      {
        float floatValue = EditorGUI.FloatField(numberRect, value);
        property.floatValue = SnapValue(floatValue, min, max, range.Snap);
      }

      EditorGUI.LabelField(unitRect, "Kelvin");
      EditorGUI.EndProperty();
    }

    private static void DrawKelvinGradient(
      Rect rect,
      float value,
      float min,
      float max
    )
    {
      const int steps = 64;

      for (int i = 0; i < steps; i++)
      {
        float t = i / (float)(steps - 1);
        float kelvin = Mathf.Lerp(min, max, t);
        Color color = KelvinToColor(kelvin);

        Rect segment = new Rect(
            rect.x + rect.width * i / steps,
            rect.y,
            rect.width / steps + 1f,
            rect.height
        );

        EditorGUI.DrawRect(segment, color);
      }

      float markerT = max > min
          ? Mathf.Clamp01((value - min) / (max - min))
          : 0f;

      float markerX = rect.x + markerT * rect.width;

      EditorGUI.DrawRect(
          new Rect(markerX - 1f, rect.y - 1f, 2f, rect.height + 2f),
          Color.white
      );
    }

    private static float SnapValue(float value, float min, float max, float snap)
    {
      if (snap <= 0f)
      {
        return Mathf.Clamp(value, min, max);
      }

      float snapped = min + Mathf.Round((value - min) / snap) * snap;
      return Mathf.Clamp(snapped, min, max);
    }

    private static Color KelvinToColor(float kelvin)
    {
      kelvin = Mathf.Clamp(kelvin, 1000f, 40000f);
      return Mathf.CorrelatedColorTemperatureToRGB(kelvin);
    }

    private static void HandleGradientInput(
      Rect rect,
      int controlId,
      ref float value,
      float min,
      float max
    )
    {
      Event currentEvent = Event.current;

      if (
        currentEvent.type == EventType.MouseDown &&
        currentEvent.button == 0 &&
        rect.Contains(currentEvent.mousePosition)
      )
      {
        GUIUtility.hotControl = controlId;
        value = ValueAtPosition(rect, currentEvent.mousePosition.x, min, max);
        currentEvent.Use();
      }
      else if (
        currentEvent.type == EventType.MouseDrag &&
        GUIUtility.hotControl == controlId
      )
      {
        value = ValueAtPosition(rect, currentEvent.mousePosition.x, min, max);
        currentEvent.Use();
      }
      else if (
        currentEvent.type == EventType.MouseUp &&
        GUIUtility.hotControl == controlId
      )
      {
        GUIUtility.hotControl = 0;
        currentEvent.Use();
      }
    }

    private static float ValueAtPosition(
      Rect rect,
      float mouseX,
      float min,
      float max
    )
    {
      float t = rect.width > 0f
          ? Mathf.Clamp01((mouseX - rect.x) / rect.width)
          : 0f;

      return Mathf.Lerp(min, max, t);
    }
  }
}
