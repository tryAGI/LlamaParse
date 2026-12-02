
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Output formatting and content extraction options.<br/>
    /// Controls how parsed content is formatted and what additional data is extracted.
    /// </summary>
    public sealed partial class LlamaParseOutputOptions
    {
        /// <summary>
        /// Markdown formatting options including table styles and link annotations
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("markdown")]
        public global::LlamaParse.LlamaParseMarkdownOptions? Markdown { get; set; }

        /// <summary>
        /// Spatial text output options for preserving document layout structure
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spatial_text")]
        public global::LlamaParse.LlamaParseSpatialTextOptions? SpatialText { get; set; }

        /// <summary>
        /// Options for exporting tables as XLSX spreadsheets
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tables_as_spreadsheet")]
        public global::LlamaParse.LlamaParseTablesAsSpreadsheetOptions? TablesAsSpreadsheet { get; set; }

        /// <summary>
        /// Extract the printed page number as it appears in the document (e.g., 'Page 5 of 10', 'v', 'A-3'). Useful for referencing original page numbers
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extract_printed_page_number")]
        public bool? ExtractPrintedPageNumber { get; set; }

        /// <summary>
        /// What to do with watermark text stamped across the page (e.g., 'CONFIDENTIAL', 'DRAFT'): 'move_to_end' (default) keeps it as the last block of the page's markdown, 'move_to_start' as the first block, and 'remove' drops it. The text output follows the same choice where the watermark is a line of its own in the PDF text layer. In every mode the detected text is reported in the page's `watermark` metadata. Requires version 2026-09-28 or later on the cost_effective, agentic, and agentic_plus tiers; ignored otherwise
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("watermark_handling")]
        public global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling? WatermarkHandling { get; set; }

        /// <summary>
        /// Image categories to save: 'screenshot' (full page renders), 'embedded' (images found within the document), 'layout' (cropped figures and diagrams). Defaults to saving 'layout' when the output links to cropped images; pass [] to save none
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("images_to_save")]
        public global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item>? ImagesToSave { get; set; }

        /// <summary>
        /// Optional additional output artifacts to save alongside the primary parse output. Each value opts in to generating and persisting one extra file; the empty list (default) saves none. The three accepted values are: 'stripped_md' — per-page markdown stripped of formatting (links, bold/italic, images, HTML), saved as JSON for full-text-search indexing; fetch via `expand=stripped_markdown_content_metadata`. 'concatenated_stripped_txt' — all stripped pages concatenated into a single plain-text file with `\n\n---\n\n` between pages, useful for feeding the document into search or embedding pipelines as one blob; fetch via `expand=concatenated_stripped_markdown_content_metadata`. 'word_bbox' — raw word-level bounding boxes (one JSON object per word, with page number and x/y/w/h coordinates) saved as JSONL, useful for highlighting or grounding extracted answers back to the source document; fetch via `expand=raw_words_content_metadata`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("additional_outputs")]
        public global::System.Collections.Generic.IList<string>? AdditionalOutputs { get; set; }

        /// <summary>
        /// Bounding-box granularity levels to compute for the parse. 'word' computes one bounding box per detected word; 'line' computes one per text line; 'cell' computes one per table cell; 'char' adds one box per character inside each grounded word (`chars` on each word), available on the `agentic_plus` tier only. Multiple levels can be requested. Empty list (default) disables granular bboxes — only item-level layout boxes are returned on the result. When set, the computed boxes are not inlined on the result items; they are written to a separate `grounded_items` sidecar (JSONL, one row per page) and exposed as `result_content_metadata.grounded_items` (a presigned download URL) on the parse result. Each row matches the `GroundedJsonItem` shape.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("granular_bboxes")]
        public global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseOutputOptionsGranularBboxe>? GranularBboxes { get; set; }

        /// <summary>
        /// Save a PDF copy of the parsed document, retrievable via `expand=output_pdf_content_metadata`. Not produced for spreadsheet, plain-text, or audio inputs
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("save_output_pdf")]
        public bool? SaveOutputPdf { get; set; }

        /// <summary>
        /// Most rows in one table of a sheet, its repeated header row included. A longer sheet comes back split across consecutive pages, each starting with the sheet's first row as its header. Applies to spreadsheet inputs (CSV, TSV, XLSX)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_rows_per_table")]
        public int? MaxRowsPerTable { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseOutputOptions" /> class.
        /// </summary>
        /// <param name="markdown">
        /// Markdown formatting options including table styles and link annotations
        /// </param>
        /// <param name="spatialText">
        /// Spatial text output options for preserving document layout structure
        /// </param>
        /// <param name="tablesAsSpreadsheet">
        /// Options for exporting tables as XLSX spreadsheets
        /// </param>
        /// <param name="extractPrintedPageNumber">
        /// Extract the printed page number as it appears in the document (e.g., 'Page 5 of 10', 'v', 'A-3'). Useful for referencing original page numbers
        /// </param>
        /// <param name="watermarkHandling">
        /// What to do with watermark text stamped across the page (e.g., 'CONFIDENTIAL', 'DRAFT'): 'move_to_end' (default) keeps it as the last block of the page's markdown, 'move_to_start' as the first block, and 'remove' drops it. The text output follows the same choice where the watermark is a line of its own in the PDF text layer. In every mode the detected text is reported in the page's `watermark` metadata. Requires version 2026-09-28 or later on the cost_effective, agentic, and agentic_plus tiers; ignored otherwise
        /// </param>
        /// <param name="imagesToSave">
        /// Image categories to save: 'screenshot' (full page renders), 'embedded' (images found within the document), 'layout' (cropped figures and diagrams). Defaults to saving 'layout' when the output links to cropped images; pass [] to save none
        /// </param>
        /// <param name="additionalOutputs">
        /// Optional additional output artifacts to save alongside the primary parse output. Each value opts in to generating and persisting one extra file; the empty list (default) saves none. The three accepted values are: 'stripped_md' — per-page markdown stripped of formatting (links, bold/italic, images, HTML), saved as JSON for full-text-search indexing; fetch via `expand=stripped_markdown_content_metadata`. 'concatenated_stripped_txt' — all stripped pages concatenated into a single plain-text file with `\n\n---\n\n` between pages, useful for feeding the document into search or embedding pipelines as one blob; fetch via `expand=concatenated_stripped_markdown_content_metadata`. 'word_bbox' — raw word-level bounding boxes (one JSON object per word, with page number and x/y/w/h coordinates) saved as JSONL, useful for highlighting or grounding extracted answers back to the source document; fetch via `expand=raw_words_content_metadata`.
        /// </param>
        /// <param name="granularBboxes">
        /// Bounding-box granularity levels to compute for the parse. 'word' computes one bounding box per detected word; 'line' computes one per text line; 'cell' computes one per table cell; 'char' adds one box per character inside each grounded word (`chars` on each word), available on the `agentic_plus` tier only. Multiple levels can be requested. Empty list (default) disables granular bboxes — only item-level layout boxes are returned on the result. When set, the computed boxes are not inlined on the result items; they are written to a separate `grounded_items` sidecar (JSONL, one row per page) and exposed as `result_content_metadata.grounded_items` (a presigned download URL) on the parse result. Each row matches the `GroundedJsonItem` shape.
        /// </param>
        /// <param name="saveOutputPdf">
        /// Save a PDF copy of the parsed document, retrievable via `expand=output_pdf_content_metadata`. Not produced for spreadsheet, plain-text, or audio inputs
        /// </param>
        /// <param name="maxRowsPerTable">
        /// Most rows in one table of a sheet, its repeated header row included. A longer sheet comes back split across consecutive pages, each starting with the sheet's first row as its header. Applies to spreadsheet inputs (CSV, TSV, XLSX)
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LlamaParseOutputOptions(
            global::LlamaParse.LlamaParseMarkdownOptions? markdown,
            global::LlamaParse.LlamaParseSpatialTextOptions? spatialText,
            global::LlamaParse.LlamaParseTablesAsSpreadsheetOptions? tablesAsSpreadsheet,
            bool? extractPrintedPageNumber,
            global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling? watermarkHandling,
            global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item>? imagesToSave,
            global::System.Collections.Generic.IList<string>? additionalOutputs,
            global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseOutputOptionsGranularBboxe>? granularBboxes,
            bool? saveOutputPdf,
            int? maxRowsPerTable)
        {
            this.Markdown = markdown;
            this.SpatialText = spatialText;
            this.TablesAsSpreadsheet = tablesAsSpreadsheet;
            this.ExtractPrintedPageNumber = extractPrintedPageNumber;
            this.WatermarkHandling = watermarkHandling;
            this.ImagesToSave = imagesToSave;
            this.AdditionalOutputs = additionalOutputs;
            this.GranularBboxes = granularBboxes;
            this.SaveOutputPdf = saveOutputPdf;
            this.MaxRowsPerTable = maxRowsPerTable;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseOutputOptions" /> class.
        /// </summary>
        public LlamaParseOutputOptions()
        {
        }

    }
}