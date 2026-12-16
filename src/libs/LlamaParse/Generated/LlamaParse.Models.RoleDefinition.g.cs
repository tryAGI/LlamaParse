
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A role a grant can hold at one scope, and what it allows.
    /// </summary>
    public sealed partial class RoleDefinition
    {
        /// <summary>
        /// The role's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.RoleDefinitionNameJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.RoleDefinitionName Name { get; set; }

        /// <summary>
        /// Whether the role is held on an organization or a project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.RoleDefinitionScopeTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.RoleDefinitionScopeType ScopeType { get; set; }

        /// <summary>
        /// What a holder of this role may do at this scope.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permissions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LlamaParse.RoleDefinitionPermission> Permissions { get; set; }

        /// <summary>
        /// Whether new grants may use this role. Older roles are reported but not assignable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignable")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Assignable { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleDefinition" /> class.
        /// </summary>
        /// <param name="name">
        /// The role's name.
        /// </param>
        /// <param name="scopeType">
        /// Whether the role is held on an organization or a project.
        /// </param>
        /// <param name="permissions">
        /// What a holder of this role may do at this scope.
        /// </param>
        /// <param name="assignable">
        /// Whether new grants may use this role. Older roles are reported but not assignable.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RoleDefinition(
            global::LlamaParse.RoleDefinitionName name,
            global::LlamaParse.RoleDefinitionScopeType scopeType,
            global::System.Collections.Generic.IList<global::LlamaParse.RoleDefinitionPermission> permissions,
            bool assignable)
        {
            this.Name = name;
            this.ScopeType = scopeType;
            this.Permissions = permissions ?? throw new global::System.ArgumentNullException(nameof(permissions));
            this.Assignable = assignable;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RoleDefinition" /> class.
        /// </summary>
        public RoleDefinition()
        {
        }

    }
}