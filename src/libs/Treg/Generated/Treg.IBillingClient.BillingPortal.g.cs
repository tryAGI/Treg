#nullable enable

namespace Treg
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Billing Portal<br/>
        /// A one-time link into Stripe's hosted billing portal — card, billing address, tax ID, and the<br/>
        /// full invoice archive. 422 until the team has a Stripe customer, which it gets on its first<br/>
        /// payment; `billing_state`'s `portal` flag is what the UI hides the button on.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> BillingPortalAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Billing Portal<br/>
        /// A one-time link into Stripe's hosted billing portal — card, billing address, tax ID, and the<br/>
        /// full invoice archive. 422 until the team has a Stripe customer, which it gets on its first<br/>
        /// payment; `billing_state`'s `portal` flag is what the UI hides the button on.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> BillingPortalAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}