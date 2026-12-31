#nullable enable

namespace Treg
{
    public partial interface IComparisonsClient
    {
        /// <summary>
        /// Next Comparison<br/>
        /// Compatibility endpoint for older clients. Always returns an empty 204 response.
        /// </summary>
        /// <param name="compact">
        /// Default Value: false
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task NextComparisonAsync(
            bool? compact = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Next Comparison<br/>
        /// Compatibility endpoint for older clients. Always returns an empty 204 response.
        /// </summary>
        /// <param name="compact">
        /// Default Value: false
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse> NextComparisonAsResponseAsync(
            bool? compact = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}