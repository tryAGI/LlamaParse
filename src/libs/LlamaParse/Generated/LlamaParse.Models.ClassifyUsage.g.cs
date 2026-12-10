
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Usage recorded against a classify job.<br/>
    /// A job on a file input totals the classification and the parse job Classify<br/>
    /// ran; ``credits`` stays null until both are recorded. A job run on a parse job<br/>
    /// you created bills only the classification: ``parse_credits`` is null.
    /// </summary>
    public sealed partial class ClassifyUsage
    {
        /// <summary>
        /// Total credits billed against this job. Null until billing has recorded it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public double? Credits { get; set; }

        /// <summary>
        /// Credits billed for the classification itself. 0 when not charged; null until recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("classify_credits")]
        public double? ClassifyCredits { get; set; }

        /// <summary>
        /// Credits billed against the parse job Classify ran on the input file
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parse_credits")]
        public double? ParseCredits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassifyUsage" /> class.
        /// </summary>
        /// <param name="credits">
        /// Total credits billed against this job. Null until billing has recorded it.
        /// </param>
        /// <param name="classifyCredits">
        /// Credits billed for the classification itself. 0 when not charged; null until recorded.
        /// </param>
        /// <param name="parseCredits">
        /// Credits billed against the parse job Classify ran on the input file
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClassifyUsage(
            double? credits,
            double? classifyCredits,
            double? parseCredits)
        {
            this.Credits = credits;
            this.ClassifyCredits = classifyCredits;
            this.ParseCredits = parseCredits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassifyUsage" /> class.
        /// </summary>
        public ClassifyUsage()
        {
        }

    }
}