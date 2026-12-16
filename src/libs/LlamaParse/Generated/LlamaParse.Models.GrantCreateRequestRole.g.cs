
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The role to grant.
    /// </summary>
    public enum GrantCreateRequestRole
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
    public static class GrantCreateRequestRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GrantCreateRequestRole value)
        {
            return value switch
            {
                GrantCreateRequestRole.Admin => "admin",
                GrantCreateRequestRole.ViewerV2 => "viewer_v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GrantCreateRequestRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => GrantCreateRequestRole.Admin,
                "viewer_v2" => GrantCreateRequestRole.ViewerV2,
                _ => null,
            };
        }
    }
}