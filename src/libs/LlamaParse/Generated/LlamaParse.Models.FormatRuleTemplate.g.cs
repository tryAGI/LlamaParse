
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A field whose every value is a valid named format, or matches a pattern.
    /// </summary>
    public sealed partial class FormatRuleTemplate
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"format"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "format";

        /// <summary>
        /// The field to check. In a list, every item's value.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Field { get; set; }

        /// <summary>
        /// An identifier checked by structure and check digit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("named_format")]
        public global::LlamaParse.FormatRuleTemplateNamedFormat? NamedFormat { get; set; }

        /// <summary>
        /// A regular expression each whole value must match.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pattern")]
        public string? Pattern { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FormatRuleTemplate" /> class.
        /// </summary>
        /// <param name="field">
        /// The field to check. In a list, every item's value.
        /// </param>
        /// <param name="namedFormat">
        /// An identifier checked by structure and check digit.
        /// </param>
        /// <param name="pattern">
        /// A regular expression each whole value must match.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FormatRuleTemplate(
            string field,
            global::LlamaParse.FormatRuleTemplateNamedFormat? namedFormat,
            string? pattern,
            string type = "format")
        {
            this.Type = type;
            this.Field = field ?? throw new global::System.ArgumentNullException(nameof(field));
            this.NamedFormat = namedFormat;
            this.Pattern = pattern;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FormatRuleTemplate" /> class.
        /// </summary>
        public FormatRuleTemplate()
        {
        }

        /// <summary>
        /// Creates a new <see cref="FormatRuleTemplate"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static FormatRuleTemplate FromField(string field)
        {
            return new FormatRuleTemplate
            {
                Field = field,
            };
        }

    }
}