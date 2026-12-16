#nullable enable

namespace LlamaParse
{
    public partial interface IV2Client
    {
        /// <summary>
        /// Delete Grant<br/>
        /// Delete a grant.<br/>
        /// Returns 409 when it is the member's last grant in the organization; remove the member instead.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="grantId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteGrantApiV2OrganizationsOrganizationIdGrantsGrantIdDeleteAsync(
            string grantId,
            global::System.Guid organizationId,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Grant<br/>
        /// Delete a grant.<br/>
        /// Returns 409 when it is the member's last grant in the organization; remove the member instead.<br/>
        /// Needs the `admin` role on the organization: other members get 404, as if it didn't exist,<br/>
        /// and a project-scoped API key gets 403.
        /// </summary>
        /// <param name="grantId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse> DeleteGrantApiV2OrganizationsOrganizationIdGrantsGrantIdDeleteAsResponseAsync(
            string grantId,
            global::System.Guid organizationId,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}