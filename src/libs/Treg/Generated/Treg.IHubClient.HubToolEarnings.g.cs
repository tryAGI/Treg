#nullable enable

namespace Treg
{
    public partial interface IHubClient
    {
        /// <summary>
        /// Hub Tool Earnings<br/>
        /// The seller's view: per day, runs,<br/>
        /// successes, failures and what was earned, for one of the team's tools. Counts and amounts only;<br/>
        /// never who called. `format=csv` for a download.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="days">
        /// Default Value: 90
        /// </param>
        /// <param name="format">
        /// Default Value: json
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> HubToolEarningsAsync(
            string toolId,
            int? days = default,
            string? format = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Hub Tool Earnings<br/>
        /// The seller's view: per day, runs,<br/>
        /// successes, failures and what was earned, for one of the team's tools. Counts and amounts only;<br/>
        /// never who called. `format=csv` for a download.
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="days">
        /// Default Value: 90
        /// </param>
        /// <param name="format">
        /// Default Value: json
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> HubToolEarningsAsResponseAsync(
            string toolId,
            int? days = default,
            string? format = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}