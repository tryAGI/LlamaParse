
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum PipelineDeletionStatusV1Reason
    {
        /// <summary>
        ///
        /// </summary>
        StoreAccess,
        /// <summary>
        ///
        /// </summary>
        StoreConnection,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PipelineDeletionStatusV1ReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PipelineDeletionStatusV1Reason value)
        {
            return value switch
            {
                PipelineDeletionStatusV1Reason.StoreAccess => "STORE_ACCESS",
                PipelineDeletionStatusV1Reason.StoreConnection => "STORE_CONNECTION",
                PipelineDeletionStatusV1Reason.Unknown => "UNKNOWN",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PipelineDeletionStatusV1Reason? ToEnum(string value)
        {
            return value switch
            {
                "STORE_ACCESS" => PipelineDeletionStatusV1Reason.StoreAccess,
                "STORE_CONNECTION" => PipelineDeletionStatusV1Reason.StoreConnection,
                "UNKNOWN" => PipelineDeletionStatusV1Reason.Unknown,
                _ => null,
            };
        }
    }
}