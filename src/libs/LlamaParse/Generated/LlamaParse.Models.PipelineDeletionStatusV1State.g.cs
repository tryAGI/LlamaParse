
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Deletion is in progress, retrying automatically, or blocked.
    /// </summary>
    public enum PipelineDeletionStatusV1State
    {
        /// <summary>
        ///
        /// </summary>
        Deleting,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Retrying,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PipelineDeletionStatusV1StateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PipelineDeletionStatusV1State value)
        {
            return value switch
            {
                PipelineDeletionStatusV1State.Deleting => "DELETING",
                PipelineDeletionStatusV1State.Failed => "FAILED",
                PipelineDeletionStatusV1State.Retrying => "RETRYING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PipelineDeletionStatusV1State? ToEnum(string value)
        {
            return value switch
            {
                "DELETING" => PipelineDeletionStatusV1State.Deleting,
                "FAILED" => PipelineDeletionStatusV1State.Failed,
                "RETRYING" => PipelineDeletionStatusV1State.Retrying,
                _ => null,
            };
        }
    }
}