
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Every role a member holds in an organization. It replaces the roles they hold now.
    /// </summary>
    public sealed partial class MemberAccessRequest
    {
        /// <summary>
        /// The member's role on the organization, which covers its projects as the role allows. Omit it to give project roles only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_role")]
        public global::LlamaParse.MemberAccessRequestOrganizationRole? OrganizationRole { get; set; }

        /// <summary>
        /// The member's role on each project, beside any organization role.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_roles")]
        public global::System.Collections.Generic.IList<global::LlamaParse.ProjectRoleAssignment>? ProjectRoles { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAccessRequest" /> class.
        /// </summary>
        /// <param name="organizationRole">
        /// The member's role on the organization, which covers its projects as the role allows. Omit it to give project roles only.
        /// </param>
        /// <param name="projectRoles">
        /// The member's role on each project, beside any organization role.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberAccessRequest(
            global::LlamaParse.MemberAccessRequestOrganizationRole? organizationRole,
            global::System.Collections.Generic.IList<global::LlamaParse.ProjectRoleAssignment>? projectRoles)
        {
            this.OrganizationRole = organizationRole;
            this.ProjectRoles = projectRoles;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAccessRequest" /> class.
        /// </summary>
        public MemberAccessRequest()
        {
        }

    }
}