
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Body of the 409 returned when an index's destination store is not available.
    /// </summary>
    public sealed partial class IndexDeleteConflictResponse
    {
        /// <summary>
        /// Why the index was kept and what the caller can do.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IndexDeleteConflictResponse" /> class.
        /// </summary>
        /// <param name="detail">
        /// Why the index was kept and what the caller can do.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IndexDeleteConflictResponse(
            string detail)
        {
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IndexDeleteConflictResponse" /> class.
        /// </summary>
        public IndexDeleteConflictResponse()
        {
        }

    }
}