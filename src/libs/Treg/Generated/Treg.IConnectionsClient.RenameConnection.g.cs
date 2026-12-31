#nullable enable

namespace Treg
{
    public partial interface IConnectionsClient
    {
        /// <summary>
        /// Rename Connection<br/>
        /// Rename a connected account. The name is the tool name an agent calls, so with several<br/>
        /// accounts on one provider this is how `instagram-2` becomes `instagram-acme`.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> RenameConnectionAsync(
            int secretId,

            global::Treg.ConnectionRenameIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rename Connection<br/>
        /// Rename a connected account. The name is the tool name an agent calls, so with several<br/>
        /// accounts on one provider this is how `instagram-2` becomes `instagram-acme`.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> RenameConnectionAsResponseAsync(
            int secretId,

            global::Treg.ConnectionRenameIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rename Connection<br/>
        /// Rename a connected account. The name is the tool name an agent calls, so with several<br/>
        /// accounts on one provider this is how `instagram-2` becomes `instagram-acme`.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> RenameConnectionAsync(
            int secretId,
            string name,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}