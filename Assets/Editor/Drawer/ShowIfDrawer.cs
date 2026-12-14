using System;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEngine;

using Overboard.Attributes;

namespace Overboard.Editor.Drawer
{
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
      var showIfAttr = (ShowIfAttribute)attribute;
      var condition = property.serializedObject.FindProperty(showIfAttr.ConditionField);

      if (condition == null)
        return false;

      var expectedValues = showIfAttr.ExpectedValues.ToList();
      bool isSingleExpected = expectedValues.Count == 1;

      switch (condition.propertyType)
      {
        case SerializedPropertyType.Boolean:
          if (isSingleExpected)
          {
            return bool.TryParse(expectedValues[0], out bool boolValue) && condition.boolValue == boolValue;
          }

          return expectedValues.Any(
            expected => bool.TryParse(expected, out bool boolValue) &&
            condition.boolValue == boolValue
          );

        case SerializedPropertyType.Integer:
          if (isSingleExpected)
          {
            return long.TryParse(
                expectedValues[0],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out long integerValue
              ) &&
              condition.longValue == integerValue;
          }

          return expectedValues.Any(
            expected => long.TryParse(
              expected,
              NumberStyles.Integer,
              CultureInfo.InvariantCulture,
              out long integerValue
            ) &&
            condition.longValue == integerValue
          );

        case SerializedPropertyType.Float:
          if (isSingleExpected)
          {
            return double.TryParse(
                expectedValues[0],
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double floatValue
              ) &&
              condition.doubleValue == floatValue;
          }

          return expectedValues.Any(
            expected => double.TryParse(
              expected,
              NumberStyles.Float,
              CultureInfo.InvariantCulture,
              out double floatValue
            ) &&
            condition.doubleValue == floatValue
          );

        case SerializedPropertyType.String:
          if (isSingleExpected)
          {
            return condition.stringValue == expectedValues[0];
          }

          return expectedValues.Any(expected => condition.stringValue == expected);

        case SerializedPropertyType.Enum:
          if (isSingleExpected)
          {
            int enumIndex = Array.IndexOf(condition.enumNames, expectedValues[0]);
            return enumIndex >= 0 && condition.enumValueIndex == enumIndex;
          }

          return expectedValues.Any(
            expected =>
            {
              int enumIndex = Array.IndexOf(condition.enumNames, expected);
              return enumIndex >= 0 && condition.enumValueIndex == enumIndex;
            }
          );

        default:
          return false;
      }
    }
  }
}
