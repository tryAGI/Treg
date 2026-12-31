#nullable enable

namespace Treg
{
    public partial interface ICatalogClient
    {
        /// <summary>
        /// Catalog Provider<br/>
        /// Open: every tool one provider serves, filed by platform. A tool that is one of several<br/>
        /// providers doing the same capability on its platform (`Catalog.compared`) carries `compare`: the capability, its<br/>
        /// URL key and how many providers do it, so a page listing a provider's tools can link to the<br/>
        /// comparison. Plumbing is listed, tagged by `kind`.
        /// </summary>
        /// <param name="service"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CatalogProviderAsync(
            string service,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Catalog Provider<br/>
        /// Open: every tool one provider serves, filed by platform. A tool that is one of several<br/>
        /// providers doing the same capability on its platform (`Catalog.compared`) carries `compare`: the capability, its<br/>
        /// URL key and how many providers do it, so a page listing a provider's tools can link to the<br/>
        /// comparison. Plumbing is listed, tagged by `kind`.
        /// </summary>
        /// <param name="service"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CatalogProviderAsResponseAsync(
            string service,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}