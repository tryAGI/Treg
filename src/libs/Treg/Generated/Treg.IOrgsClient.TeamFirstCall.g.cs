#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Team First Call<br/>
        /// Report the team's first successful tool call, a served free one included. Until then, indexed EXISTS checks look<br/>
        /// for team activity with a caller, the member's use of an active Default or Additional key,<br/>
        /// or a live MCP OAuth grant for this member and team.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> TeamFirstCallAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Team First Call<br/>
        /// Report the team's first successful tool call, a served free one included. Until then, indexed EXISTS checks look<br/>
        /// for team activity with a caller, the member's use of an active Default or Additional key,<br/>
        /// or a live MCP OAuth grant for this member and team.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> TeamFirstCallAsResponseAsync(
            int orgId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}