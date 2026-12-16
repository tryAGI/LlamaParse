
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A rule in the customer's words, and the code that checks it.<br/>
    /// A rule that fails or is skipped leaves the job's validation failed or incomplete, and under<br/>
    /// a review policy that flags on rules, flags the fields it reads.
    /// </summary>
    public sealed partial class ValidationRule
    {
        /// <summary>
        /// Name shown with the rule's result. Unique within the configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// What the rule checks, in markdown. Compile turns it into code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// Python defining check(result), run in a sandbox after extraction with no file, network or environment access. result holds only the rule's fields. Return a list of failures, each fail(message, path) or text, and an empty list when the rule passes; return skip(reason) when it can't be checked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// Fields the code reads. Saving checks each is in the schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Fields { get; set; }

        /// <summary>
        /// The builder check the rule was made from: sum, required_when or format. Saving a new or edited rule that has one replaces its instructions, code and fields with what the template renders; render returns them ahead of a save. A rule saved back unchanged keeps its code.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        public global::LlamaParse.TemplateVariant1? Template { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationRule" /> class.
        /// </summary>
        /// <param name="name">
        /// Name shown with the rule's result. Unique within the configuration.
        /// </param>
        /// <param name="instructions">
        /// What the rule checks, in markdown. Compile turns it into code.
        /// </param>
        /// <param name="code">
        /// Python defining check(result), run in a sandbox after extraction with no file, network or environment access. result holds only the rule's fields. Return a list of failures, each fail(message, path) or text, and an empty list when the rule passes; return skip(reason) when it can't be checked.
        /// </param>
        /// <param name="fields">
        /// Fields the code reads. Saving checks each is in the schema.
        /// </param>
        /// <param name="template">
        /// The builder check the rule was made from: sum, required_when or format. Saving a new or edited rule that has one replaces its instructions, code and fields with what the template renders; render returns them ahead of a save. A rule saved back unchanged keeps its code.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ValidationRule(
            string name,
            string instructions,
            string code,
            global::System.Collections.Generic.IList<string> fields,
            global::LlamaParse.TemplateVariant1? template)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Fields = fields ?? throw new global::System.ArgumentNullException(nameof(fields));
            this.Template = template;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationRule" /> class.
        /// </summary>
        public ValidationRule()
        {
        }

    }
}