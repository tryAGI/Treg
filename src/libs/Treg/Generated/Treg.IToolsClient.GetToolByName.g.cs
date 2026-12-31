#nullable enable

namespace Treg
{
    public partial interface IToolsClient
    {
        /// <summary>
        /// Get Tool By Name<br/>
        /// Name-keyed lookup so shareable detail URLs (/app/tools/&lt;name&gt;) resolve without an id.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetToolByNameAsync(
            string name,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Tool By Name<br/>
        /// Name-keyed lookup so shareable detail URLs (/app/tools/&lt;name&gt;) resolve without an id.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> GetToolByNameAsResponseAsync(
            string name,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}