
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A resource that uses a version of a configuration.
    /// </summary>
    public sealed partial class ConfigurationReference
    {
        /// <summary>
        /// A directory sync, an in-progress batch, or another saved configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.ConfigurationReferenceKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.ConfigurationReferenceKind Kind { get; set; }

        /// <summary>
        /// ID of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Name of the resource; null for a batch, or an index or sync whose source directory was deleted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Product type, when the resource is a configuration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product_type")]
        public global::LlamaParse.ConfigurationReferenceProductType? ProductType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationReference" /> class.
        /// </summary>
        /// <param name="kind">
        /// A directory sync, an in-progress batch, or another saved configuration.
        /// </param>
        /// <param name="id">
        /// ID of the resource.
        /// </param>
        /// <param name="name">
        /// Name of the resource; null for a batch, or an index or sync whose source directory was deleted.
        /// </param>
        /// <param name="productType">
        /// Product type, when the resource is a configuration.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConfigurationReference(
            global::LlamaParse.ConfigurationReferenceKind kind,
            string id,
            string? name,
            global::LlamaParse.ConfigurationReferenceProductType? productType)
        {
            this.Kind = kind;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.ProductType = productType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationReference" /> class.
        /// </summary>
        public ConfigurationReference()
        {
        }

    }
}