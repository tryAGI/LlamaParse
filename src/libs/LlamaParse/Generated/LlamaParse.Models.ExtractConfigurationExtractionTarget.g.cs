
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Deprecated. Define repeating items as an array in data_schema instead of using per_page or per_table_row.<br/>
    /// Default Value: per_doc
    /// </summary>
    public enum ExtractConfigurationExtractionTarget
    {
        /// <summary>
        ///
        /// </summary>
        PerDoc,
        /// <summary>
        ///
        /// </summary>
        PerPage,
        /// <summary>
        ///
        /// </summary>
        PerTableRow,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ExtractConfigurationExtractionTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ExtractConfigurationExtractionTarget value)
        {
            return value switch
            {
                ExtractConfigurationExtractionTarget.PerDoc => "per_doc",
                ExtractConfigurationExtractionTarget.PerPage => "per_page",
                ExtractConfigurationExtractionTarget.PerTableRow => "per_table_row",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ExtractConfigurationExtractionTarget? ToEnum(string value)
        {
            return value switch
            {
                "per_doc" => ExtractConfigurationExtractionTarget.PerDoc,
                "per_page" => ExtractConfigurationExtractionTarget.PerPage,
                "per_table_row" => ExtractConfigurationExtractionTarget.PerTableRow,
                _ => null,
            };
        }
    }
}