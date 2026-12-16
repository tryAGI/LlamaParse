
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Progress of the current deletion while the pipeline still exists.
    /// </summary>
    public sealed partial class PipelineDeletionStatusV1
    {
        /// <summary>
        /// Deletion is in progress, retrying automatically, or blocked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.PipelineDeletionStatusV1StateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.PipelineDeletionStatusV1State State { get; set; }

        /// <summary>
        /// Why deletion stopped, or null while deletion is in progress.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public global::LlamaParse.PipelineDeletionStatusV1Reason? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PipelineDeletionStatusV1" /> class.
        /// </summary>
        /// <param name="state">
        /// Deletion is in progress, retrying automatically, or blocked.
        /// </param>
        /// <param name="reason">
        /// Why deletion stopped, or null while deletion is in progress.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PipelineDeletionStatusV1(
            global::LlamaParse.PipelineDeletionStatusV1State state,
            global::LlamaParse.PipelineDeletionStatusV1Reason? reason)
        {
            this.State = state;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PipelineDeletionStatusV1" /> class.
        /// </summary>
        public PipelineDeletionStatusV1()
        {
        }

    }
}