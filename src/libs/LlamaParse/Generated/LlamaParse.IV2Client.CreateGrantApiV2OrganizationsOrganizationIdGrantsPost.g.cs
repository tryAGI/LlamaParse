#nullable enable

namespace LlamaParse
{
    public partial interface IV2Client
    {
        /// <summary>
        /// Create Grant<br/>
        /// Grant a member a role on the organization or one of its projects.<br/>
        /// Returns 409 when the member already holds a role at that scope; change that grant instead.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.Grant> CreateGrantApiV2OrganizationsOrganizationIdGrantsPostAsync(
            global::System.Guid organizationId,

            global::LlamaParse.GrantCreateRequest request,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Grant<br/>
        /// Grant a member a role on the organization or one of its projects.<br/>
        /// Returns 409 when the member already holds a role at that scope; change that grant instead.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.Grant>> CreateGrantApiV2OrganizationsOrganizationIdGrantsPostAsResponseAsync(
            global::System.Guid organizationId,

            global::LlamaParse.GrantCreateRequest request,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Grant<br/>
        /// Grant a member a role on the organization or one of its projects.<br/>
        /// Returns 409 when the member already holds a role at that scope; change that grant instead.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="userId">
        /// The member to grant the role to. Set this or `email`.
        /// </param>
        /// <param name="email">
        /// A pending invitation's email address. Set this or `user_id`.
        /// </param>
        /// <param name="projectId">
        /// The project to grant the role on. Omit it to grant the role on the organization.
        /// </param>
        /// <param name="role">
        /// The role to grant.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.Grant> CreateGrantApiV2OrganizationsOrganizationIdGrantsPostAsync(
            global::System.Guid organizationId,
            global::LlamaParse.GrantCreateRequestRole role,
            string? session = default,
            string? userId = default,
            string? email = default,
            global::System.Guid? projectId = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}