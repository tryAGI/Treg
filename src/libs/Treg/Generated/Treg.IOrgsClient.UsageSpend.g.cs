#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Usage Spend<br/>
        /// The team's billed spend between two UTC days (`from`..`to`, YYYY-MM-DD; default the last 30<br/>
        /// days), bucketed by day, week or month and stacked by API key or, within one provider, by tool<br/>
        /// (admin/owner). Read only from the daily spend rollup, never the ledger or the audit table, so<br/>
        /// the range starts no earlier than the rollup's `history_from`. `ready` is false, with no<br/>
        /// numbers, until the rollup has caught up once.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="group">
        /// Default Value: day
        /// </param>
        /// <param name="key"></param>
        /// <param name="provider"></param>
        /// <param name="stack">
        /// Default Value: key
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> UsageSpendAsync(
            int orgId,
            string? from = default,
            string? to = default,
            string? group = default,
            int? key = default,
            string? provider = default,
            string? stack = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Usage Spend<br/>
        /// The team's billed spend between two UTC days (`from`..`to`, YYYY-MM-DD; default the last 30<br/>
        /// days), bucketed by day, week or month and stacked by API key or, within one provider, by tool<br/>
        /// (admin/owner). Read only from the daily spend rollup, never the ledger or the audit table, so<br/>
        /// the range starts no earlier than the rollup's `history_from`. `ready` is false, with no<br/>
        /// numbers, until the rollup has caught up once.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="group">
        /// Default Value: day
        /// </param>
        /// <param name="key"></param>
        /// <param name="provider"></param>
        /// <param name="stack">
        /// Default Value: key
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> UsageSpendAsResponseAsync(
            int orgId,
            string? from = default,
            string? to = default,
            string? group = default,
            int? key = default,
            string? provider = default,
            string? stack = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}