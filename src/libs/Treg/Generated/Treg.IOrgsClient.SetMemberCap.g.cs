#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Set Member Cap<br/>
        /// Set a member's per-user daily usage cap (admin/owner). `-1` = unlimited; any other negative is<br/>
        /// rejected. Separate from role (owner-only) — capping is a management action, not a privilege change.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetMemberCapAsync(
            int orgId,
            int userId,

            global::Treg.CapIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Cap<br/>
        /// Set a member's per-user daily usage cap (admin/owner). `-1` = unlimited; any other negative is<br/>
        /// rejected. Separate from role (owner-only) — capping is a management action, not a privilege change.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetMemberCapAsResponseAsync(
            int orgId,
            int userId,

            global::Treg.CapIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Cap<br/>
        /// Set a member's per-user daily usage cap (admin/owner). `-1` = unlimited; any other negative is<br/>
        /// rejected. Separate from role (owner-only) — capping is a management action, not a privilege change.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="dailyCallCap"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetMemberCapAsync(
            int orgId,
            int userId,
            int dailyCallCap,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}