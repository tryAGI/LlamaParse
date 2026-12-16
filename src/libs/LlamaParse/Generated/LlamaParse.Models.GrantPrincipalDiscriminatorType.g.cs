
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum GrantPrincipalDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Invite,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GrantPrincipalDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GrantPrincipalDiscriminatorType value)
        {
            return value switch
            {
                GrantPrincipalDiscriminatorType.Invite => "invite",
                GrantPrincipalDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GrantPrincipalDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "invite" => GrantPrincipalDiscriminatorType.Invite,
                "user" => GrantPrincipalDiscriminatorType.User,
                _ => null,
            };
        }
    }
}