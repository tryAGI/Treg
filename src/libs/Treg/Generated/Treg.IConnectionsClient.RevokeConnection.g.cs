#nullable enable

namespace Treg
{
    public partial interface IConnectionsClient
    {
        /// <summary>
        /// Revoke Connection<br/>
        /// Disconnect, and take the provider's own tool with it.<br/>
        /// A tool left bound to a deleted credential isn't "still configured" — it's broken, and it says so<br/>
        /// only at call time with "a bound secret is missing". We remove the tool treg auto-provisioned for<br/>
        /// this provider (that's treg's creation, not the user's) and drop the dead binding from any tool<br/>
        /// the user built themselves, leaving their other bindings intact.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> RevokeConnectionAsync(
            int secretId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revoke Connection<br/>
        /// Disconnect, and take the provider's own tool with it.<br/>
        /// A tool left bound to a deleted credential isn't "still configured" — it's broken, and it says so<br/>
        /// only at call time with "a bound secret is missing". We remove the tool treg auto-provisioned for<br/>
        /// this provider (that's treg's creation, not the user's) and drop the dead binding from any tool<br/>
        /// the user built themselves, leaving their other bindings intact.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> RevokeConnectionAsResponseAsync(
            int secretId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}