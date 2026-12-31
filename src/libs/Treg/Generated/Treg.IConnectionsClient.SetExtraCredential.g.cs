#nullable enable

namespace Treg
{
    public partial interface IConnectionsClient
    {
        /// <summary>
        /// Set Extra Credential<br/>
        /// Supply the second credential a provider needs, and finish building its tool.<br/>
        /// Google Ads takes the user's OAuth bearer AND a developer-token header from an approved manager<br/>
        /// account. treg can't invent the latter, so the connect deliberately stops short of a tool. This<br/>
        /// is the other half: store the extra credential and provision the tool with BOTH bindings, so the<br/>
        /// connection goes from "connected but uncallable" to actually usable.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetExtraCredentialAsync(
            int secretId,

            global::Treg.ExtraCredentialIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Extra Credential<br/>
        /// Supply the second credential a provider needs, and finish building its tool.<br/>
        /// Google Ads takes the user's OAuth bearer AND a developer-token header from an approved manager<br/>
        /// account. treg can't invent the latter, so the connect deliberately stops short of a tool. This<br/>
        /// is the other half: store the extra credential and provision the tool with BOTH bindings, so the<br/>
        /// connection goes from "connected but uncallable" to actually usable.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetExtraCredentialAsResponseAsync(
            int secretId,

            global::Treg.ExtraCredentialIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Extra Credential<br/>
        /// Supply the second credential a provider needs, and finish building its tool.<br/>
        /// Google Ads takes the user's OAuth bearer AND a developer-token header from an approved manager<br/>
        /// account. treg can't invent the latter, so the connect deliberately stops short of a tool. This<br/>
        /// is the other half: store the extra credential and provision the tool with BOTH bindings, so the<br/>
        /// connection goes from "connected but uncallable" to actually usable.
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="value"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetExtraCredentialAsync(
            int secretId,
            string value,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}