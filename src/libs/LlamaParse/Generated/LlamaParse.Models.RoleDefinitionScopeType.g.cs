
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Whether the role is held on an organization or a project.
    /// </summary>
    public enum RoleDefinitionScopeType
    {
        /// <summary>
        ///
        /// </summary>
        Organization,
        /// <summary>
        ///
        /// </summary>
        Project,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RoleDefinitionScopeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RoleDefinitionScopeType value)
        {
            return value switch
            {
                RoleDefinitionScopeType.Organization => "organization",
                RoleDefinitionScopeType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RoleDefinitionScopeType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => RoleDefinitionScopeType.Organization,
                "project" => RoleDefinitionScopeType.Project,
                _ => null,
            };
        }
    }
}