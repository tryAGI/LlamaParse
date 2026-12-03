#nullable enable

namespace LlamaParse
{
    public partial interface IBetaClient
    {
        /// <summary>
        /// Create Directory<br/>
        /// Create a new directory within the specified project.<br/>
        /// A connector subscription syncs into at most one directory. Creating a second one for the same<br/>
        /// subscription returns `409` with the existing directory's id in `detail.directory_id`. A<br/>
        /// subscription that is not in the project returns `404`.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.DirectoryResponse> CreateDirectoryApiV1BetaDirectoriesPostAsync(

            global::LlamaParse.DirectoryCreateRequest request,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Directory<br/>
        /// Create a new directory within the specified project.<br/>
        /// A connector subscription syncs into at most one directory. Creating a second one for the same<br/>
        /// subscription returns `409` with the existing directory's id in `detail.directory_id`. A<br/>
        /// subscription that is not in the project returns `404`.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.DirectoryResponse>> CreateDirectoryApiV1BetaDirectoriesPostAsResponseAsync(

            global::LlamaParse.DirectoryCreateRequest request,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Directory<br/>
        /// Create a new directory within the specified project.<br/>
        /// A connector subscription syncs into at most one directory. Creating a second one for the same<br/>
        /// subscription returns `409` with the existing directory's id in `detail.directory_id`. A<br/>
        /// subscription that is not in the project returns `404`.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="name">
        /// Human-readable name for the directory.
        /// </param>
        /// <param name="description">
        /// Optional description shown to users.
        /// </param>
        /// <param name="type">
        /// Directory type. Use 'ephemeral' for batch processing with automatic cleanup.<br/>
        /// Default Value: user
        /// </param>
        /// <param name="connectorSubscriptionId">
        /// Connector Subscription whose files sync into this directory. Omit for manual uploads.
        /// </param>
        /// <param name="systemMetadata">
        /// Reserved system-managed metadata.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.DirectoryResponse> CreateDirectoryApiV1BetaDirectoriesPostAsync(
            string name,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            string? description = default,
            global::LlamaParse.DirectoryCreateRequestType? type = default,
            string? connectorSubscriptionId = default,
            object? systemMetadata = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}