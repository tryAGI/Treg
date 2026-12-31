#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Org Usage<br/>
        /// Usage rollups for an org over the last `days` (admin/owner): by user (with a call/local/server<br/>
        /// split), by tool, by day, and totals — counts only, no request/response bodies. Powers the dashboard<br/>
        /// Usage view.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="days">
        /// Default Value: 30
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> OrgUsageAsync(
            int orgId,
            int? days = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Org Usage<br/>
        /// Usage rollups for an org over the last `days` (admin/owner): by user (with a call/local/server<br/>
        /// split), by tool, by day, and totals — counts only, no request/response bodies. Powers the dashboard<br/>
        /// Usage view.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="days">
        /// Default Value: 30
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> OrgUsageAsResponseAsync(
            int orgId,
            int? days = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}