
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum RoleDefinitionPermission
    {
        /// <summary>
        ///
        /// </summary>
        Org_member_manage,
        /// <summary>
        ///
        /// </summary>
        Org_read,
        /// <summary>
        ///
        /// </summary>
        Org_write,
        /// <summary>
        ///
        /// </summary>
        Project_apiKey_manage,
        /// <summary>
        ///
        /// </summary>
        Project_create,
        /// <summary>
        ///
        /// </summary>
        Project_extract_manage,
        /// <summary>
        ///
        /// </summary>
        Project_job_write,
        /// <summary>
        ///
        /// </summary>
        Project_read,
        /// <summary>
        ///
        /// </summary>
        Project_write,
        /// <summary>
        ///
        /// </summary>
        TokenVaultApp_manage,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class RoleDefinitionPermissionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this RoleDefinitionPermission value)
        {
            return value switch
            {
                RoleDefinitionPermission.Org_member_manage => "org:member:manage",
                RoleDefinitionPermission.Org_read => "org:read",
                RoleDefinitionPermission.Org_write => "org:write",
                RoleDefinitionPermission.Project_apiKey_manage => "project:api_key:manage",
                RoleDefinitionPermission.Project_create => "project:create",
                RoleDefinitionPermission.Project_extract_manage => "project:extract:manage",
                RoleDefinitionPermission.Project_job_write => "project:job:write",
                RoleDefinitionPermission.Project_read => "project:read",
                RoleDefinitionPermission.Project_write => "project:write",
                RoleDefinitionPermission.TokenVaultApp_manage => "token_vault_app:manage",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static RoleDefinitionPermission? ToEnum(string value)
        {
            return value switch
            {
                "org:member:manage" => RoleDefinitionPermission.Org_member_manage,
                "org:read" => RoleDefinitionPermission.Org_read,
                "org:write" => RoleDefinitionPermission.Org_write,
                "project:api_key:manage" => RoleDefinitionPermission.Project_apiKey_manage,
                "project:create" => RoleDefinitionPermission.Project_create,
                "project:extract:manage" => RoleDefinitionPermission.Project_extract_manage,
                "project:job:write" => RoleDefinitionPermission.Project_job_write,
                "project:read" => RoleDefinitionPermission.Project_read,
                "project:write" => RoleDefinitionPermission.Project_write,
                "token_vault_app:manage" => RoleDefinitionPermission.TokenVaultApp_manage,
                _ => null,
            };
        }
    }
}