
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// How far along the job must be for the request to answer.<br/>
    /// Default Value: terminal
    /// </summary>
    public enum GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition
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
    public static class GetParseJobCompletionApiV2ParseJobIdCompletionGetConditionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition value)
        {
            return value switch
            {
                GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition.Running => "running",
                GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition.Terminal => "terminal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition? ToEnum(string value)
        {
            return value switch
            {
                "running" => GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition.Running,
                "terminal" => GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition.Terminal,
                _ => null,
            };
        }
    }
}