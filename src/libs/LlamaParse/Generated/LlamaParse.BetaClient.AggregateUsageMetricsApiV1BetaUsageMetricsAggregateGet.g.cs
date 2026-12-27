
#nullable enable

namespace LlamaParse
{
    public partial class BetaClient
    {


        private static readonly global::LlamaParse.EndPointSecurityRequirement s_AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetSecurityRequirement0 =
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
        private static readonly global::LlamaParse.EndPointSecurityRequirement[] s_AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetSecurityRequirements =
            new global::LlamaParse.EndPointSecurityRequirement[]
            {                s_AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetSecurityRequirement0,
            };
        partial void PrepareAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Collections.Generic.IList<global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem> groupBy,
            ref global::System.Guid organizationId,
            global::System.Guid? projectId,
            global::System.Collections.Generic.IList<global::System.Guid>? projectIds,
            ref string? userId,
            global::System.Collections.Generic.IList<string>? eventTypes,
            global::System.Collections.Generic.IList<string>? days,
            ref string? dayOnOrBefore,
            ref string? dayOnOrAfter,
            ref string? eventAggregationType,
            ref string? eventAggregationKey,
            double? creditsConsumedGreaterThanOrEqual,
            ref string? session);
        partial void PrepareAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::System.Collections.Generic.IList<global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem> groupBy,
            global::System.Guid organizationId,
            global::System.Guid? projectId,
            global::System.Collections.Generic.IList<global::System.Guid>? projectIds,
            string? userId,
            global::System.Collections.Generic.IList<string>? eventTypes,
            global::System.Collections.Generic.IList<string>? days,
            string? dayOnOrBefore,
            string? dayOnOrAfter,
            string? eventAggregationType,
            string? eventAggregationKey,
            double? creditsConsumedGreaterThanOrEqual,
            string? session);
        partial void ProcessAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Aggregate Usage Metrics<br/>
        /// Aggregate usage metrics using the same filters as the regular list endpoint.<br/>
        /// The authenticated organization is always applied as a filter.
        /// </summary>
        /// <param name="groupBy">
        /// Dimensions to group by: day, project_id, event_type, tier.
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="projectId">
        /// Filter by project ID
        /// </param>
        /// <param name="projectIds">
        /// Filter by specific project IDs. Maximum 100.
        /// </param>
        /// <param name="userId">
        /// Filter by user ID
        /// </param>
        /// <param name="eventTypes">
        /// Filter by event types
        /// </param>
        /// <param name="days">
        /// Filter by specific days (YYYY-MM-DD)
        /// </param>
        /// <param name="dayOnOrBefore">
        /// Filter by days on or before this date (YYYY-MM-DD)
        /// </param>
        /// <param name="dayOnOrAfter">
        /// Filter by days on or after this date (YYYY-MM-DD)
        /// </param>
        /// <param name="eventAggregationType">
        /// Filter by event aggregation type
        /// </param>
        /// <param name="eventAggregationKey">
        /// Filter by event aggregation key
        /// </param>
        /// <param name="creditsConsumedGreaterThanOrEqual">
        /// Filter by credits consumed greater than or equal to this value
        /// </param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::LlamaParse.UsageMetricAggregateResponse> AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsync(
            global::System.Collections.Generic.IList<global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem> groupBy,
            global::System.Guid organizationId,
            global::System.Guid? projectId = default,
            global::System.Collections.Generic.IList<global::System.Guid>? projectIds = default,
            string? userId = default,
            global::System.Collections.Generic.IList<string>? eventTypes = default,
            global::System.Collections.Generic.IList<string>? days = default,
            string? dayOnOrBefore = default,
            string? dayOnOrAfter = default,
            string? eventAggregationType = default,
            string? eventAggregationKey = default,
            double? creditsConsumedGreaterThanOrEqual = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsResponseAsync(
                groupBy: groupBy,
                organizationId: organizationId,
                projectId: projectId,
                projectIds: projectIds,
                userId: userId,
                eventTypes: eventTypes,
                days: days,
                dayOnOrBefore: dayOnOrBefore,
                dayOnOrAfter: dayOnOrAfter,
                eventAggregationType: eventAggregationType,
                eventAggregationKey: eventAggregationKey,
                creditsConsumedGreaterThanOrEqual: creditsConsumedGreaterThanOrEqual,
                session: session,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Aggregate Usage Metrics<br/>
        /// Aggregate usage metrics using the same filters as the regular list endpoint.<br/>
        /// The authenticated organization is always applied as a filter.
        /// </summary>
        /// <param name="groupBy">
        /// Dimensions to group by: day, project_id, event_type, tier.
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="projectId">
        /// Filter by project ID
        /// </param>
        /// <param name="projectIds">
        /// Filter by specific project IDs. Maximum 100.
        /// </param>
        /// <param name="userId">
        /// Filter by user ID
        /// </param>
        /// <param name="eventTypes">
        /// Filter by event types
        /// </param>
        /// <param name="days">
        /// Filter by specific days (YYYY-MM-DD)
        /// </param>
        /// <param name="dayOnOrBefore">
        /// Filter by days on or before this date (YYYY-MM-DD)
        /// </param>
        /// <param name="dayOnOrAfter">
        /// Filter by days on or after this date (YYYY-MM-DD)
        /// </param>
        /// <param name="eventAggregationType">
        /// Filter by event aggregation type
        /// </param>
        /// <param name="eventAggregationKey">
        /// Filter by event aggregation key
        /// </param>
        /// <param name="creditsConsumedGreaterThanOrEqual">
        /// Filter by credits consumed greater than or equal to this value
        /// </param>
        /// <param name="session"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LlamaParse.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.UsageMetricAggregateResponse>> AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsResponseAsync(
            global::System.Collections.Generic.IList<global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem> groupBy,
            global::System.Guid organizationId,
            global::System.Guid? projectId = default,
            global::System.Collections.Generic.IList<global::System.Guid>? projectIds = default,
            string? userId = default,
            global::System.Collections.Generic.IList<string>? eventTypes = default,
            global::System.Collections.Generic.IList<string>? days = default,
            string? dayOnOrBefore = default,
            string? dayOnOrAfter = default,
            string? eventAggregationType = default,
            string? eventAggregationKey = default,
            double? creditsConsumedGreaterThanOrEqual = default,
            string? session = default,
            global::LlamaParse.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetArguments(
                httpClient: HttpClient,
                groupBy: groupBy,
                organizationId: ref organizationId,
                projectId: projectId,
                projectIds: projectIds,
                userId: ref userId,
                eventTypes: eventTypes,
                days: days,
                dayOnOrBefore: ref dayOnOrBefore,
                dayOnOrAfter: ref dayOnOrAfter,
                eventAggregationType: ref eventAggregationType,
                eventAggregationKey: ref eventAggregationKey,
                creditsConsumedGreaterThanOrEqual: creditsConsumedGreaterThanOrEqual,
                session: ref session);


            var __authorizations = global::LlamaParse.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetSecurityRequirements,
                operationName: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsync");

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
                                path: "/api/v1/beta/usage-metrics/aggregate",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddRequiredParameter("group_by", groupBy, selector: static x => x.ToValueString(), delimiter: ",", explode: true)
                                .AddRequiredParameter("organization_id", organizationId.ToString() ?? throw new global::System.InvalidOperationException("A required query parameter returned null from ToString()."))
                                .AddOptionalParameter("project_id", projectId?.ToString())
                                .AddOptionalParameter("project_ids", projectIds, selector: static x => x.ToString() ?? throw new global::System.InvalidOperationException("A required query parameter returned null from ToString()."), delimiter: ",", explode: true)
                                .AddOptionalParameter("user_id", userId)
                                .AddOptionalParameter("event_types", eventTypes, delimiter: ",", explode: true)
                                .AddOptionalParameter("days", days, delimiter: ",", explode: true)
                                .AddOptionalParameter("day_on_or_before", dayOnOrBefore)
                                .AddOptionalParameter("day_on_or_after", dayOnOrAfter)
                                .AddOptionalParameter("event_aggregation_type", eventAggregationType)
                                .AddOptionalParameter("event_aggregation_key", eventAggregationKey)
                                .AddOptionalParameter("credits_consumed_greater_than_or_equal", creditsConsumedGreaterThanOrEqual?.ToString())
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
                PrepareAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    groupBy: groupBy,
                    organizationId: organizationId,
                    projectId: projectId,
                    projectIds: projectIds,
                    userId: userId,
                    eventTypes: eventTypes,
                    days: days,
                    dayOnOrBefore: dayOnOrBefore,
                    dayOnOrAfter: dayOnOrAfter,
                    eventAggregationType: eventAggregationType,
                    eventAggregationKey: eventAggregationKey,
                    creditsConsumedGreaterThanOrEqual: creditsConsumedGreaterThanOrEqual,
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
                                operationId: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGet",
                                methodName: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsync",
                                pathTemplate: "\"/api/v1/beta/usage-metrics/aggregate\"",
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
                                operationId: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGet",
                                methodName: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsync",
                                pathTemplate: "\"/api/v1/beta/usage-metrics/aggregate\"",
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
                                operationId: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGet",
                                methodName: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsync",
                                pathTemplate: "\"/api/v1/beta/usage-metrics/aggregate\"",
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
                ProcessAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::LlamaParse.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::LlamaParse.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGet",
                                methodName: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsync",
                                pathTemplate: "\"/api/v1/beta/usage-metrics/aggregate\"",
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
                                operationId: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGet",
                                methodName: "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetAsync",
                                pathTemplate: "\"/api/v1/beta/usage-metrics/aggregate\"",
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
                                ProcessAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::LlamaParse.UsageMetricAggregateResponse.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.UsageMetricAggregateResponse>(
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

                                    var __value = await global::LlamaParse.UsageMetricAggregateResponse.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::LlamaParse.AutoSDKHttpResponse<global::LlamaParse.UsageMetricAggregateResponse>(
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