using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Overboard.Attributes
{
  public sealed class ShowIfAttribute : PropertyAttribute
  {
    public readonly string ConditionField;
    public readonly string[] ExpectedValues;

    public ShowIfAttribute(string conditionField, bool expectedValue = true)
      : this(conditionField, expectedValue ? "true" : "false")
    {
    }

    public ShowIfAttribute(string conditionField, string expectedValue)
    {
      ConditionField = conditionField;
      ExpectedValues = new string[] { expectedValue };
    }

    public ShowIfAttribute(string conditionField, int expectedValue)
      : this(conditionField, expectedValue.ToString(CultureInfo.InvariantCulture))
    {
    }

    public ShowIfAttribute(string conditionField, float expectedValue)
      : this(conditionField, expectedValue.ToString(CultureInfo.InvariantCulture))
    {
    }

    public ShowIfAttribute(string conditionField, string[] expectedValues)
    {
      ConditionField = conditionField;
      ExpectedValues = expectedValues;
    }

    public ShowIfAttribute(string conditionField, IEnumerable<bool> expectedValues)
      : this(conditionField, expectedValues.Select(expectedValue => expectedValue ? "true" : "false").ToArray())
    {
    }

    public ShowIfAttribute(string conditionField, IEnumerable<int> expectedValues)
      : this(conditionField, expectedValues.Select(expectedValue => expectedValue.ToString(CultureInfo.InvariantCulture)).ToArray())
    {
    }

    public ShowIfAttribute(string conditionField, IEnumerable<float> expectedValues)
      : this(conditionField, expectedValues.Select(expectedValue => expectedValue.ToString(CultureInfo.InvariantCulture)).ToArray())
    {
    }
  }
}