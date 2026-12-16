
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The role on that project.
    /// </summary>
    public enum ProjectRoleAssignmentRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        ViewerV2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectRoleAssignmentRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectRoleAssignmentRole value)
        {
            return value switch
            {
                ProjectRoleAssignmentRole.Admin => "admin",
                ProjectRoleAssignmentRole.ViewerV2 => "viewer_v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectRoleAssignmentRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => ProjectRoleAssignmentRole.Admin,
                "viewer_v2" => ProjectRoleAssignmentRole.ViewerV2,
                _ => null,
            };
        }
    }
}