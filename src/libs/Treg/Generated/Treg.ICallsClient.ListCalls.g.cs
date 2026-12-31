#nullable enable

namespace Treg
{
    public partial interface ICallsClient
    {
        /// <summary>
        /// List Calls<br/>
        /// This team's recent calls. `days` windows it and `before_id` pages backwards — a builder<br/>
        /// reconciling a month cannot do it through a newest-first limit alone.<br/>
        /// Analytics, NOT an invoice: these rows are written fire-and-forget and the queue sheds them under<br/>
        /// load. Money comes from `/orgs/{id}/usage/by-tag`, which reads the ledger. A page is up to 500<br/>
        /// whole rows scattered over the audit table, so it reads like a dashboard report: on the replica<br/>
        /// when one is configured, behind the report gate (`429 report_busy` with `Retry-After`).<br/>
        /// With `X-Treg-End-User`, only the calls made as that end user, of the last 7 days.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="days"></param>
        /// <param name="beforeId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ListCallsAsync(
            int? limit = default,
            int? days = default,
            int? beforeId = default,
            int? apiKeyId = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Calls<br/>
        /// This team's recent calls. `days` windows it and `before_id` pages backwards — a builder<br/>
        /// reconciling a month cannot do it through a newest-first limit alone.<br/>
        /// Analytics, NOT an invoice: these rows are written fire-and-forget and the queue sheds them under<br/>
        /// load. Money comes from `/orgs/{id}/usage/by-tag`, which reads the ledger. A page is up to 500<br/>
        /// whole rows scattered over the audit table, so it reads like a dashboard report: on the replica<br/>
        /// when one is configured, behind the report gate (`429 report_busy` with `Retry-After`).<br/>
        /// With `X-Treg-End-User`, only the calls made as that end user, of the last 7 days.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="days"></param>
        /// <param name="beforeId"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ListCallsAsResponseAsync(
            int? limit = default,
            int? days = default,
            int? beforeId = default,
            int? apiKeyId = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}