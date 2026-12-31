#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Revoke Agent<br/>
        /// Revoke an agent: delete its membership, which kills its token immediately.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> RevokeAgentAsync(
            int orgId,
            int userId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revoke Agent<br/>
        /// Revoke an agent: delete its membership, which kills its token immediately.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="userId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> RevokeAgentAsResponseAsync(
            int orgId,
            int userId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}