#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Set Member Access<br/>
        /// Set which tools a member may call/run (`tool_access`: None = all, else the allowed names) and<br/>
        /// whether they may run locally (`local_run_enabled`). Admin/owner only; an owner can't be restricted.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetMemberAccessAsync(
            int orgId,
            int userId,

            global::Treg.AccessIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Access<br/>
        /// Set which tools a member may call/run (`tool_access`: None = all, else the allowed names) and<br/>
        /// whether they may run locally (`local_run_enabled`). Admin/owner only; an owner can't be restricted.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetMemberAccessAsResponseAsync(
            int orgId,
            int userId,

            global::Treg.AccessIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Member Access<br/>
        /// Set which tools a member may call/run (`tool_access`: None = all, else the allowed names) and<br/>
        /// whether they may run locally (`local_run_enabled`). Admin/owner only; an owner can't be restricted.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="toolAccess"></param>
        /// <param name="projectAccess"></param>
        /// <param name="localRunEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetMemberAccessAsync(
            int orgId,
            int userId,
            string? xTregOrg = default,
            global::System.Collections.Generic.IList<string>? toolAccess = default,
            global::System.Collections.Generic.IList<global::Treg.AnyOf<string, int?>>? projectAccess = default,
            bool? localRunEnabled = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}