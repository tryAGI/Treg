#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Set Capability Pin<br/>
        /// Pin a capability to one provider for the whole team (admin+). Re-pinning replaces.<br/>
        /// Both halves are validated against the catalog: an unknown capability, or a provider that does<br/>
        /// not actually serve it, would be a rule that silently blocks every call to a job the team<br/>
        /// genuinely uses — a typo must fail here, loudly, not at 3am in an agent's log.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetCapabilityPinAsync(
            int orgId,

            global::Treg.CapabilityPinIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Capability Pin<br/>
        /// Pin a capability to one provider for the whole team (admin+). Re-pinning replaces.<br/>
        /// Both halves are validated against the catalog: an unknown capability, or a provider that does<br/>
        /// not actually serve it, would be a rule that silently blocks every call to a job the team<br/>
        /// genuinely uses — a typo must fail here, loudly, not at 3am in an agent's log.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetCapabilityPinAsResponseAsync(
            int orgId,

            global::Treg.CapabilityPinIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Capability Pin<br/>
        /// Pin a capability to one provider for the whole team (admin+). Re-pinning replaces.<br/>
        /// Both halves are validated against the catalog: an unknown capability, or a provider that does<br/>
        /// not actually serve it, would be a rule that silently blocks every call to a job the team<br/>
        /// genuinely uses — a typo must fail here, loudly, not at 3am in an agent's log.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="capability"></param>
        /// <param name="provider"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetCapabilityPinAsync(
            int orgId,
            string capability,
            string provider,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}