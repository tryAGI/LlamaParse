
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// equals and not_equals compare with values: numbers by value, text ignoring case and surrounding spaces. An empty field equals none of them. is_empty and is_not_empty take no values.<br/>
    /// Default Value: equals
    /// </summary>
    public enum RuleConditionOperator
    {
        /// <summary>
        /// numbers by value, text ignoring case and surrounding spaces. An empty field equals none of them. is_empty and is_not_empty take no values.
        /// </summary>
        Equals,
        /// <summary>
        /// numbers by value, text ignoring case and surrounding spaces. An empty field equals none of them. is_empty and is_not_empty take no values.
        /// </summary>
        IsEmpty,
        /// <summary>
        /// numbers by value, text ignoring case and surrounding spaces. An empty field equals none of them. is_empty and is_not_empty take no values.
        /// </summary>
        IsNotEmpty,
        /// <summary>
        /// numbers by value, text ignoring case and surrounding spaces. An empty field equals none of them. is_empty and is_not_empty take no values.
        /// </summary>
        NotEquals,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RuleConditionOperatorExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RuleConditionOperator value)
        {
            return value switch
            {
                RuleConditionOperator.Equals => "equals",
                RuleConditionOperator.IsEmpty => "is_empty",
                RuleConditionOperator.IsNotEmpty => "is_not_empty",
                RuleConditionOperator.NotEquals => "not_equals",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RuleConditionOperator? ToEnum(string value)
        {
            return value switch
            {
                "equals" => RuleConditionOperator.Equals,
                "is_empty" => RuleConditionOperator.IsEmpty,
                "is_not_empty" => RuleConditionOperator.IsNotEmpty,
                "not_equals" => RuleConditionOperator.NotEquals,
                _ => null,
            };
        }
    }
}