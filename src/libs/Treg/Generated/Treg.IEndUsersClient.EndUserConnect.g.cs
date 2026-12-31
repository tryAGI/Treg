#nullable enable

namespace Treg
{
    public partial interface IEndUsersClient
    {
        /// <summary>
        /// End User Connect<br/>
        /// A consent link for one of the team's end users to connect their own account through treg's<br/>
        /// app. Give `consent_url` to that end user; it works once, for a limited time.
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> EndUserConnectAsync(
            string externalId,

            global::Treg.EndUserConnectIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// End User Connect<br/>
        /// A consent link for one of the team's end users to connect their own account through treg's<br/>
        /// app. Give `consent_url` to that end user; it works once, for a limited time.
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> EndUserConnectAsResponseAsync(
            string externalId,

            global::Treg.EndUserConnectIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// End User Connect<br/>
        /// A consent link for one of the team's end users to connect their own account through treg's<br/>
        /// app. Give `consent_url` to that end user; it works once, for a limited time.
        /// </summary>
        /// <param name="externalId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="provider"></param>
        /// <param name="capability"></param>
        /// <param name="returnUrl"></param>
        /// <param name="label"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> EndUserConnectAsync(
            string externalId,
            string provider,
            string? xTregOrg = default,
            string? capability = default,
            string? returnUrl = default,
            string? label = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}