#nullable enable

namespace Treg
{
    public partial interface ICatalogClient
    {
        /// <summary>
        /// Catalog Platforms<br/>
        /// Open: the platform shelves of the endpoint catalog, busiest first, and the display name of<br/>
        /// every vendor on them (the /search page's pile is one tile per vendor).
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CatalogPlatformsAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Catalog Platforms<br/>
        /// Open: the platform shelves of the endpoint catalog, busiest first, and the display name of<br/>
        /// every vendor on them (the /search page's pile is one tile per vendor).
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CatalogPlatformsAsResponseAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}