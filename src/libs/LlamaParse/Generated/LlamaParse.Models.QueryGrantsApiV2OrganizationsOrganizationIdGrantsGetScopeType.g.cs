
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType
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
    public static class QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType value)
        {
            return value switch
            {
                QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType.Organization => "organization",
                QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType.Project => "project",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType.Organization,
                "project" => QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType.Project,
                _ => null,
            };
        }
    }
}