
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// When a ``required_when`` template applies: a field compared with listed values.
    /// </summary>
    public sealed partial class RuleCondition
    {
        /// <summary>
        /// The field the condition reads.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Field { get; set; }

        /// <summary>
        /// equals and not_equals compare with values: numbers by value, text ignoring case and surrounding spaces. An empty field equals none of them. is_empty and is_not_empty take no values.<br/>
        /// Default Value: equals
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.RuleConditionOperatorJsonConverter))]
        public global::LlamaParse.RuleConditionOperator? Operator { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("values")]
        public global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, double?, bool?>>? Values { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleCondition" /> class.
        /// </summary>
        /// <param name="field">
        /// The field the condition reads.
        /// </param>
        /// <param name="operator">
        /// equals and not_equals compare with values: numbers by value, text ignoring case and surrounding spaces. An empty field equals none of them. is_empty and is_not_empty take no values.<br/>
        /// Default Value: equals
        /// </param>
        /// <param name="values"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RuleCondition(
            string field,
            global::LlamaParse.RuleConditionOperator? @operator,
            global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, double?, bool?>>? values)
        {
            this.Field = field ?? throw new global::System.ArgumentNullException(nameof(field));
            this.Operator = @operator;
            this.Values = values;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RuleCondition" /> class.
        /// </summary>
        public RuleCondition()
        {
        }

    }
}