
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum MemberAccessRequestOrganizationRole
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
    public static class MemberAccessRequestOrganizationRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MemberAccessRequestOrganizationRole value)
        {
            return value switch
            {
                MemberAccessRequestOrganizationRole.Admin => "admin",
                MemberAccessRequestOrganizationRole.ViewerV2 => "viewer_v2",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MemberAccessRequestOrganizationRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => MemberAccessRequestOrganizationRole.Admin,
                "viewer_v2" => MemberAccessRequestOrganizationRole.ViewerV2,
                _ => null,
            };
        }
    }
}