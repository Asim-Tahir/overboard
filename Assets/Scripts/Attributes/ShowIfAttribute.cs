using System;
using System.Globalization;
using UnityEngine;

public sealed class ShowIfAttribute : PropertyAttribute
{
  public readonly string ConditionField;
  public readonly string ExpectedValue;

  public ShowIfAttribute(string conditionField, bool expectedValue = true)
  {
    ConditionField = conditionField;
    ExpectedValue = expectedValue ? "true" : "false";
  }

  public ShowIfAttribute(string conditionField, string expectedValue)
  {
    ConditionField = conditionField;
    ExpectedValue = expectedValue;
  }

  public ShowIfAttribute(string conditionField, int expectedValue)
  {
    ConditionField = conditionField;
    ExpectedValue = expectedValue.ToString(CultureInfo.InvariantCulture);
  }

  public ShowIfAttribute(string conditionField, float expectedValue)
  {
    ConditionField = conditionField;
    ExpectedValue = expectedValue.ToString(CultureInfo.InvariantCulture);
  }

  public ShowIfAttribute(string conditionField, Enum expectedValue)
  {
    ConditionField = conditionField;
    ExpectedValue = expectedValue.ToString();
  }
}
