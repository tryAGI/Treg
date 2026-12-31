#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Set Member Spend Cap<br/>
        /// Set one member's daily spend limit on treg's keys (admin/owner), in micro-USD. `null` follows<br/>
        /// the team default, `-1` is no limit, 0 or more is this member's own limit.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetMemberSpendCapAsync(
            int orgId,
            int userId,

            global::Treg.SpendCapIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Spend Cap<br/>
        /// Set one member's daily spend limit on treg's keys (admin/owner), in micro-USD. `null` follows<br/>
        /// the team default, `-1` is no limit, 0 or more is this member's own limit.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetMemberSpendCapAsResponseAsync(
            int orgId,
            int userId,

            global::Treg.SpendCapIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Spend Cap<br/>
        /// Set one member's daily spend limit on treg's keys (admin/owner), in micro-USD. `null` follows<br/>
        /// the team default, `-1` is no limit, 0 or more is this member's own limit.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="dailySpendCapMicro"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetMemberSpendCapAsync(
            int orgId,
            int userId,
            string? xTregOrg = default,
            int? dailySpendCapMicro = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}