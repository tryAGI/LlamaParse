
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Values that add up to a total: line items to an invoice total, or a subtotal and tax.
    /// </summary>
    public sealed partial class SumRuleTemplate
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"sum"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "sum";

        /// <summary>
        /// Fields to add up. A field in a list, such as /items/*/amount, adds every item.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("addends")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Addends { get; set; }

        /// <summary>
        /// The field they add up to: one value, outside any list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Total { get; set; }

        /// <summary>
        /// How far the sum may be from the total, such as 0.01 for a cent.<br/>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tolerance")]
        public double? Tolerance { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SumRuleTemplate" /> class.
        /// </summary>
        /// <param name="addends">
        /// Fields to add up. A field in a list, such as /items/*/amount, adds every item.
        /// </param>
        /// <param name="total">
        /// The field they add up to: one value, outside any list.
        /// </param>
        /// <param name="tolerance">
        /// How far the sum may be from the total, such as 0.01 for a cent.<br/>
        /// Default Value: 0
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SumRuleTemplate(
            global::System.Collections.Generic.IList<string> addends,
            string total,
            double? tolerance,
            string type = "sum")
        {
            this.Type = type;
            this.Addends = addends ?? throw new global::System.ArgumentNullException(nameof(addends));
            this.Total = total ?? throw new global::System.ArgumentNullException(nameof(total));
            this.Tolerance = tolerance;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SumRuleTemplate" /> class.
        /// </summary>
        public SumRuleTemplate()
        {
        }

    }
}