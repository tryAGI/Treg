#nullable enable

namespace Treg
{
    public partial interface IEndUsersClient
    {
        /// <summary>
        /// End Users List<br/>
        /// The team's end users, oldest first, with `total` matching the filters. `q` searches the id<br/>
        /// (from its start) and the label; `provider` keeps those connected to it; `attention=true` keeps<br/>
        /// those with a connection that is broken or about to stop working. Pass `next` back as `after`.
        /// </summary>
        /// <param name="after">
        /// Default Value: 0
        /// </param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="q"></param>
        /// <param name="provider"></param>
        /// <param name="attention">
        /// Default Value: false
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> EndUsersListAsync(
            int? after = default,
            int? limit = default,
            string? q = default,
            string? provider = default,
            bool? attention = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// End Users List<br/>
        /// The team's end users, oldest first, with `total` matching the filters. `q` searches the id<br/>
        /// (from its start) and the label; `provider` keeps those connected to it; `attention=true` keeps<br/>
        /// those with a connection that is broken or about to stop working. Pass `next` back as `after`.
        /// </summary>
        /// <param name="after">
        /// Default Value: 0
        /// </param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="q"></param>
        /// <param name="provider"></param>
        /// <param name="attention">
        /// Default Value: false
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> EndUsersListAsResponseAsync(
            int? after = default,
            int? limit = default,
            string? q = default,
            string? provider = default,
            bool? attention = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}