#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// List Tag Keys<br/>
        /// Every tag key this team has actually SENT, plus the ones it may budget on.<br/>
        /// Two different questions that had been given one answer. Reporting works on ANY key — the money<br/>
        /// for an undeclared one is folded in Python — while ENFORCEMENT only works on a declared key,<br/>
        /// because it needs an index. Feeding a reporting picker the declared list hid `feature=` and<br/>
        /// friends from the dashboard even though the API served them fine.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ListTagKeysAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Tag Keys<br/>
        /// Every tag key this team has actually SENT, plus the ones it may budget on.<br/>
        /// Two different questions that had been given one answer. Reporting works on ANY key — the money<br/>
        /// for an undeclared one is folded in Python — while ENFORCEMENT only works on a declared key,<br/>
        /// because it needs an index. Feeding a reporting picker the declared list hid `feature=` and<br/>
        /// friends from the dashboard even though the API served them fine.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ListTagKeysAsResponseAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}