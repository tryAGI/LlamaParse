#nullable enable

namespace LlamaParse
{
    public partial interface IV2Client
    {
        /// <summary>
        /// Upload File Multipart<br/>
        /// Upload and parse a file using multipart/form-data.<br/>
        /// Send the file as a `file` field and parsing configuration as a<br/>
        /// `configuration` JSON string field.<br/>
        /// The job runs asynchronously. Poll `GET /parse/{job_id}` with<br/>
        /// `expand` to retrieve results.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.ParseJobResponse> UploadFileMultipartApiV2ParseUploadPostAsync(

            global::LlamaParse.UploadFileMultipartApiV2ParseUploadPostRequest request,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File Multipart<br/>
        /// Upload and parse a file using multipart/form-data.<br/>
        /// Send the file as a `file` field and parsing configuration as a<br/>
        /// `configuration` JSON string field.<br/>
        /// The job runs asynchronously. Poll `GET /parse/{job_id}` with<br/>
        /// `expand` to retrieve results.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.ParseJobResponse>> UploadFileMultipartApiV2ParseUploadPostAsResponseAsync(

            global::LlamaParse.UploadFileMultipartApiV2ParseUploadPostRequest request,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File Multipart<br/>
        /// Upload and parse a file using multipart/form-data.<br/>
        /// Send the file as a `file` field and parsing configuration as a<br/>
        /// `configuration` JSON string field.<br/>
        /// The job runs asynchronously. Poll `GET /parse/{job_id}` with<br/>
        /// `expand` to retrieve results.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="file">
        /// The file to upload and parse.
        /// </param>
        /// <param name="filename">
        /// The file to upload and parse.
        /// </param>
        /// <param name="configuration">
        /// JSON-serialized parse configuration. Accepts the same options as `POST /api/v2/parse`, except `file_id` and `source_url`.<br/>
        /// Example: {"tier": "agentic", "version": "latest"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.ParseJobResponse> UploadFileMultipartApiV2ParseUploadPostAsync(
            byte[] file,
            string filename,
            string configuration,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload File Multipart<br/>
        /// Upload and parse a file using multipart/form-data.<br/>
        /// Send the file as a `file` field and parsing configuration as a<br/>
        /// `configuration` JSON string field.<br/>
        /// The job runs asynchronously. Poll `GET /parse/{job_id}` with<br/>
        /// `expand` to retrieve results.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="file">
        /// The file to upload and parse.
        /// </param>
        /// <param name="filename">
        /// The file to upload and parse.
        /// </param>
        /// <param name="configuration">
        /// JSON-serialized parse configuration. Accepts the same options as `POST /api/v2/parse`, except `file_id` and `source_url`.<br/>
        /// Example: {"tier": "agentic", "version": "latest"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.ParseJobResponse> UploadFileMultipartApiV2ParseUploadPostAsync(
            global::System.IO.Stream file,
            string filename,
            string configuration,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File Multipart<br/>
        /// Upload and parse a file using multipart/form-data.<br/>
        /// Send the file as a `file` field and parsing configuration as a<br/>
        /// `configuration` JSON string field.<br/>
        /// The job runs asynchronously. Poll `GET /parse/{job_id}` with<br/>
        /// `expand` to retrieve results.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="file">
        /// The file to upload and parse.
        /// </param>
        /// <param name="filename">
        /// The file to upload and parse.
        /// </param>
        /// <param name="configuration">
        /// JSON-serialized parse configuration. Accepts the same options as `POST /api/v2/parse`, except `file_id` and `source_url`.<br/>
        /// Example: {"tier": "agentic", "version": "latest"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.ParseJobResponse>> UploadFileMultipartApiV2ParseUploadPostAsResponseAsync(
            global::System.IO.Stream file,
            string filename,
            string configuration,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Upload File Multipart<br/>
        /// Upload and parse a file using multipart/form-data.<br/>
        /// Send the file as a `file` field and parsing configuration as a<br/>
        /// `configuration` JSON string field.<br/>
        /// The job runs asynchronously. Poll `GET /parse/{job_id}` with<br/>
        /// `expand` to retrieve results.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="file">
        /// The memory to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The file to upload and parse.
        /// </param>
        /// <param name="configuration">
        /// JSON-serialized parse configuration. Accepts the same options as `POST /api/v2/parse`, except `file_id` and `source_url`.<br/>
        /// Example: {"tier": "agentic", "version": "latest"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.ParseJobResponse> UploadFileMultipartApiV2ParseUploadPostAsync(
            global::System.ReadOnlyMemory<byte> file,
            string filename,
            string configuration,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Upload File Multipart<br/>
        /// Upload and parse a file using multipart/form-data.<br/>
        /// Send the file as a `file` field and parsing configuration as a<br/>
        /// `configuration` JSON string field.<br/>
        /// The job runs asynchronously. Poll `GET /parse/{job_id}` with<br/>
        /// `expand` to retrieve results.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="session"></param>
        /// <param name="file">
        /// The sequence to send as the multipart 'file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filename">
        /// The file to upload and parse.
        /// </param>
        /// <param name="configuration">
        /// JSON-serialized parse configuration. Accepts the same options as `POST /api/v2/parse`, except `file_id` and `source_url`.<br/>
        /// Example: {"tier": "agentic", "version": "latest"}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LlamaParse.ParseJobResponse> UploadFileMultipartApiV2ParseUploadPostAsync(
            global::System.Buffers.ReadOnlySequence<byte> file,
            string filename,
            string configuration,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}