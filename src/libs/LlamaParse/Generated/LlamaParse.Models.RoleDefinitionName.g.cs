
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The role's name.
    /// </summary>
    public enum RoleDefinitionName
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
    public static class RoleDefinitionNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RoleDefinitionName value)
        {
            return value switch
            {
                RoleDefinitionName.Admin => "admin",
                RoleDefinitionName.AgentViewer => "agent_viewer",
                RoleDefinitionName.Viewer => "viewer",
                RoleDefinitionName.ViewerV2 => "viewer_v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RoleDefinitionName? ToEnum(string value)
        {
            return value switch
            {
                "admin" => RoleDefinitionName.Admin,
                "agent_viewer" => RoleDefinitionName.AgentViewer,
                "viewer" => RoleDefinitionName.Viewer,
                "viewer_v2" => RoleDefinitionName.ViewerV2,
                _ => null,
            };
        }
    }
}