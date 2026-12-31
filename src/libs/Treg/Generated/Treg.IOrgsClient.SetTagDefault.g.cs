#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Set Tag Default<br/>
        /// Set the DEFAULT limit for a whole dimension — what every value inherits without an override.<br/>
        /// Unlimited until this is set: a team that never calls it behaves exactly as before. Changing it<br/>
        /// takes effect on the next call for everyone without an override, since resolution happens per<br/>
        /// call — so lowering a default is a live change across the whole customer base.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetTagDefaultAsync(
            int orgId,
            string dim,

            global::Treg.TagBudgetIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Tag Default<br/>
        /// Set the DEFAULT limit for a whole dimension — what every value inherits without an override.<br/>
        /// Unlimited until this is set: a team that never calls it behaves exactly as before. Changing it<br/>
        /// takes effect on the next call for everyone without an override, since resolution happens per<br/>
        /// call — so lowering a default is a live change across the whole customer base.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetTagDefaultAsResponseAsync(
            int orgId,
            string dim,

            global::Treg.TagBudgetIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Tag Default<br/>
        /// Set the DEFAULT limit for a whole dimension — what every value inherits without an override.<br/>
        /// Unlimited until this is set: a team that never calls it behaves exactly as before. Changing it<br/>
        /// takes effect on the next call for everyone without an override, since resolution happens per<br/>
        /// call — so lowering a default is a live change across the whole customer base.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="dailyCapMicro"></param>
        /// <param name="monthlyCapMicro"></param>
        /// <param name="callsPerDay"></param>
        /// <param name="status"></param>
        /// <param name="note"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetTagDefaultAsync(
            int orgId,
            string dim,
            string? xTregOrg = default,
            int? dailyCapMicro = default,
            int? monthlyCapMicro = default,
            int? callsPerDay = default,
            string? status = default,
            string? note = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}