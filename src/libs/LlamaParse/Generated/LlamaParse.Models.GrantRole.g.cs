
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The role held.
    /// </summary>
    public enum GrantRole
    {
        /// <summary>
        ///
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        AgentViewer,
        /// <summary>
        ///
        /// </summary>
        Viewer,
        /// <summary>
        ///
        /// </summary>
        ViewerV2,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GrantRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GrantRole value)
        {
            return value switch
            {
                GrantRole.Admin => "admin",
                GrantRole.AgentViewer => "agent_viewer",
                GrantRole.Viewer => "viewer",
                GrantRole.ViewerV2 => "viewer_v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GrantRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => GrantRole.Admin,
                "agent_viewer" => GrantRole.AgentViewer,
                "viewer" => GrantRole.Viewer,
                "viewer_v2" => GrantRole.ViewerV2,
                _ => null,
            };
        }
    }
}