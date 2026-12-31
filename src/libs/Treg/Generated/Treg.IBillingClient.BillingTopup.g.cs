#nullable enable

namespace Treg
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Billing Topup<br/>
        /// Start a hosted Stripe Checkout for a one-off top-up and return its URL.<br/>
        /// Returns a URL, not a credit: the balance moves when Stripe's webhook says the payment succeeded<br/>
        /// (see billing.py). Nothing about this response — including a payer who "completes" the success<br/>
        /// redirect by hand — can create balance.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> BillingTopupAsync(

            global::Treg.TopupIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Billing Topup<br/>
        /// Start a hosted Stripe Checkout for a one-off top-up and return its URL.<br/>
        /// Returns a URL, not a credit: the balance moves when Stripe's webhook says the payment succeeded<br/>
        /// (see billing.py). Nothing about this response — including a payer who "completes" the success<br/>
        /// redirect by hand — can create balance.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> BillingTopupAsResponseAsync(

            global::Treg.TopupIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Billing Topup<br/>
        /// Start a hosted Stripe Checkout for a one-off top-up and return its URL.<br/>
        /// Returns a URL, not a credit: the balance moves when Stripe's webhook says the payment succeeded<br/>
        /// (see billing.py). Nothing about this response — including a payer who "completes" the success<br/>
        /// redirect by hand — can create balance.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="amountUsd"></param>
        /// <param name="checkoutSource"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> BillingTopupAsync(
            string? xTregOrg = default,
            double? amountUsd = default,
            string? checkoutSource = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}