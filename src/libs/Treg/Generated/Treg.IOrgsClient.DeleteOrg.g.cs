#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Delete Org<br/>
        /// Delete a team and everything in it (owner only). `?confirm=&lt;slug&gt;` must match.<br/>
        /// The confirmation is REQUIRED by the API, not just collected by the clients that already ask for<br/>
        /// it. This route is irreversible and sits one path segment above every other org route, so any<br/>
        /// client that normalizes `..` turns `DELETE /orgs/{id}/&lt;anything&gt;/..` into this call — that is how<br/>
        /// `treg org unpin ..` deleted a team during testing. A request arriving without the slug it is<br/>
        /// about to destroy is not a request anyone meant to send.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="confirm"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> DeleteOrgAsync(
            int orgId,
            string confirm,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Org<br/>
        /// Delete a team and everything in it (owner only). `?confirm=&lt;slug&gt;` must match.<br/>
        /// The confirmation is REQUIRED by the API, not just collected by the clients that already ask for<br/>
        /// it. This route is irreversible and sits one path segment above every other org route, so any<br/>
        /// client that normalizes `..` turns `DELETE /orgs/{id}/&lt;anything&gt;/..` into this call — that is how<br/>
        /// `treg org unpin ..` deleted a team during testing. A request arriving without the slug it is<br/>
        /// about to destroy is not a request anyone meant to send.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="confirm"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> DeleteOrgAsResponseAsync(
            int orgId,
            string confirm,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}