#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Org Balance<br/>
        /// The org's prepaid balance. Amounts are integer micro-USD (`*_micro`) with a display-only USD<br/>
        /// twin — never compute against the USD field (see domain/money on why money is integers here).<br/>
        /// **Two audiences, one route.** Any MEMBER sees the figure and the in-flight holds: they are the<br/>
        /// ones spending it, every agent is told to run `treg balance` after a call, and a 402 already hands<br/>
        /// them `balance_micro` anyway — refusing the same number here while shipping it in an error was<br/>
        /// incoherent. The FUNDING DETAIL is admin+: the credit blocks (what was bought, when, what is left<br/>
        /// of each) and the ledger, which together are the org's purchase history, not its wallet.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.BalanceSummary> OrgBalanceAsync(
            int orgId,
            int? limit = default,
            int? offset = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Org Balance<br/>
        /// The org's prepaid balance. Amounts are integer micro-USD (`*_micro`) with a display-only USD<br/>
        /// twin — never compute against the USD field (see domain/money on why money is integers here).<br/>
        /// **Two audiences, one route.** Any MEMBER sees the figure and the in-flight holds: they are the<br/>
        /// ones spending it, every agent is told to run `treg balance` after a call, and a 402 already hands<br/>
        /// them `balance_micro` anyway — refusing the same number here while shipping it in an error was<br/>
        /// incoherent. The FUNDING DETAIL is admin+: the credit blocks (what was bought, when, what is left<br/>
        /// of each) and the ledger, which together are the org's purchase history, not its wallet.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="limit">
        /// Default Value: 20
        /// </param>
        /// <param name="offset">
        /// Default Value: 0
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::Treg.BalanceSummary>> OrgBalanceAsResponseAsync(
            int orgId,
            int? limit = default,
            int? offset = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}