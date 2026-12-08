
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// How far along the job must be for the request to answer.<br/>
    /// Default Value: terminal
    /// </summary>
    public enum GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition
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
    public static class GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetConditionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition value)
        {
            return value switch
            {
                GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition.Running => "running",
                GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition.Terminal => "terminal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition? ToEnum(string value)
        {
            return value switch
            {
                "running" => GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition.Running,
                "terminal" => GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition.Terminal,
                _ => null,
            };
        }
    }
}