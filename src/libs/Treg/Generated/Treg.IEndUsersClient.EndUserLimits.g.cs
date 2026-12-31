#nullable enable

namespace Treg
{
    public partial interface IEndUsersClient
    {
        /// <summary>
        /// End User Limits<br/>
        /// Set what one end user may spend from the team's balance, and how many calls they may make, per day. Admin+.
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> EndUserLimitsAsync(
            string externalId,

            global::Treg.EndUserLimitsIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// End User Limits<br/>
        /// Set what one end user may spend from the team's balance, and how many calls they may make, per day. Admin+.
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> EndUserLimitsAsResponseAsync(
            string externalId,

            global::Treg.EndUserLimitsIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// End User Limits<br/>
        /// Set what one end user may spend from the team's balance, and how many calls they may make, per day. Admin+.
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="dailyCapMicro"></param>
        /// <param name="callsPerDay"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> EndUserLimitsAsync(
            string externalId,
            string? xTregOrg = default,
            int? dailyCapMicro = default,
            int? callsPerDay = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}