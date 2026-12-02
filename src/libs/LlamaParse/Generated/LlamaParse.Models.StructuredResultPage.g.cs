
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Successfully parsed page in structured items output.
    /// </summary>
    public sealed partial class StructuredResultPage
    {
        /// <summary>
        /// Page number of the document
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int PageNumber { get; set; }

        /// <summary>
        /// List of structured items on the page
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LlamaParse.ItemsItem6> Items { get; set; }

        /// <summary>
        /// Width of the page in points
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_width")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double PageWidth { get; set; }

        /// <summary>
        /// Height of the page in points
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("page_height")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double PageHeight { get; set; }

        /// <summary>
        /// Extracted revisions and comments on the page
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("revisions")]
        public global::System.Collections.Generic.IList<global::LlamaParse.Revision>? Revisions { get; set; }

        /// <summary>
        /// Quality concerns about page content outside any table (e.g. struck_text_not_marked, page_rows_not_in_output); absent when none were found
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parse_concerns")]
        public global::System.Collections.Generic.IList<global::LlamaParse.ParseConcernItem>? ParseConcerns { get; set; }

        /// <summary>
        /// Success indicator
        /// </summary>
        /// <default>true</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("success")]
        public bool Success { get; set; } = true;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StructuredResultPage" /> class.
        /// </summary>
        /// <param name="pageNumber">
        /// Page number of the document
        /// </param>
        /// <param name="items">
        /// List of structured items on the page
        /// </param>
        /// <param name="pageWidth">
        /// Width of the page in points
        /// </param>
        /// <param name="pageHeight">
        /// Height of the page in points
        /// </param>
        /// <param name="revisions">
        /// Extracted revisions and comments on the page
        /// </param>
        /// <param name="parseConcerns">
        /// Quality concerns about page content outside any table (e.g. struck_text_not_marked, page_rows_not_in_output); absent when none were found
        /// </param>
        /// <param name="success">
        /// Success indicator
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StructuredResultPage(
            int pageNumber,
            global::System.Collections.Generic.IList<global::LlamaParse.ItemsItem6> items,
            double pageWidth,
            double pageHeight,
            global::System.Collections.Generic.IList<global::LlamaParse.Revision>? revisions,
            global::System.Collections.Generic.IList<global::LlamaParse.ParseConcernItem>? parseConcerns,
            bool success = true)
        {
            this.PageNumber = pageNumber;
            this.Items = items ?? throw new global::System.ArgumentNullException(nameof(items));
            this.PageWidth = pageWidth;
            this.PageHeight = pageHeight;
            this.Revisions = revisions;
            this.ParseConcerns = parseConcerns;
            this.Success = success;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StructuredResultPage" /> class.
        /// </summary>
        public StructuredResultPage()
        {
        }

    }
}