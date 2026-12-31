#nullable enable

namespace Treg
{
    public partial interface IHubClient
    {
        /// <summary>
        /// Get Hub Tool<br/>
        /// One version, the newest unless the id carries `@N`. Any status: the maker sees their own<br/>
        /// unchecked and failed versions; other teams see only live ones (the public page is phase 7).
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetHubToolAsync(
            string toolId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Hub Tool<br/>
        /// One version, the newest unless the id carries `@N`. Any status: the maker sees their own<br/>
        /// unchecked and failed versions; other teams see only live ones (the public page is phase 7).
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> GetHubToolAsResponseAsync(
            string toolId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}