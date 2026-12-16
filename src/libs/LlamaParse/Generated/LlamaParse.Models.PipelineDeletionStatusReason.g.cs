
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum PipelineDeletionStatusReason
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
    public static class PipelineDeletionStatusReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PipelineDeletionStatusReason value)
        {
            return value switch
            {
                PipelineDeletionStatusReason.StoreAccess => "STORE_ACCESS",
                PipelineDeletionStatusReason.StoreConnection => "STORE_CONNECTION",
                PipelineDeletionStatusReason.Unknown => "UNKNOWN",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PipelineDeletionStatusReason? ToEnum(string value)
        {
            return value switch
            {
                "STORE_ACCESS" => PipelineDeletionStatusReason.StoreAccess,
                "STORE_CONNECTION" => PipelineDeletionStatusReason.StoreConnection,
                "UNKNOWN" => PipelineDeletionStatusReason.Unknown,
                _ => null,
            };
        }
    }
}