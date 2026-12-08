
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A styled spreadsheet cell: the facts that differ from Excel's default look.
    /// </summary>
    public sealed partial class TableCellStyle
    {
        /// <summary>
        /// Cell address in the sheet, e.g. 'B3'
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cell")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Cell { get; set; }

        /// <summary>
        /// Bold text
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bold")]
        public bool? Bold { get; set; }

        /// <summary>
        /// Italic text
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("italic")]
        public bool? Italic { get; set; }

        /// <summary>
        /// Underlined text
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("underline")]
        public bool? Underline { get; set; }

        /// <summary>
        /// Struck-through text
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("strikethrough")]
        public bool? Strikethrough { get; set; }

        /// <summary>
        /// Text color as lowercase #rrggbb, when not the default black
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("color")]
        public string? Color { get; set; }

        /// <summary>
        /// Cell fill color as lowercase #rrggbb, when the cell is filled
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("background_color")]
        public string? BackgroundColor { get; set; }

        /// <summary>
        /// A rich-text cell's runs, in order, when parts of its text differ in look
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runs")]
        public global::System.Collections.Generic.IList<global::LlamaParse.TableTextRun>? Runs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TableCellStyle" /> class.
        /// </summary>
        /// <param name="cell">
        /// Cell address in the sheet, e.g. 'B3'
        /// </param>
        /// <param name="bold">
        /// Bold text
        /// </param>
        /// <param name="italic">
        /// Italic text
        /// </param>
        /// <param name="underline">
        /// Underlined text
        /// </param>
        /// <param name="strikethrough">
        /// Struck-through text
        /// </param>
        /// <param name="color">
        /// Text color as lowercase #rrggbb, when not the default black
        /// </param>
        /// <param name="backgroundColor">
        /// Cell fill color as lowercase #rrggbb, when the cell is filled
        /// </param>
        /// <param name="runs">
        /// A rich-text cell's runs, in order, when parts of its text differ in look
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TableCellStyle(
            string cell,
            bool? bold,
            bool? italic,
            bool? underline,
            bool? strikethrough,
            string? color,
            string? backgroundColor,
            global::System.Collections.Generic.IList<global::LlamaParse.TableTextRun>? runs)
        {
            this.Cell = cell ?? throw new global::System.ArgumentNullException(nameof(cell));
            this.Bold = bold;
            this.Italic = italic;
            this.Underline = underline;
            this.Strikethrough = strikethrough;
            this.Color = color;
            this.BackgroundColor = backgroundColor;
            this.Runs = runs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TableCellStyle" /> class.
        /// </summary>
        public TableCellStyle()
        {
        }

    }
}