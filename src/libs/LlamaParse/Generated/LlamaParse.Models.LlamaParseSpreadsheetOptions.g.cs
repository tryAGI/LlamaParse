
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Spreadsheet (Excel, CSV, ODS) parsing options.
    /// </summary>
    public sealed partial class LlamaParseSpreadsheetOptions
    {
        /// <summary>
        /// Detect and extract multiple tables within a single sheet. Useful when spreadsheets contain several data regions separated by blank rows/columns
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detect_sub_tables_in_sheets")]
        public bool? DetectSubTablesInSheets { get; set; }

        /// <summary>
        /// Compute formula results instead of extracting formula text. Use when you need calculated values rather than formula definitions
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("force_formula_computation_in_sheets")]
        public bool? ForceFormulaComputationInSheets { get; set; }

        /// <summary>
        /// Parse hidden sheets in addition to visible ones. By default, hidden sheets are skipped
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_hidden_sheets")]
        public bool? IncludeHiddenSheets { get; set; }

        /// <summary>
        /// Keep cell styling from .xlsx, .xlsm and .xls sheets. Bold, italic, strikethrough and underline are marked in table cells: &amp;lt;b&amp;gt;, &amp;lt;i&amp;gt;, &amp;lt;s&amp;gt;, &amp;lt;u&amp;gt; in HTML tables, which also carry text and background colors as the cell's style, and **, *, ~~, &amp;lt;u&amp;gt; in Markdown tables. Every styled cell is also listed on table items as cell_styles
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("extract_cell_styles")]
        public bool? ExtractCellStyles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseSpreadsheetOptions" /> class.
        /// </summary>
        /// <param name="detectSubTablesInSheets">
        /// Detect and extract multiple tables within a single sheet. Useful when spreadsheets contain several data regions separated by blank rows/columns
        /// </param>
        /// <param name="forceFormulaComputationInSheets">
        /// Compute formula results instead of extracting formula text. Use when you need calculated values rather than formula definitions
        /// </param>
        /// <param name="includeHiddenSheets">
        /// Parse hidden sheets in addition to visible ones. By default, hidden sheets are skipped
        /// </param>
        /// <param name="extractCellStyles">
        /// Keep cell styling from .xlsx, .xlsm and .xls sheets. Bold, italic, strikethrough and underline are marked in table cells: &amp;lt;b&amp;gt;, &amp;lt;i&amp;gt;, &amp;lt;s&amp;gt;, &amp;lt;u&amp;gt; in HTML tables, which also carry text and background colors as the cell's style, and **, *, ~~, &amp;lt;u&amp;gt; in Markdown tables. Every styled cell is also listed on table items as cell_styles
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LlamaParseSpreadsheetOptions(
            bool? detectSubTablesInSheets,
            bool? forceFormulaComputationInSheets,
            bool? includeHiddenSheets,
            bool? extractCellStyles)
        {
            this.DetectSubTablesInSheets = detectSubTablesInSheets;
            this.ForceFormulaComputationInSheets = forceFormulaComputationInSheets;
            this.IncludeHiddenSheets = includeHiddenSheets;
            this.ExtractCellStyles = extractCellStyles;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LlamaParseSpreadsheetOptions" /> class.
        /// </summary>
        public LlamaParseSpreadsheetOptions()
        {
        }

    }
}