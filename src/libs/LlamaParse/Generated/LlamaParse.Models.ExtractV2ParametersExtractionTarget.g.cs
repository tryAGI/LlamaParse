
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Deprecated. Define repeating items as an array in data_schema instead of using per_page or per_table_row.<br/>
    /// Default Value: per_doc
    /// </summary>
    public enum ExtractV2ParametersExtractionTarget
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
    public static class ExtractV2ParametersExtractionTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ExtractV2ParametersExtractionTarget value)
        {
            return value switch
            {
                ExtractV2ParametersExtractionTarget.PerDoc => "per_doc",
                ExtractV2ParametersExtractionTarget.PerPage => "per_page",
                ExtractV2ParametersExtractionTarget.PerTableRow => "per_table_row",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ExtractV2ParametersExtractionTarget? ToEnum(string value)
        {
            return value switch
            {
                "per_doc" => ExtractV2ParametersExtractionTarget.PerDoc,
                "per_page" => ExtractV2ParametersExtractionTarget.PerPage,
                "per_table_row" => ExtractV2ParametersExtractionTarget.PerTableRow,
                _ => null,
            };
        }
    }
}