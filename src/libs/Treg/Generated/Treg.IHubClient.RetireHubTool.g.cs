#nullable enable

namespace Treg
{
    public partial interface IHubClient
    {
        /// <summary>
        /// Retire Hub Tool<br/>
        /// Retire every version of one of your team's tools: off the call road at once, the rows kept<br/>
        /// (earnings and run history stay readable).
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> RetireHubToolAsync(
            string toolId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Retire Hub Tool<br/>
        /// Retire every version of one of your team's tools: off the call road at once, the rows kept<br/>
        /// (earnings and run history stay readable).
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> RetireHubToolAsResponseAsync(
            string toolId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}