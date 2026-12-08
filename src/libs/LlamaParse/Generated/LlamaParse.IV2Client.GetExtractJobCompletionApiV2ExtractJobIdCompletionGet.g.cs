#nullable enable

namespace LlamaParse
{
    public partial interface IV2Client
    {
        /// <summary>
        /// Get Extract Job Completion<br/>
        /// Get an extraction job once it reaches a status (long-polling).<br/>
        /// The request stays open until the job reaches `condition` or `timeout_seconds` passes, then returns the job as `GET /extract/{job_id}` does, `expand` included. `terminal` (the default) waits for COMPLETED, FAILED or CANCELLED; `running` returns once the job has started or finished.<br/>
        /// The `X-Wait-Outcome` header says why the request ended: `met` when the job reached the condition, `timeout` when the wait ended before the job got there (send the request again to keep waiting), and `skipped` when the server answered without waiting (pause a second or two before asking again).
        /// </summary>
        /// <param name="jobId"></param>
        /// <param name="timeoutSeconds">
        /// Longest time to hold the request, in seconds. The server may answer sooner.
        /// </param>
        /// <param name="condition">
        /// How far along the job must be for the request to answer.<br/>
        /// Default Value: terminal
        /// </param>
        /// <param name="expand">
        /// Additional fields to include: configuration, extract_metadata, usage
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.ExtractV2Job> GetExtractJobCompletionApiV2ExtractJobIdCompletionGetAsync(
            string jobId,
            double? timeoutSeconds = default,
            global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition? condition = default,
            global::System.Collections.Generic.IList<string>? expand = default,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Extract Job Completion<br/>
        /// Get an extraction job once it reaches a status (long-polling).<br/>
        /// The request stays open until the job reaches `condition` or `timeout_seconds` passes, then returns the job as `GET /extract/{job_id}` does, `expand` included. `terminal` (the default) waits for COMPLETED, FAILED or CANCELLED; `running` returns once the job has started or finished.<br/>
        /// The `X-Wait-Outcome` header says why the request ended: `met` when the job reached the condition, `timeout` when the wait ended before the job got there (send the request again to keep waiting), and `skipped` when the server answered without waiting (pause a second or two before asking again).
        /// </summary>
        /// <param name="jobId"></param>
        /// <param name="timeoutSeconds">
        /// Longest time to hold the request, in seconds. The server may answer sooner.
        /// </param>
        /// <param name="condition">
        /// How far along the job must be for the request to answer.<br/>
        /// Default Value: terminal
        /// </param>
        /// <param name="expand">
        /// Additional fields to include: configuration, extract_metadata, usage
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.ExtractV2Job>> GetExtractJobCompletionApiV2ExtractJobIdCompletionGetAsResponseAsync(
            string jobId,
            double? timeoutSeconds = default,
            global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition? condition = default,
            global::System.Collections.Generic.IList<string>? expand = default,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}