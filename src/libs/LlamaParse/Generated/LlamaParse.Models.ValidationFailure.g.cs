
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// One thing a rule found wrong.
    /// </summary>
    public sealed partial class ValidationFailure
    {
        /// <summary>
        /// JSON Pointer to the value, such as /claims/2/paid_amount; absent when the code named none inside the rule's fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        /// What's wrong, quoting the values the rule read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationFailure" /> class.
        /// </summary>
        /// <param name="message">
        /// What's wrong, quoting the values the rule read.
        /// </param>
        /// <param name="path">
        /// JSON Pointer to the value, such as /claims/2/paid_amount; absent when the code named none inside the rule's fields.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ValidationFailure(
            string message,
            string? path)
        {
            this.Path = path;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValidationFailure" /> class.
        /// </summary>
        public ValidationFailure()
        {
        }

    }
}