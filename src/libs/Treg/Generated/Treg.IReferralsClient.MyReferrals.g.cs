#nullable enable

namespace Treg
{
    public partial interface IReferralsClient
    {
        /// <summary>
        /// My Referrals<br/>
        /// This person's referral link and everyone who has used it.<br/>
        /// Also runs the payout sweep, scoped to this user. There is no scheduler in treg, so the two<br/>
        /// trigger points are any top-up (`billing._credit`) and this page — which means someone checking<br/>
        /// whether their reward has landed is the one who makes it land. That is the same lazy,<br/>
        /// caller-pays-for-their-own-cleanup bargain as `ledger.reap_stale_holds`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> MyReferralsAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// My Referrals<br/>
        /// This person's referral link and everyone who has used it.<br/>
        /// Also runs the payout sweep, scoped to this user. There is no scheduler in treg, so the two<br/>
        /// trigger points are any top-up (`billing._credit`) and this page — which means someone checking<br/>
        /// whether their reward has landed is the one who makes it land. That is the same lazy,<br/>
        /// caller-pays-for-their-own-cleanup bargain as `ledger.reap_stale_holds`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> MyReferralsAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}