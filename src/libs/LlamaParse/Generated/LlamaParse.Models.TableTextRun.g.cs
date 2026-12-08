
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// One run of a rich-text spreadsheet cell: its text and the font it shows.
    /// </summary>
    public sealed partial class TableTextRun
    {
        /// <summary>
        /// The run's text
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TableTextRun" /> class.
        /// </summary>
        /// <param name="text">
        /// The run's text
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TableTextRun(
            string text,
            bool? bold,
            bool? italic,
            bool? underline,
            bool? strikethrough,
            string? color)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Bold = bold;
            this.Italic = italic;
            this.Underline = underline;
            this.Strikethrough = strikethrough;
            this.Color = color;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TableTextRun" /> class.
        /// </summary>
        public TableTextRun()
        {
        }

    }
}