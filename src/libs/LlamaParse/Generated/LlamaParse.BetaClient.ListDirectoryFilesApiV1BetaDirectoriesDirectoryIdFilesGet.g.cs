
#nullable enable

namespace LlamaParse
{
    public partial class BetaClient
    {


        private static readonly global::LlamaParse.EndPointSecurityRequirement s_ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetSecurityRequirement0 =
            new global::LlamaParse.EndPointSecurityRequirement
            {
                Authorizations = new global::LlamaParse.EndPointAuthorizationRequirement[]
                {                    new global::LlamaParse.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::LlamaParse.EndPointSecurityRequirement[] s_ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetSecurityRequirements =
            new global::LlamaParse.EndPointSecurityRequirement[]
            {                s_ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetSecurityRequirement0,
            };
        partial void PrepareListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string directoryId,
            global::System.Collections.Generic.IList<string>? expand,
            global::System.Guid? projectId,
            global::System.Guid? organizationId,
            ref string? displayName,
            ref string? displayNameContains,
            ref string? uniqueId,
            ref string? fileId,
            ref bool? includeDeleted,
            int? pageSize,
            ref string? pageToken,
            global::System.DateTime? updatedAtOnOrAfter,
            global::System.DateTime? updatedAtOnOrBefore,
            ref string? session);
        partial void PrepareListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string directoryId,
            global::System.Collections.Generic.IList<string>? expand,
            global::System.Guid? projectId,
            global::System.Guid? organizationId,
            string? displayName,
            string? displayNameContains,
            string? uniqueId,
            string? fileId,
            bool? includeDeleted,
            int? pageSize,
            string? pageToken,
            global::System.DateTime? updatedAtOnOrAfter,
            global::System.DateTime? updatedAtOnOrBefore,
            string? session);
        partial void ProcessListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// List Directory Files<br/>
        /// List all files within the specified directory with optional filtering and pagination.
        /// </summary>
        /// <param name="directoryId"></param>
        /// <param name="expand">
        /// Fields to expand on each directory file.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="displayName"></param>
        /// <param name="displayNameContains"></param>
        /// <param name="uniqueId"></param>
        /// <param name="fileId"></param>
        /// <param name="includeDeleted">
        /// Default Value: false
        /// </param>
        /// <param name="pageSize"></param>
        /// <param name="pageToken"></param>
        /// <param name="updatedAtOnOrAfter">
        /// Include items updated at or after this timestamp (inclusive)
        /// </param>
        /// <param name="updatedAtOnOrBefore">
        /// Include items updated at or before this timestamp (inclusive)
        /// </param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::LlamaParse.DirectoryFileQueryResponse> ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsync(
            string directoryId,
            global::System.Collections.Generic.IList<string>? expand = default,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? displayName = default,
            string? displayNameContains = default,
            string? uniqueId = default,
            string? fileId = default,
            bool? includeDeleted = default,
            int? pageSize = default,
            string? pageToken = default,
            global::System.DateTime? updatedAtOnOrAfter = default,
            global::System.DateTime? updatedAtOnOrBefore = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsResponseAsync(
                directoryId: directoryId,
                expand: expand,
                projectId: projectId,
                organizationId: organizationId,
                displayName: displayName,
                displayNameContains: displayNameContains,
                uniqueId: uniqueId,
                fileId: fileId,
                includeDeleted: includeDeleted,
                pageSize: pageSize,
                pageToken: pageToken,
                updatedAtOnOrAfter: updatedAtOnOrAfter,
                updatedAtOnOrBefore: updatedAtOnOrBefore,
                session: session,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// List Directory Files<br/>
        /// List all files within the specified directory with optional filtering and pagination.
        /// </summary>
        /// <param name="directoryId"></param>
        /// <param name="expand">
        /// Fields to expand on each directory file.
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="organizationId"></param>
        /// <param name="displayName"></param>
        /// <param name="displayNameContains"></param>
        /// <param name="uniqueId"></param>
        /// <param name="fileId"></param>
        /// <param name="includeDeleted">
        /// Default Value: false
        /// </param>
        /// <param name="pageSize"></param>
        /// <param name="pageToken"></param>
        /// <param name="updatedAtOnOrAfter">
        /// Include items updated at or after this timestamp (inclusive)
        /// </param>
        /// <param name="updatedAtOnOrBefore">
        /// Include items updated at or before this timestamp (inclusive)
        /// </param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.DirectoryFileQueryResponse>> ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsResponseAsync(
            string directoryId,
            global::System.Collections.Generic.IList<string>? expand = default,
            global::System.Guid? projectId = default,
            global::System.Guid? organizationId = default,
            string? displayName = default,
            string? displayNameContains = default,
            string? uniqueId = default,
            string? fileId = default,
            bool? includeDeleted = default,
            int? pageSize = default,
            string? pageToken = default,
            global::System.DateTime? updatedAtOnOrAfter = default,
            global::System.DateTime? updatedAtOnOrBefore = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetArguments(
                httpClient: HttpClient,
                directoryId: ref directoryId,
                expand: expand,
                projectId: projectId,
                organizationId: organizationId,
                displayName: ref displayName,
                displayNameContains: ref displayNameContains,
                uniqueId: ref uniqueId,
                fileId: ref fileId,
                includeDeleted: ref includeDeleted,
                pageSize: pageSize,
                pageToken: ref pageToken,
                updatedAtOnOrAfter: updatedAtOnOrAfter,
                updatedAtOnOrBefore: updatedAtOnOrBefore,
                session: ref session);


            var __authorizations = global::LlamaParse.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetSecurityRequirements,
                operationName: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsync");

            using var __timeoutCancellationTokenSource = global::LlamaParse.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::LlamaParse.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::LlamaParse.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::LlamaParse.PathBuilder(
                                path: $"/api/v1/beta/directories/{directoryId}/files",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("expand", expand, delimiter: ",", explode: true)
                                .AddOptionalParameter("project_id", projectId?.ToString())
                                .AddOptionalParameter("organization_id", organizationId?.ToString())
                                .AddOptionalParameter("display_name", displayName)
                                .AddOptionalParameter("display_name_contains", displayNameContains)
                                .AddOptionalParameter("unique_id", uniqueId)
                                .AddOptionalParameter("file_id", fileId)
                                .AddOptionalParameter("include_deleted", includeDeleted?.ToString().ToLowerInvariant())
                                .AddOptionalParameter("page_size", pageSize?.ToString())
                                .AddOptionalParameter("page_token", pageToken)
                                .AddOptionalParameter("updated_at_on_or_after", updatedAtOnOrAfter?.ToString())
                                .AddOptionalParameter("updated_at_on_or_before", updatedAtOnOrBefore?.ToString())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::LlamaParse.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                var __cookies = new global::System.Collections.Generic.List<string>();

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __session = session;
                            if (__session is not null)
                            {
                                __cookies.Add("session=" + (__session ?? string.Empty));
                            }

                if (__cookies.Count > 0)
                            {
                                __httpRequest.Headers.TryAddWithoutValidation("Cookie", string.Join("; ", __cookies));
                            }
                global::LlamaParse.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    directoryId: directoryId,
                    expand: expand,
                    projectId: projectId,
                    organizationId: organizationId,
                    displayName: displayName,
                    displayNameContains: displayNameContains,
                    uniqueId: uniqueId,
                    fileId: fileId,
                    includeDeleted: includeDeleted,
                    pageSize: pageSize,
                    pageToken: pageToken,
                    updatedAtOnOrAfter: updatedAtOnOrAfter,
                    updatedAtOnOrBefore: updatedAtOnOrBefore,
                    session: session);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::LlamaParse.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::LlamaParse.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGet",
                                methodName: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsync",
                                pathTemplate: "$\"/api/v1/beta/directories/{directoryId}/files\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::LlamaParse.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::LlamaParse.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::LlamaParse.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LlamaParse.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGet",
                                methodName: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsync",
                                pathTemplate: "$\"/api/v1/beta/directories/{directoryId}/files\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LlamaParse.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::LlamaParse.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::LlamaParse.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::LlamaParse.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::LlamaParse.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LlamaParse.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGet",
                                methodName: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsync",
                                pathTemplate: "$\"/api/v1/beta/directories/{directoryId}/files\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LlamaParse.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::LlamaParse.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::LlamaParse.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGet",
                                methodName: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsync",
                                pathTemplate: "$\"/api/v1/beta/directories/{directoryId}/files\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::LlamaParse.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LlamaParse.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGet",
                                methodName: "ListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetAsync",
                                pathTemplate: "$\"/api/v1/beta/directories/{directoryId}/files\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::LlamaParse.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::LlamaParse.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::LlamaParse.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::LlamaParse.ApiException<global::LlamaParse.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessListDirectoryFilesApiV1BetaDirectoriesDirectoryIdFilesGetResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::LlamaParse.DirectoryFileQueryResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.DirectoryFileQueryResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LlamaParse.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::LlamaParse.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::LlamaParse.DirectoryFileQueryResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.DirectoryFileQueryResponse>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LlamaParse.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::LlamaParse.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}