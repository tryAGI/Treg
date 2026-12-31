#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Clear Capability Pin<br/>
        /// Remove a pin (admin+) — the capability goes back to the caller's choice.<br/>
        /// The capability is a QUERY parameter, not a path segment, and that is a safety decision rather<br/>
        /// than a style one. As `/orgs/{id}/pins/{capability}` it was one keystroke from a catastrophe:<br/>
        /// every normalizing HTTP client (httpx included) rewrites `/orgs/1/pins/..` to `/orgs/1` BEFORE<br/>
        /// sending it — which is DELETE /orgs/{id}, the delete-the-team route. `treg org unpin ..` really<br/>
        /// did destroy an org in testing. Server-side validation cannot defend against it, because the<br/>
        /// rewrite happens in the client; taking the value out of the path removes the class entirely.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="capability"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ClearCapabilityPinAsync(
            int orgId,
            string capability,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clear Capability Pin<br/>
        /// Remove a pin (admin+) — the capability goes back to the caller's choice.<br/>
        /// The capability is a QUERY parameter, not a path segment, and that is a safety decision rather<br/>
        /// than a style one. As `/orgs/{id}/pins/{capability}` it was one keystroke from a catastrophe:<br/>
        /// every normalizing HTTP client (httpx included) rewrites `/orgs/1/pins/..` to `/orgs/1` BEFORE<br/>
        /// sending it — which is DELETE /orgs/{id}, the delete-the-team route. `treg org unpin ..` really<br/>
        /// did destroy an org in testing. Server-side validation cannot defend against it, because the<br/>
        /// rewrite happens in the client; taking the value out of the path removes the class entirely.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="capability"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ClearCapabilityPinAsResponseAsync(
            int orgId,
            string capability,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}