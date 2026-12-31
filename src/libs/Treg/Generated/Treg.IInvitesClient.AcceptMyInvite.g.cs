#nullable enable

namespace Treg
{
    public partial interface IInvitesClient
    {
        /// <summary>
        /// Accept My Invite<br/>
        /// Accept an invite addressed to my already-proven email by its id (the dashboard's list).
        /// </summary>
        /// <param name="inviteId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> AcceptMyInviteAsync(
            int inviteId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Accept My Invite<br/>
        /// Accept an invite addressed to my already-proven email by its id (the dashboard's list).
        /// </summary>
        /// <param name="inviteId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> AcceptMyInviteAsResponseAsync(
            int inviteId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}