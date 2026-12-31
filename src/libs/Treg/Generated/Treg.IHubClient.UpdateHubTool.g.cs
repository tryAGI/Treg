#nullable enable

namespace Treg
{
    public partial interface IHubClient
    {
        /// <summary>
        /// Update Hub Tool<br/>
        /// A new version of an existing tool of yours (the same body as POST). The newest live<br/>
        /// version serves by default; `&lt;id&gt;@N` pins an older one for 30 days after a newer one lands.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateHubToolAsync(
            string toolId,

            global::Treg.PublishIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Hub Tool<br/>
        /// A new version of an existing tool of yours (the same body as POST). The newest live<br/>
        /// version serves by default; `&lt;id&gt;@N` pins an older one for 30 days after a newer one lands.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> UpdateHubToolAsResponseAsync(
            string toolId,

            global::Treg.PublishIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Hub Tool<br/>
        /// A new version of an existing tool of yours (the same body as POST). The newest live<br/>
        /// version serves by default; `&lt;id&gt;@N` pins an older one for 30 days after a newer one lands.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="manifest"></param>
        /// <param name="script"></param>
        /// <param name="check"></param>
        /// <param name="readme"></param>
        /// <param name="data"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateHubToolAsync(
            string toolId,
            object manifest,
            object check,
            string readme,
            string? xTregOrg = default,
            string? script = default,
            string? data = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}