
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// How far along the job must be for the request to answer.<br/>
    /// Default Value: terminal
    /// </summary>
    public enum GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition
    {
        /// <summary>
        ///
        /// </summary>
        Processing,
        /// <summary>
        ///
        /// </summary>
        Terminal,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetConditionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition value)
        {
            return value switch
            {
                GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition.Processing => "processing",
                GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition.Terminal => "terminal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition? ToEnum(string value)
        {
            return value switch
            {
                "processing" => GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition.Processing,
                "terminal" => GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition.Terminal,
                _ => null,
            };
        }
    }
}