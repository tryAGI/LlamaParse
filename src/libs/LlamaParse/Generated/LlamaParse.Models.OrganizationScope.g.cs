
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A grant held on an organization, which covers its projects as its role allows.
    /// </summary>
    public sealed partial class OrganizationScope
    {
        /// <summary>
        /// Always `organization`.<br/>
        /// Default Value: organization
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// The organization's ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationScope" /> class.
        /// </summary>
        /// <param name="organizationId">
        /// The organization's ID.
        /// </param>
        /// <param name="type">
        /// Always `organization`.<br/>
        /// Default Value: organization
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrganizationScope(
            string organizationId,
            string? type)
        {
            this.Type = type;
            this.OrganizationId = organizationId ?? throw new global::System.ArgumentNullException(nameof(organizationId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationScope" /> class.
        /// </summary>
        public OrganizationScope()
        {
        }

    }
}