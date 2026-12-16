
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum ValidationRuleTemplateVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Format,
        /// <summary>
        ///
        /// </summary>
        RequiredWhen,
        /// <summary>
        ///
        /// </summary>
        Sum,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ValidationRuleTemplateVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ValidationRuleTemplateVariant1DiscriminatorType value)
        {
            return value switch
            {
                ValidationRuleTemplateVariant1DiscriminatorType.Format => "format",
                ValidationRuleTemplateVariant1DiscriminatorType.RequiredWhen => "required_when",
                ValidationRuleTemplateVariant1DiscriminatorType.Sum => "sum",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ValidationRuleTemplateVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "format" => ValidationRuleTemplateVariant1DiscriminatorType.Format,
                "required_when" => ValidationRuleTemplateVariant1DiscriminatorType.RequiredWhen,
                "sum" => ValidationRuleTemplateVariant1DiscriminatorType.Sum,
                _ => null,
            };
        }
    }
}