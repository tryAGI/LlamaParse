
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A role one principal holds on an organization or one of its projects.
    /// </summary>
    public sealed partial class Grant
    {
        /// <summary>
        /// The grant's ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Who holds the role.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("principal")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.PrincipalJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.Principal Principal { get; set; }

        /// <summary>
        /// Where the role is held.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.ScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.Scope Scope { get; set; }

        /// <summary>
        /// The role held.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.GrantRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.GrantRole Role { get; set; }

        /// <summary>
        /// When the grant was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the grant last changed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Grant" /> class.
        /// </summary>
        /// <param name="id">
        /// The grant's ID.
        /// </param>
        /// <param name="principal">
        /// Who holds the role.
        /// </param>
        /// <param name="scope">
        /// Where the role is held.
        /// </param>
        /// <param name="role">
        /// The role held.
        /// </param>
        /// <param name="createdAt">
        /// When the grant was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the grant last changed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Grant(
            string id,
            global::LlamaParse.Principal principal,
            global::LlamaParse.Scope scope,
            global::LlamaParse.GrantRole role,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Principal = principal;
            this.Scope = scope;
            this.Role = role;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Grant" /> class.
        /// </summary>
        public Grant()
        {
        }

    }
}