#nullable enable

namespace Treg
{
    public partial interface IConnectionsClient
    {
        /// <summary>
        /// Connection Resources<br/>
        /// What this connection can act on — GSC sites, and later GA properties / Ads accounts.<br/>
        /// Live-fetched rather than stored: the answer changes when the user gains or loses access<br/>
        /// upstream, and a stale picker is worse than no picker.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ConnectionResourcesAsync(
            int secretId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Connection Resources<br/>
        /// What this connection can act on — GSC sites, and later GA properties / Ads accounts.<br/>
        /// Live-fetched rather than stored: the answer changes when the user gains or loses access<br/>
        /// upstream, and a stale picker is worse than no picker.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ConnectionResourcesAsResponseAsync(
            int secretId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}