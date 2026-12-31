#nullable enable

namespace Treg
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Billing History<br/>
        /// This team's paged top-ups and SSO invoices, newest first, with document links.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 24
        /// </param>
        /// <param name="kind">
        /// Default Value: all
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> BillingHistoryAsync(
            int? limit = default,
            string? kind = default,
            string? cursor = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Billing History<br/>
        /// This team's paged top-ups and SSO invoices, newest first, with document links.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 24
        /// </param>
        /// <param name="kind">
        /// Default Value: all
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> BillingHistoryAsResponseAsync(
            int? limit = default,
            string? kind = default,
            string? cursor = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}