
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Why a configuration could not be deleted, and what still uses it.
    /// </summary>
    public sealed partial class ConfigurationInUseDetail
    {
        /// <summary>
        /// The resources that use the configuration, and what to do.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Resources that use a version of the configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("references")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LlamaParse.ConfigurationReference> References { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationInUseDetail" /> class.
        /// </summary>
        /// <param name="message">
        /// The resources that use the configuration, and what to do.
        /// </param>
        /// <param name="references">
        /// Resources that use a version of the configuration.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConfigurationInUseDetail(
            string message,
            global::System.Collections.Generic.IList<global::LlamaParse.ConfigurationReference> references)
        {
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.References = references ?? throw new global::System.ArgumentNullException(nameof(references));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationInUseDetail" /> class.
        /// </summary>
        public ConfigurationInUseDetail()
        {
        }

    }
}