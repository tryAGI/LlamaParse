
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Options for fast tier parsing (rule-based, no AI).<br/>
    /// Fast tier uses deterministic algorithms for text extraction without AI enhancement.<br/>
    /// It's the fastest and most cost-effective option, best suited for simple documents<br/>
    /// with standard layouts.
    /// </summary>
    public sealed partial class LlamaParseFastOptions
    {
        /// <summary>
        /// Keep curly quotes, dashes and minus signs from the PDF text layer instead of ASCII forms.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preserve_typographic_punctuation")]
        public bool? PreserveTypographicPunctuation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseFastOptions" /> class.
        /// </summary>
        /// <param name="preserveTypographicPunctuation">
        /// Keep curly quotes, dashes and minus signs from the PDF text layer instead of ASCII forms.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LlamaParseFastOptions(
            bool? preserveTypographicPunctuation)
        {
            this.PreserveTypographicPunctuation = preserveTypographicPunctuation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseFastOptions" /> class.
        /// </summary>
        public LlamaParseFastOptions()
        {
        }

    }
}