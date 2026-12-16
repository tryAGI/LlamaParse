
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A configuration's validation rules, and whether its jobs run them.
    /// </summary>
    public sealed partial class ValidationRules
    {
        /// <summary>
        /// Whether jobs run the rules. Off keeps them saved without running them; saving still checks each against data_schema.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// The rules, in the order results list them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rules")]
        public global::System.Collections.Generic.IList<global::LlamaParse.ValidationRule>? Rules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationRules" /> class.
        /// </summary>
        /// <param name="enabled">
        /// Whether jobs run the rules. Off keeps them saved without running them; saving still checks each against data_schema.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="rules">
        /// The rules, in the order results list them.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ValidationRules(
            bool? enabled,
            global::System.Collections.Generic.IList<global::LlamaParse.ValidationRule>? rules)
        {
            this.Enabled = enabled;
            this.Rules = rules;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationRules" /> class.
        /// </summary>
        public ValidationRules()
        {
        }

    }
}