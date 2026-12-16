
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Deletion is in progress, retrying automatically, or blocked.
    /// </summary>
    public enum PipelineDeletionStatusState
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
    public static class PipelineDeletionStatusStateExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PipelineDeletionStatusState value)
        {
            return value switch
            {
                PipelineDeletionStatusState.Deleting => "DELETING",
                PipelineDeletionStatusState.Failed => "FAILED",
                PipelineDeletionStatusState.Retrying => "RETRYING",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PipelineDeletionStatusState? ToEnum(string value)
        {
            return value switch
            {
                "DELETING" => PipelineDeletionStatusState.Deleting,
                "FAILED" => PipelineDeletionStatusState.Failed,
                "RETRYING" => PipelineDeletionStatusState.Retrying,
                _ => null,
            };
        }
    }
}