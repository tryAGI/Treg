#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// List Observed Agents<br/>
        /// The agents ALREADY running under members' own tokens, discovered from traffic: one row per<br/>
        /// (member, runtime) seen in the last 30 days, e.g. "sam@… / claude-code". The zero-setup half<br/>
        /// of the agents story — nobody mints anything, the roster fills itself from `CallRecord.client`<br/>
        /// (and RunRecord). Self-reported attribution, not authentication, which is why this view only<br/>
        /// informs; scoping one for real = mint it a token ("Scope this agent" in the dashboard).<br/>
        /// Machine identities are excluded — their calls are already attributed to themselves. So is a<br/>
        /// plain terminal (`client` in ('', 'cli')): a roster that lists every human twice teaches nothing.<br/>
        /// Calls come from the daily usage rollup (`application/call_usage.py`), so the window starts at a<br/>
        /// UTC midnight; the roster is empty while the rollup's first backfill runs, and reads the audit<br/>
        /// table itself only where the rollup worker has never run.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ListObservedAgentsAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Observed Agents<br/>
        /// The agents ALREADY running under members' own tokens, discovered from traffic: one row per<br/>
        /// (member, runtime) seen in the last 30 days, e.g. "sam@… / claude-code". The zero-setup half<br/>
        /// of the agents story — nobody mints anything, the roster fills itself from `CallRecord.client`<br/>
        /// (and RunRecord). Self-reported attribution, not authentication, which is why this view only<br/>
        /// informs; scoping one for real = mint it a token ("Scope this agent" in the dashboard).<br/>
        /// Machine identities are excluded — their calls are already attributed to themselves. So is a<br/>
        /// plain terminal (`client` in ('', 'cli')): a roster that lists every human twice teaches nothing.<br/>
        /// Calls come from the daily usage rollup (`application/call_usage.py`), so the window starts at a<br/>
        /// UTC midnight; the roster is empty while the rollup's first backfill runs, and reads the audit<br/>
        /// table itself only where the rollup worker has never run.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ListObservedAgentsAsResponseAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}