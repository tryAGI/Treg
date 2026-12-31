#nullable enable

namespace Treg
{
    public partial interface ICatalogClient
    {
        /// <summary>
        /// Catalog Endpoint<br/>
        /// Open: everything about ONE endpoint — the INSPECT half of the loop.<br/>
        /// Deliberately one round-trip: params, cost, the sibling providers offering the same capability<br/>
        /// (so a price/verification comparison needs no second call), a paste-ready `call_template`, and the<br/>
        /// captured example response inline — an agent shouldn't have to fetch /catalog/examples to learn<br/>
        /// the response shape it is about to parse.
        /// </summary>
        /// <param name="endpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.CatalogToolDetails> CatalogEndpointAsync(
            string endpointId,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Catalog Endpoint<br/>
        /// Open: everything about ONE endpoint — the INSPECT half of the loop.<br/>
        /// Deliberately one round-trip: params, cost, the sibling providers offering the same capability<br/>
        /// (so a price/verification comparison needs no second call), a paste-ready `call_template`, and the<br/>
        /// captured example response inline — an agent shouldn't have to fetch /catalog/examples to learn<br/>
        /// the response shape it is about to parse.
        /// </summary>
        /// <param name="endpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::Treg.CatalogToolDetails>> CatalogEndpointAsResponseAsync(
            string endpointId,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}