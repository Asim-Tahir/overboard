using System;
using System.Globalization;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ShowIfAttribute))]
public sealed class ShowIfDrawer : PropertyDrawer
{
  public override void OnGUI(
    Rect position,
    SerializedProperty property,
    GUIContent label
  )
  {
    if (ShouldShow(property))
    {
      EditorGUI.PropertyField(
        position,
        property,
        label,
        includeChildren: true
      );
    }
  }

  public override float GetPropertyHeight(
    SerializedProperty property,
    GUIContent label
  )
  {
    return ShouldShow(property)
        ? EditorGUI.GetPropertyHeight(property, label, includeChildren: true)
        : 0f;
  }

  private bool ShouldShow(SerializedProperty property)
  {
    var showIf = (ShowIfAttribute)attribute;
    SerializedProperty condition = property.serializedObject.FindProperty(showIf.ConditionField);

    if (condition == null)
      return false;

    string expected = showIf.ExpectedValue;

    switch (condition.propertyType)
    {
      case SerializedPropertyType.Boolean:
        return bool.TryParse(expected, out bool boolValue) && condition.boolValue == boolValue;

      case SerializedPropertyType.Integer:
        return long.TryParse(
                expected,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out long integerValue
              ) &&
              condition.longValue == integerValue;

      case SerializedPropertyType.Float:
        return double.TryParse(
                expected,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double floatValue
            ) &&
            condition.doubleValue == floatValue;

      case SerializedPropertyType.String:
        return condition.stringValue == expected;

      case SerializedPropertyType.Enum:
        int enumIndex = Array.IndexOf(condition.enumNames, expected);

        return enumIndex >= 0 && condition.enumValueIndex == enumIndex;

      default:
        return false;
    }
  }
}
