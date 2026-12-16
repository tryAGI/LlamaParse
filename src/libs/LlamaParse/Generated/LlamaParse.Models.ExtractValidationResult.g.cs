
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The job's validation rule results, in the order the rules are saved.
    /// </summary>
    public sealed partial class ExtractValidationResult
    {
        /// <summary>
        /// failed when a rule fails; incomplete when none fails but one was skipped, so nothing confirmed it; otherwise passed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Status { get; set; }

        /// <summary>
        /// Names the rules that ran by their content. The same rules give the same version, and any change to them, a reorder included, gives a new one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RulesVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LlamaParse.ValidationRuleResult> Rules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractValidationResult" /> class.
        /// </summary>
        /// <param name="status">
        /// failed when a rule fails; incomplete when none fails but one was skipped, so nothing confirmed it; otherwise passed.
        /// </param>
        /// <param name="rulesVersion">
        /// Names the rules that ran by their content. The same rules give the same version, and any change to them, a reorder included, gives a new one.
        /// </param>
        /// <param name="rules"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExtractValidationResult(
            string status,
            string rulesVersion,
            global::System.Collections.Generic.IList<global::LlamaParse.ValidationRuleResult> rules)
        {
            this.Status = status ?? throw new global::System.ArgumentNullException(nameof(status));
            this.RulesVersion = rulesVersion ?? throw new global::System.ArgumentNullException(nameof(rulesVersion));
            this.Rules = rules ?? throw new global::System.ArgumentNullException(nameof(rules));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractValidationResult" /> class.
        /// </summary>
        public ExtractValidationResult()
        {
        }

    }
}