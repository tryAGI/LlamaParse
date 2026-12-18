
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Rule that produced the warning.
    /// </summary>
    public enum ClassifyConfigurationWarningCode
    {
        /// <summary>
        ///
        /// </summary>
        CatchAllRule,
        /// <summary>
        ///
        /// </summary>
        NearDuplicateDescription,
        /// <summary>
        ///
        /// </summary>
        NearDuplicateType,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ClassifyConfigurationWarningCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClassifyConfigurationWarningCode value)
        {
            return value switch
            {
                ClassifyConfigurationWarningCode.CatchAllRule => "catch_all_rule",
                ClassifyConfigurationWarningCode.NearDuplicateDescription => "near_duplicate_description",
                ClassifyConfigurationWarningCode.NearDuplicateType => "near_duplicate_type",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClassifyConfigurationWarningCode? ToEnum(string value)
        {
            return value switch
            {
                "catch_all_rule" => ClassifyConfigurationWarningCode.CatchAllRule,
                "near_duplicate_description" => ClassifyConfigurationWarningCode.NearDuplicateDescription,
                "near_duplicate_type" => ClassifyConfigurationWarningCode.NearDuplicateType,
                _ => null,
            };
        }
    }
}