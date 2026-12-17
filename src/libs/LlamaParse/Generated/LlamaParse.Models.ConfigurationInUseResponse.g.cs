
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Body of the 409 returned when a configuration is still in use.
    /// </summary>
    public sealed partial class ConfigurationInUseResponse
    {
        /// <summary>
        /// Why a configuration could not be deleted, and what still uses it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.ConfigurationInUseDetail Detail { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationInUseResponse" /> class.
        /// </summary>
        /// <param name="detail">
        /// Why a configuration could not be deleted, and what still uses it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConfigurationInUseResponse(
            global::LlamaParse.ConfigurationInUseDetail detail)
        {
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationInUseResponse" /> class.
        /// </summary>
        public ConfigurationInUseResponse()
        {
        }

    }
}