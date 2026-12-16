
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// One rule's result on a job.
    /// </summary>
    public sealed partial class ValidationRuleResult
    {
        /// <summary>
        /// The rule's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// pass, fail, or skipped. A rule is skipped when its code says it can't decide, or when the code fails or runs out of time; message says why.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outcome")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Outcome { get; set; }

        /// <summary>
        /// Fields the rule read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Fields { get; set; }

        /// <summary>
        /// What failed or why the rule was skipped, quoting the values it read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// The first failures the rule found.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failures")]
        public global::System.Collections.Generic.IList<global::LlamaParse.ValidationFailure>? Failures { get; set; }

        /// <summary>
        /// How many failures the rule found, including any failures leaves out.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failure_count")]
        public int? FailureCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationRuleResult" /> class.
        /// </summary>
        /// <param name="name">
        /// The rule's name.
        /// </param>
        /// <param name="outcome">
        /// pass, fail, or skipped. A rule is skipped when its code says it can't decide, or when the code fails or runs out of time; message says why.
        /// </param>
        /// <param name="fields">
        /// Fields the rule read.
        /// </param>
        /// <param name="message">
        /// What failed or why the rule was skipped, quoting the values it read.
        /// </param>
        /// <param name="failures">
        /// The first failures the rule found.
        /// </param>
        /// <param name="failureCount">
        /// How many failures the rule found, including any failures leaves out.<br/>
        /// Default Value: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ValidationRuleResult(
            string name,
            string outcome,
            global::System.Collections.Generic.IList<string> fields,
            string? message,
            global::System.Collections.Generic.IList<global::LlamaParse.ValidationFailure>? failures,
            int? failureCount)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Outcome = outcome ?? throw new global::System.ArgumentNullException(nameof(outcome));
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
            this.Message = message;
            this.Failures = failures;
            this.FailureCount = failureCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationRuleResult" /> class.
        /// </summary>
        public ValidationRuleResult()
        {
        }

    }
}