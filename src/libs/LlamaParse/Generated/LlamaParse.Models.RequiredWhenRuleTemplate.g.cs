
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A field that must have a value wherever a condition holds.
    /// </summary>
    public sealed partial class RequiredWhenRuleTemplate
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"required_when"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "required_when";

        /// <summary>
        /// The field that must have a value. In a list, every item's value is checked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Field { get; set; }

        /// <summary>
        /// When a ``required_when`` template applies: a field compared with listed values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("when")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.RuleCondition When { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RequiredWhenRuleTemplate" /> class.
        /// </summary>
        /// <param name="field">
        /// The field that must have a value. In a list, every item's value is checked.
        /// </param>
        /// <param name="when">
        /// When a ``required_when`` template applies: a field compared with listed values.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RequiredWhenRuleTemplate(
            string field,
            global::LlamaParse.RuleCondition when,
            string type = "required_when")
        {
            this.Type = type;
            this.Field = field ?? throw new global::System.ArgumentNullException(nameof(field));
            this.When = when ?? throw new global::System.ArgumentNullException(nameof(when));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RequiredWhenRuleTemplate" /> class.
        /// </summary>
        public RequiredWhenRuleTemplate()
        {
        }

    }
}