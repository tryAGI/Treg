#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// List Tag Budgets<br/>
        /// Every per-tag limit this team has SET — the per-dimension defaults plus the overrides.<br/>
        /// Registry rows are excluded. One is created per distinct value so the cardinality check stays a<br/>
        /// cheap lookup, and listing them made a table of eight rows in which six limited nothing: the<br/>
        /// bookkeeping was being presented as if it were policy.<br/>
        /// Admin+, because a budget names the team's customers.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ListTagBudgetsAsync(
            int orgId,
            string? dim = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Tag Budgets<br/>
        /// Every per-tag limit this team has SET — the per-dimension defaults plus the overrides.<br/>
        /// Registry rows are excluded. One is created per distinct value so the cardinality check stays a<br/>
        /// cheap lookup, and listing them made a table of eight rows in which six limited nothing: the<br/>
        /// bookkeeping was being presented as if it were policy.<br/>
        /// Admin+, because a budget names the team's customers.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ListTagBudgetsAsResponseAsync(
            int orgId,
            string? dim = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}