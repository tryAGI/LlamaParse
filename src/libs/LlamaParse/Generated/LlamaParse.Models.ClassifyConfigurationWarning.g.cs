
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Advisory finding about classify rules; the job still runs.
    /// </summary>
    public sealed partial class ClassifyConfigurationWarning
    {
        /// <summary>
        /// Rule that produced the warning.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.ClassifyConfigurationWarningCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.ClassifyConfigurationWarningCode Code { get; set; }

        /// <summary>
        /// What is ambiguous and how to fix it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Types of the classify rules the warning concerns.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rule_types")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> RuleTypes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassifyConfigurationWarning" /> class.
        /// </summary>
        /// <param name="code">
        /// Rule that produced the warning.
        /// </param>
        /// <param name="message">
        /// What is ambiguous and how to fix it.
        /// </param>
        /// <param name="ruleTypes">
        /// Types of the classify rules the warning concerns.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClassifyConfigurationWarning(
            global::LlamaParse.ClassifyConfigurationWarningCode code,
            string message,
            global::System.Collections.Generic.IList<string> ruleTypes)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.RuleTypes = ruleTypes ?? throw new global::System.ArgumentNullException(nameof(ruleTypes));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassifyConfigurationWarning" /> class.
        /// </summary>
        public ClassifyConfigurationWarning()
        {
        }

    }
}