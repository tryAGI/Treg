#nullable enable

namespace Treg
{
    public partial interface IOauthClient
    {
        /// <summary>
        /// Oauth Start
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> OauthStartAsync(

            global::Treg.OAuthStartIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Oauth Start
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> OauthStartAsResponseAsync(

            global::Treg.OAuthStartIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Oauth Start
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="provider"></param>
        /// <param name="capability"></param>
        /// <param name="connectionId"></param>
        /// <param name="clientId"></param>
        /// <param name="clientSecret"></param>
        /// <param name="authUri">
        /// Default Value: https://accounts.google.com/o/oauth2/auth
        /// </param>
        /// <param name="tokenUri">
        /// Default Value: https://oauth2.googleapis.com/token
        /// </param>
        /// <param name="scopes">
        /// Default Value: []
        /// </param>
        /// <param name="redirectUri"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> OauthStartAsync(
            string? xTregOrg = default,
            string? name = default,
            string? provider = default,
            string? capability = default,
            int? connectionId = default,
            string? clientId = default,
            string? clientSecret = default,
            string? authUri = default,
            string? tokenUri = default,
            global::System.Collections.Generic.IList<string>? scopes = default,
            string? redirectUri = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}