
#nullable enable

namespace Treg
{
    public partial class CatalogClient
    {


        private static readonly global::Treg.EndPointSecurityRequirement s_CatalogSearchSecurityRequirement0 =
            new global::Treg.EndPointSecurityRequirement
            {
                Authorizations = new global::Treg.EndPointAuthorizationRequirement[]
                {                    new global::Treg.EndPointAuthorizationRequirement
                    {
                        Type = "ApiKey",
                        SchemeId = "ApikeyXTregToken",
                        Location = "Header",
                        Name = "X-Treg-Token",
                        FriendlyName = "ApiKeyInHeader",
                    },
                },
            };
        private static readonly global::Treg.EndPointSecurityRequirement[] s_CatalogSearchSecurityRequirements =
            new global::Treg.EndPointSecurityRequirement[]
            {                s_CatalogSearchSecurityRequirement0,
            };
        partial void PrepareCatalogSearchArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string? q,
            ref int? limit,
            int? addedWithinDays,
            ref string? sort,
            ref string? engine,
            ref bool? free);
        partial void PrepareCatalogSearchRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string? q,
            int? limit,
            int? addedWithinDays,
            string? sort,
            string? engine,
            bool? free);
        partial void ProcessCatalogSearchResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCatalogSearchResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Catalog Search<br/>
        /// Open: free-text search across the whole catalog — the DISCOVER half of the loop.<br/>
        /// An agent that knows what it wants ("tiktok comments") shouldn't have to guess which platform<br/>
        /// shelf hides it. Ranking is plain token matching (see `catalog_store.search`) so results are<br/>
        /// reproducible and explainable; equal scores — the common case, not the edge — then break on what<br/>
        /// treg has MEASURED and on price, so the cut stops being file order. `hints` carries the next<br/>
        /// command, since finding the endpoint is never the goal — inspecting or calling it is.<br/>
        /// `added_within_days` and `sort=newest` (catalog.md "`added`") list recently added tools, with or<br/>
        /// without words; absent, this route answers exactly as it did before them.<br/>
        /// `engine=agent` answers with the search an agent's `catalog_search` gets (the same use case, the<br/>
        /// judged answer where it runs, the same records), in this route's row shape: the CLI's search.<br/>
        /// Absent, the route is the plain keyword search it always was.<br/>
        /// The header `X-Treg-Task`, percent-encoded, may carry one sentence on the whole job, which an<br/>
        /// agent's search uses to pick the skill it names (`skill_suggestion.suggest`). A header, because a<br/>
        /// URL is written to access logs.<br/>
        /// `free` keeps only the tools a caller may try at no cost (`search_app.free_page`), with or<br/>
        /// without words. Whatever the page, a row the caller may call with `:free` carries `daily_free`<br/>
        /// (`daily_free.offers`).
        /// </summary>
        /// <param name="q"></param>
        /// <param name="limit">
        /// Default Value: 25
        /// </param>
        /// <param name="addedWithinDays"></param>
        /// <param name="sort"></param>
        /// <param name="engine"></param>
        /// <param name="free">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Treg.CatalogSearchAnswer> CatalogSearchAsync(
            string? q = default,
            int? limit = default,
            int? addedWithinDays = default,
            string? sort = default,
            string? engine = default,
            bool? free = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CatalogSearchAsResponseAsync(
                q: q,
                limit: limit,
                addedWithinDays: addedWithinDays,
                sort: sort,
                engine: engine,
                free: free,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Catalog Search<br/>
        /// Open: free-text search across the whole catalog — the DISCOVER half of the loop.<br/>
        /// An agent that knows what it wants ("tiktok comments") shouldn't have to guess which platform<br/>
        /// shelf hides it. Ranking is plain token matching (see `catalog_store.search`) so results are<br/>
        /// reproducible and explainable; equal scores — the common case, not the edge — then break on what<br/>
        /// treg has MEASURED and on price, so the cut stops being file order. `hints` carries the next<br/>
        /// command, since finding the endpoint is never the goal — inspecting or calling it is.<br/>
        /// `added_within_days` and `sort=newest` (catalog.md "`added`") list recently added tools, with or<br/>
        /// without words; absent, this route answers exactly as it did before them.<br/>
        /// `engine=agent` answers with the search an agent's `catalog_search` gets (the same use case, the<br/>
        /// judged answer where it runs, the same records), in this route's row shape: the CLI's search.<br/>
        /// Absent, the route is the plain keyword search it always was.<br/>
        /// The header `X-Treg-Task`, percent-encoded, may carry one sentence on the whole job, which an<br/>
        /// agent's search uses to pick the skill it names (`skill_suggestion.suggest`). A header, because a<br/>
        /// URL is written to access logs.<br/>
        /// `free` keeps only the tools a caller may try at no cost (`search_app.free_page`), with or<br/>
        /// without words. Whatever the page, a row the caller may call with `:free` carries `daily_free`<br/>
        /// (`daily_free.offers`).
        /// </summary>
        /// <param name="q"></param>
        /// <param name="limit">
        /// Default Value: 25
        /// </param>
        /// <param name="addedWithinDays"></param>
        /// <param name="sort"></param>
        /// <param name="engine"></param>
        /// <param name="free">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::Treg.CatalogSearchAnswer>> CatalogSearchAsResponseAsync(
            string? q = default,
            int? limit = default,
            int? addedWithinDays = default,
            string? sort = default,
            string? engine = default,
            bool? free = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareCatalogSearchArguments(
                httpClient: HttpClient,
                q: ref q,
                limit: ref limit,
                addedWithinDays: addedWithinDays,
                sort: ref sort,
                engine: ref engine,
                free: ref free);


            var __authorizations = global::Treg.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CatalogSearchSecurityRequirements,
                operationName: "CatalogSearchAsync");

            using var __timeoutCancellationTokenSource = global::Treg.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Treg.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Treg.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Treg.PathBuilder(
                                path: "/catalog/search",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddOptionalParameter("q", q)
                                .AddOptionalParameter("limit", limit?.ToString())
                                .AddOptionalParameter("added_within_days", addedWithinDays?.ToString())
                                .AddOptionalParameter("sort", sort)
                                .AddOptionalParameter("engine", engine)
                                .AddOptionalParameter("free", free?.ToString().ToLowerInvariant())
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Treg.AutoSDKRequestOptionsSupport.AppendQueryParameters(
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
                global::Treg.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCatalogSearchRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    q: q,
                    limit: limit,
                    addedWithinDays: addedWithinDays,
                    sort: sort,
                    engine: engine,
                    free: free);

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
                    await global::Treg.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Treg.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CatalogSearch",
                                methodName: "CatalogSearchAsync",
                                pathTemplate: "\"/catalog/search\"",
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
                completionOption: global::Treg.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Treg.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Treg.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Treg.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CatalogSearch",
                                methodName: "CatalogSearchAsync",
                                pathTemplate: "\"/catalog/search\"",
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
                        await global::Treg.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                            await global::Treg.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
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
                        global::Treg.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Treg.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Treg.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Treg.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CatalogSearch",
                                methodName: "CatalogSearchAsync",
                                pathTemplate: "\"/catalog/search\"",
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
                        await global::Treg.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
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
                ProcessCatalogSearchResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Treg.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Treg.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CatalogSearch",
                                methodName: "CatalogSearchAsync",
                                pathTemplate: "\"/catalog/search\"",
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
                    await global::Treg.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Treg.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "CatalogSearch",
                                methodName: "CatalogSearchAsync",
                                pathTemplate: "\"/catalog/search\"",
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
                                global::Treg.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::Treg.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::Treg.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::Treg.ApiException<global::Treg.HTTPValidationError>.Create(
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
                                ProcessCatalogSearchResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Treg.CatalogSearchAnswer.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Treg.AutoSDKHttpResponse<global::Treg.CatalogSearchAnswer>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Treg.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Treg.ApiException.Create(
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

                                    var __value = await global::Treg.CatalogSearchAnswer.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Treg.AutoSDKHttpResponse<global::Treg.CatalogSearchAnswer>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Treg.AutoSDKHttpResponse.CreateHeaders(__response),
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

                                    throw global::Treg.ApiException.Create(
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