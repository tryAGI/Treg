#nullable enable

namespace Treg
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Billing Get<br/>
        /// The org's billing state: whether top-ups are available at all on this deployment, whether<br/>
        /// there's a Stripe customer and a saved card, the auto-top-up policy + why it's off if it is, and how<br/>
        /// much of this month's automatic cap has been used.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> BillingGetAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Billing Get<br/>
        /// The org's billing state: whether top-ups are available at all on this deployment, whether<br/>
        /// there's a Stripe customer and a saved card, the auto-top-up policy + why it's off if it is, and how<br/>
        /// much of this month's automatic cap has been used.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> BillingGetAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}