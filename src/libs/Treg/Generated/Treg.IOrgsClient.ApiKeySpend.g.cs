#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Api Key Spend<br/>
        /// Billed spend per key over the last 30 UTC days, from the daily spend rollup.<br/>
        /// A member sees only their own keys, as on the list. The not-attributed line is team-wide ledger<br/>
        /// detail, so it is admin+ like the ledger on `/orgs/{id}/balance`. `ready` is false until the<br/>
        /// rollup has caught up once; the page shows no number until then.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ApiKeySpendAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Api Key Spend<br/>
        /// Billed spend per key over the last 30 UTC days, from the daily spend rollup.<br/>
        /// A member sees only their own keys, as on the list. The not-attributed line is team-wide ledger<br/>
        /// detail, so it is admin+ like the ledger on `/orgs/{id}/balance`. `ready` is false until the<br/>
        /// rollup has caught up once; the page shows no number until then.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ApiKeySpendAsResponseAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}