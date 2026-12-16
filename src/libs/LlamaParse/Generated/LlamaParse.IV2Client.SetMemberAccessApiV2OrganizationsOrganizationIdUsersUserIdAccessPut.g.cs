#nullable enable

namespace LlamaParse
{
    public partial interface IV2Client
    {
        /// <summary>
        /// Set Member Access<br/>
        /// Set every role a member holds in the organization, replacing the ones they hold now.<br/>
        /// The changes apply together or not at all. Returns the member's grants afterwards.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.MemberAccessResponse> SetMemberAccessApiV2OrganizationsOrganizationIdUsersUserIdAccessPutAsync(
            string userId,
            global::System.Guid organizationId,

            global::LlamaParse.MemberAccessRequest request,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Access<br/>
        /// Set every role a member holds in the organization, replacing the ones they hold now.<br/>
        /// The changes apply together or not at all. Returns the member's grants afterwards.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.MemberAccessResponse>> SetMemberAccessApiV2OrganizationsOrganizationIdUsersUserIdAccessPutAsResponseAsync(
            string userId,
            global::System.Guid organizationId,

            global::LlamaParse.MemberAccessRequest request,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Access<br/>
        /// Set every role a member holds in the organization, replacing the ones they hold now.<br/>
        /// The changes apply together or not at all. Returns the member's grants afterwards.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="organizationRole">
        /// The member's role on the organization, which covers its projects as the role allows. Omit it to give project roles only.
        /// </param>
        /// <param name="projectRoles">
        /// The member's role on each project, beside any organization role.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.MemberAccessResponse> SetMemberAccessApiV2OrganizationsOrganizationIdUsersUserIdAccessPutAsync(
            string userId,
            global::System.Guid organizationId,
            string? session = default,
            global::LlamaParse.MemberAccessRequestOrganizationRole? organizationRole = default,
            global::System.Collections.Generic.IList<global::LlamaParse.ProjectRoleAssignment>? projectRoles = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}