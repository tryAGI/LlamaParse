#nullable enable

namespace LlamaParse
{
    public partial interface IIndexesClient
    {
        /// <summary>
        /// Delete Index<br/>
        /// Delete an index.<br/>
        /// Also deletes the data the index exported to its destination store. Answers 409 when that store is not available; the index and its exported data are then kept.
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteIndexApiV1IndexesIndexIdDeleteAsync(
            string indexId,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Index<br/>
        /// Delete an index.<br/>
        /// Also deletes the data the index exported to its destination store. Answers 409 when that store is not available; the index and its exported data are then kept.
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse> DeleteIndexApiV1IndexesIndexIdDeleteAsResponseAsync(
            string indexId,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}