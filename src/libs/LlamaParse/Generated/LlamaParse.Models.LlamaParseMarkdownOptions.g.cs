
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Markdown output formatting options.
    /// </summary>
    public sealed partial class LlamaParseMarkdownOptions
    {
        /// <summary>
        /// Add link annotations to markdown output in the format [text](url). When false, only the link text is included
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotate_links")]
        public bool? AnnotateLinks { get; set; }

        /// <summary>
        /// Extract Word-style revisions and comments into structured page output
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotate_revisions")]
        public bool? AnnotateRevisions { get; set; }

        /// <summary>
        /// Detect printed gutter line numbers and return their Markdown offsets
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotate_line_numbers")]
        public bool? AnnotateLineNumbers { get; set; }

        /// <summary>
        /// Table formatting options including markdown vs HTML format and merging behavior
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tables")]
        public global::LlamaParse.LlamaParseTables? Tables { get; set; }

        /// <summary>
        /// Include Markdown image tags that reference the saved image files. The files are saved as `layout` images; get their download URLs with `expand=images_content_metadata`
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inline_images")]
        public bool? InlineImages { get; set; }

        /// <summary>
        /// Show transcribed diagrams as Markdown images with their descriptions as alt text
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("diagrams_as_images")]
        public bool? DiagramsAsImages { get; set; }

        /// <summary>
        /// Show each chart as a Markdown image of its `layout` crop, with its description as alt text
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("charts_as_images")]
        public bool? ChartsAsImages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseMarkdownOptions" /> class.
        /// </summary>
        /// <param name="annotateLinks">
        /// Add link annotations to markdown output in the format [text](url). When false, only the link text is included
        /// </param>
        /// <param name="annotateRevisions">
        /// Extract Word-style revisions and comments into structured page output
        /// </param>
        /// <param name="annotateLineNumbers">
        /// Detect printed gutter line numbers and return their Markdown offsets
        /// </param>
        /// <param name="tables">
        /// Table formatting options including markdown vs HTML format and merging behavior
        /// </param>
        /// <param name="inlineImages">
        /// Include Markdown image tags that reference the saved image files. The files are saved as `layout` images; get their download URLs with `expand=images_content_metadata`
        /// </param>
        /// <param name="diagramsAsImages">
        /// Show transcribed diagrams as Markdown images with their descriptions as alt text
        /// </param>
        /// <param name="chartsAsImages">
        /// Show each chart as a Markdown image of its `layout` crop, with its description as alt text
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LlamaParseMarkdownOptions(
            bool? annotateLinks,
            bool? annotateRevisions,
            bool? annotateLineNumbers,
            global::LlamaParse.LlamaParseTables? tables,
            bool? inlineImages,
            bool? diagramsAsImages,
            bool? chartsAsImages)
        {
            this.AnnotateLinks = annotateLinks;
            this.AnnotateRevisions = annotateRevisions;
            this.AnnotateLineNumbers = annotateLineNumbers;
            this.Tables = tables;
            this.InlineImages = inlineImages;
            this.DiagramsAsImages = diagramsAsImages;
            this.ChartsAsImages = chartsAsImages;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseMarkdownOptions" /> class.
        /// </summary>
        public LlamaParseMarkdownOptions()
        {
        }

    }
}