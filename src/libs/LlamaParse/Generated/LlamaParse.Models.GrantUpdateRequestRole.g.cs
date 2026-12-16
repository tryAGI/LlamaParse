
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The new role.
    /// </summary>
    public enum GrantUpdateRequestRole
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
    public static class GrantUpdateRequestRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GrantUpdateRequestRole value)
        {
            return value switch
            {
                GrantUpdateRequestRole.Admin => "admin",
                GrantUpdateRequestRole.ViewerV2 => "viewer_v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GrantUpdateRequestRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => GrantUpdateRequestRole.Admin,
                "viewer_v2" => GrantUpdateRequestRole.ViewerV2,
                _ => null,
            };
        }
    }
}