
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// How far along the job must be for the request to answer.<br/>
    /// Default Value: terminal
    /// </summary>
    public enum GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition
    {
        /// <summary>
        ///
        /// </summary>
        Running,
        /// <summary>
        ///
        /// </summary>
        Terminal,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetExtractJobCompletionApiV2ExtractJobIdCompletionGetConditionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition value)
        {
            return value switch
            {
                GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition.Running => "running",
                GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition.Terminal => "terminal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition? ToEnum(string value)
        {
            return value switch
            {
                "running" => GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition.Running,
                "terminal" => GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition.Terminal,
                _ => null,
            };
        }
    }
}