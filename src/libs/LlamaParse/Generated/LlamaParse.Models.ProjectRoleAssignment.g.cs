
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A member's role on one project.
    /// </summary>
    public sealed partial class ProjectRoleAssignment
    {
        /// <summary>
        /// The project's ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ProjectId { get; set; }

        /// <summary>
        /// The role on that project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.ProjectRoleAssignmentRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.ProjectRoleAssignmentRole Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectRoleAssignment" /> class.
        /// </summary>
        /// <param name="projectId">
        /// The project's ID.
        /// </param>
        /// <param name="role">
        /// The role on that project.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectRoleAssignment(
            global::System.Guid projectId,
            global::LlamaParse.ProjectRoleAssignmentRole role)
        {
            this.ProjectId = projectId;
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectRoleAssignment" /> class.
        /// </summary>
        public ProjectRoleAssignment()
        {
        }

    }
}