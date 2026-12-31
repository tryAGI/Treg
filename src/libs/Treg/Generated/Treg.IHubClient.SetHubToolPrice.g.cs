#nullable enable

namespace Treg
{
    public partial interface IHubClient
    {
        /// <summary>
        /// Set Hub Tool Price<br/>
        /// Change the seller's price and/or the listing switches of the newest live version; applies<br/>
        /// to later runs, no version bump. The reply carries exactly the fields that were set.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetHubToolPriceAsync(
            string toolId,

            global::Treg.PriceIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Hub Tool Price<br/>
        /// Change the seller's price and/or the listing switches of the newest live version; applies<br/>
        /// to later runs, no version bump. The reply carries exactly the fields that were set.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetHubToolPriceAsResponseAsync(
            string toolId,

            global::Treg.PriceIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Hub Tool Price<br/>
        /// Change the seller's price and/or the listing switches of the newest live version; applies<br/>
        /// to later runs, no version bump. The reply carries exactly the fields that were set.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="priceUsd"></param>
        /// <param name="listed"></param>
        /// <param name="publicLog"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetHubToolPriceAsync(
            string toolId,
            string? xTregOrg = default,
            double? priceUsd = default,
            bool? listed = default,
            bool? publicLog = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}