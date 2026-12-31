#nullable enable

namespace Treg
{
    public partial interface IInvitesClient
    {
        /// <summary>
        /// My Invites<br/>
        /// Every pending invite addressed to MY email — the code-free door. Proving my email (via any<br/>
        /// login method) is enough to see these; the invite code becomes a shortcut, not a requirement.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> MyInvitesAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// My Invites<br/>
        /// Every pending invite addressed to MY email — the code-free door. Proving my email (via any<br/>
        /// login method) is enough to see these; the invite code becomes a shortcut, not a requirement.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> MyInvitesAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}