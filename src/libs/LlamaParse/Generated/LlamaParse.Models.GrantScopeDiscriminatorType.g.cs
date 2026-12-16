
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum GrantScopeDiscriminatorType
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
    public static class GrantScopeDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GrantScopeDiscriminatorType value)
        {
            return value switch
            {
                GrantScopeDiscriminatorType.Organization => "organization",
                GrantScopeDiscriminatorType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GrantScopeDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => GrantScopeDiscriminatorType.Organization,
                "project" => GrantScopeDiscriminatorType.Project,
                _ => null,
            };
        }
    }
}