#nullable enable

namespace LlamaParse
{
    public partial interface IV2Client
    {
        /// <summary>
        /// Query Grants<br/>
        /// List the grants on an organization and its projects, newest first.<br/>
        /// Anyone in the organization can list their own grants (`user_id` set to their ID, no<br/>
        /// `email`). Listing anyone else's needs a role on the organization.
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="userId">
        /// Only this user's grants.
        /// </param>
        /// <param name="email">
        /// Only this pending invitation's grants.
        /// </param>
        /// <param name="projectId">
        /// Only grants on this project.
        /// </param>
        /// <param name="scopeType">
        /// Only grants on the organization, or only grants on its projects.
        /// </param>
        /// <param name="pageSize">
        /// Number of items per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="pageToken">
        /// Cursor from the previous page's `next_page_token`.
        /// </param>
        /// <param name="includeTotal">
        /// Include `total_size`, the count of matching items. Adds latency, so leave it off unless you need it.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.GrantQueryResponse> QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetAsync(
            global::System.Guid organizationId,
            string? userId = default,
            string? email = default,
            global::System.Guid? projectId = default,
            global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType? scopeType = default,
            int? pageSize = default,
            string? pageToken = default,
            bool? includeTotal = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Query Grants<br/>
        /// List the grants on an organization and its projects, newest first.<br/>
        /// Anyone in the organization can list their own grants (`user_id` set to their ID, no<br/>
        /// `email`). Listing anyone else's needs a role on the organization.
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="userId">
        /// Only this user's grants.
        /// </param>
        /// <param name="email">
        /// Only this pending invitation's grants.
        /// </param>
        /// <param name="projectId">
        /// Only grants on this project.
        /// </param>
        /// <param name="scopeType">
        /// Only grants on the organization, or only grants on its projects.
        /// </param>
        /// <param name="pageSize">
        /// Number of items per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="pageToken">
        /// Cursor from the previous page's `next_page_token`.
        /// </param>
        /// <param name="includeTotal">
        /// Include `total_size`, the count of matching items. Adds latency, so leave it off unless you need it.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.GrantQueryResponse>> QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetAsResponseAsync(
            global::System.Guid organizationId,
            string? userId = default,
            string? email = default,
            global::System.Guid? projectId = default,
            global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType? scopeType = default,
            int? pageSize = default,
            string? pageToken = default,
            bool? includeTotal = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}