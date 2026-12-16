
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Grant a member a role on the organization or one of its projects.
    /// </summary>
    public sealed partial class GrantCreateRequest
    {
        /// <summary>
        /// The member to grant the role to. Set this or `email`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// A pending invitation's email address. Set this or `user_id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// The project to grant the role on. Omit it to grant the role on the organization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public global::System.Guid? ProjectId { get; set; }

        /// <summary>
        /// The role to grant.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.GrantCreateRequestRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.GrantCreateRequestRole Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantCreateRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// The role to grant.
        /// </param>
        /// <param name="userId">
        /// The member to grant the role to. Set this or `email`.
        /// </param>
        /// <param name="email">
        /// A pending invitation's email address. Set this or `user_id`.
        /// </param>
        /// <param name="projectId">
        /// The project to grant the role on. Omit it to grant the role on the organization.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GrantCreateRequest(
            global::LlamaParse.GrantCreateRequestRole role,
            string? userId,
            string? email,
            global::System.Guid? projectId)
        {
            this.UserId = userId;
            this.Email = email;
            this.ProjectId = projectId;
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantCreateRequest" /> class.
        /// </summary>
        public GrantCreateRequest()
        {
        }

    }
}