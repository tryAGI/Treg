#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Rename Org<br/>
        /// Change the team's display name and/or slug. Admin+.<br/>
        /// The old slug is kept as an alias (`Org.previous_slug`): copied keys, `~/.treg` and MCP pins<br/>
        /// that name it keep working. Stripe metadata and the analytics group key are not rewritten.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> RenameOrgAsync(
            int orgId,

            global::Treg.OrgPatchIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rename Org<br/>
        /// Change the team's display name and/or slug. Admin+.<br/>
        /// The old slug is kept as an alias (`Org.previous_slug`): copied keys, `~/.treg` and MCP pins<br/>
        /// that name it keep working. Stripe metadata and the analytics group key are not rewritten.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> RenameOrgAsResponseAsync(
            int orgId,

            global::Treg.OrgPatchIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rename Org<br/>
        /// Change the team's display name and/or slug. Admin+.<br/>
        /// The old slug is kept as an alias (`Org.previous_slug`): copied keys, `~/.treg` and MCP pins<br/>
        /// that name it keep working. Stripe metadata and the analytics group key are not rewritten.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="slug"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> RenameOrgAsync(
            int orgId,
            string? xTregOrg = default,
            string? name = default,
            string? slug = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}