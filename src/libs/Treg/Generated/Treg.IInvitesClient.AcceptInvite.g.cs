#nullable enable

namespace Treg
{
    public partial interface IInvitesClient
    {
        /// <summary>
        /// Accept Invite<br/>
        /// Join a team with an invite code, signed in as the invited email.<br/>
        /// The code is also returned to the admin who created the invite, so it only names the invite; it<br/>
        /// never proves who the caller is. The caller's own sign-in (email code, GitHub or Google) proves<br/>
        /// the email, exactly as on `POST /invites/{id}/accept`. A bootstrap token can join only while the<br/>
        /// account has no memberships. Otherwise sign in with a session or a human identity token.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> AcceptInviteAsync(

            global::Treg.AcceptIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Accept Invite<br/>
        /// Join a team with an invite code, signed in as the invited email.<br/>
        /// The code is also returned to the admin who created the invite, so it only names the invite; it<br/>
        /// never proves who the caller is. The caller's own sign-in (email code, GitHub or Google) proves<br/>
        /// the email, exactly as on `POST /invites/{id}/accept`. A bootstrap token can join only while the<br/>
        /// account has no memberships. Otherwise sign in with a session or a human identity token.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> AcceptInviteAsResponseAsync(

            global::Treg.AcceptIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Accept Invite<br/>
        /// Join a team with an invite code, signed in as the invited email.<br/>
        /// The code is also returned to the admin who created the invite, so it only names the invite; it<br/>
        /// never proves who the caller is. The caller's own sign-in (email code, GitHub or Google) proves<br/>
        /// the email, exactly as on `POST /invites/{id}/accept`. A bootstrap token can join only while the<br/>
        /// account has no memberships. Otherwise sign in with a session or a human identity token.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="code"></param>
        /// <param name="email"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> AcceptInviteAsync(
            string code,
            string? xTregOrg = default,
            string? email = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}