
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum ConfigurationReferenceProductType
    {
        /// <summary>
        ///
        /// </summary>
        ClassifyV2,
        /// <summary>
        ///
        /// </summary>
        ExtractV2,
        /// <summary>
        ///
        /// </summary>
        ParseV2,
        /// <summary>
        ///
        /// </summary>
        SplitV1,
        /// <summary>
        ///
        /// </summary>
        SpreadsheetV1,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConfigurationReferenceProductTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConfigurationReferenceProductType value)
        {
            return value switch
            {
                ConfigurationReferenceProductType.ClassifyV2 => "classify_v2",
                ConfigurationReferenceProductType.ExtractV2 => "extract_v2",
                ConfigurationReferenceProductType.ParseV2 => "parse_v2",
                ConfigurationReferenceProductType.SplitV1 => "split_v1",
                ConfigurationReferenceProductType.SpreadsheetV1 => "spreadsheet_v1",
                ConfigurationReferenceProductType.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConfigurationReferenceProductType? ToEnum(string value)
        {
            return value switch
            {
                "classify_v2" => ConfigurationReferenceProductType.ClassifyV2,
                "extract_v2" => ConfigurationReferenceProductType.ExtractV2,
                "parse_v2" => ConfigurationReferenceProductType.ParseV2,
                "split_v1" => ConfigurationReferenceProductType.SplitV1,
                "spreadsheet_v1" => ConfigurationReferenceProductType.SpreadsheetV1,
                "unknown" => ConfigurationReferenceProductType.Unknown,
                _ => null,
            };
        }
    }
}