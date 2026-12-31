#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Usage By Tag<br/>
        /// What each value of one tag consumed — the numbers a reselling builder invoices from.<br/>
        /// MONEY COMES FROM THE LEDGER, never from `CallRecord`. Audit rows are fire-and-forget and the queue<br/>
        /// sheds them under load, which is precisely the traffic a successful builder generates; an invoice<br/>
        /// built on them would under-bill silently and unrecoverably. Call COUNTS come from the audit table,<br/>
        /// where losing a row costs a slightly low count and nothing else.<br/>
        /// `unattributed` is reported explicitly rather than dropped. A builder reconciling this against their<br/>
        /// own ledger has to see the spend they cannot attribute to anyone — silently omitting it is how the<br/>
        /// two sets of books stop agreeing without anybody noticing.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="key"></param>
        /// <param name="days">
        /// Default Value: 30
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> UsageByTagAsync(
            int orgId,
            string? key = default,
            int? days = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Usage By Tag<br/>
        /// What each value of one tag consumed — the numbers a reselling builder invoices from.<br/>
        /// MONEY COMES FROM THE LEDGER, never from `CallRecord`. Audit rows are fire-and-forget and the queue<br/>
        /// sheds them under load, which is precisely the traffic a successful builder generates; an invoice<br/>
        /// built on them would under-bill silently and unrecoverably. Call COUNTS come from the audit table,<br/>
        /// where losing a row costs a slightly low count and nothing else.<br/>
        /// `unattributed` is reported explicitly rather than dropped. A builder reconciling this against their<br/>
        /// own ledger has to see the spend they cannot attribute to anyone — silently omitting it is how the<br/>
        /// two sets of books stop agreeing without anybody noticing.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="key"></param>
        /// <param name="days">
        /// Default Value: 30
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> UsageByTagAsResponseAsync(
            int orgId,
            string? key = default,
            int? days = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}