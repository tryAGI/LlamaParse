
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A grant held on one project.
    /// </summary>
    public sealed partial class ProjectScope
    {
        /// <summary>
        /// Always `project`.<br/>
        /// Default Value: project
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// The project's ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectScope" /> class.
        /// </summary>
        /// <param name="projectId">
        /// The project's ID.
        /// </param>
        /// <param name="type">
        /// Always `project`.<br/>
        /// Default Value: project
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectScope(
            string projectId,
            string? type)
        {
            this.Type = type;
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectScope" /> class.
        /// </summary>
        public ProjectScope()
        {
        }

    }
}