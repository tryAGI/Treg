#nullable enable

namespace Treg
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Billing Autotopup<br/>
        /// Set the org's auto-top-up policy (and record consent when enabling).<br/>
        /// Enabling without a card on file is not an error — the preferences and the consent are stored and a<br/>
        /// Stripe-hosted card-capture URL comes back in `setup_url`. Finishing that page fires<br/>
        /// `setup_intent.succeeded`, which saves the payment method and arms the policy. That ordering is<br/>
        /// deliberate: consent is recorded against the numbers the human saw, before any card exists.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> BillingAutotopupAsync(

            global::Treg.AutoTopupIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Billing Autotopup<br/>
        /// Set the org's auto-top-up policy (and record consent when enabling).<br/>
        /// Enabling without a card on file is not an error — the preferences and the consent are stored and a<br/>
        /// Stripe-hosted card-capture URL comes back in `setup_url`. Finishing that page fires<br/>
        /// `setup_intent.succeeded`, which saves the payment method and arms the policy. That ordering is<br/>
        /// deliberate: consent is recorded against the numbers the human saw, before any card exists.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> BillingAutotopupAsResponseAsync(

            global::Treg.AutoTopupIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Billing Autotopup<br/>
        /// Set the org's auto-top-up policy (and record consent when enabling).<br/>
        /// Enabling without a card on file is not an error — the preferences and the consent are stored and a<br/>
        /// Stripe-hosted card-capture URL comes back in `setup_url`. Finishing that page fires<br/>
        /// `setup_intent.succeeded`, which saves the payment method and arms the policy. That ordering is<br/>
        /// deliberate: consent is recorded against the numbers the human saw, before any card exists.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="enabled"></param>
        /// <param name="thresholdUsd"></param>
        /// <param name="amountUsd"></param>
        /// <param name="monthlyCapUsd"></param>
        /// <param name="perHour"></param>
        /// <param name="setupUrl">
        /// Default Value: true
        /// </param>
        /// <param name="consent">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> BillingAutotopupAsync(
            bool enabled,
            string? xTregOrg = default,
            double? thresholdUsd = default,
            double? amountUsd = default,
            double? monthlyCapUsd = default,
            int? perHour = default,
            bool? setupUrl = default,
            bool? consent = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}