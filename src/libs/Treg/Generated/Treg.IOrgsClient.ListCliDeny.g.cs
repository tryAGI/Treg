#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// List Cli Deny<br/>
        /// READ-ONLY: every CLI tool's effective argv deny patterns, so the Policy screen can show the<br/>
        /// whole "what is blocked" picture in one place. These live on the TOOL (treg.json `cli.deny` +<br/>
        /// catalog defaults, see `localrun.effective_profile`), not in the DenyRule table — editing them<br/>
        /// means editing the skill or the catalog, which is why this endpoint only reports (admin+).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ListCliDenyAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Cli Deny<br/>
        /// READ-ONLY: every CLI tool's effective argv deny patterns, so the Policy screen can show the<br/>
        /// whole "what is blocked" picture in one place. These live on the TOOL (treg.json `cli.deny` +<br/>
        /// catalog defaults, see `localrun.effective_profile`), not in the DenyRule table — editing them<br/>
        /// means editing the skill or the catalog, which is why this endpoint only reports (admin+).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ListCliDenyAsResponseAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}