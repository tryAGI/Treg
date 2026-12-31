#nullable enable

namespace Treg
{
    public partial interface IConnectionsClient
    {
        /// <summary>
        /// Connect With Token<br/>
        /// Connect a provider the user brings a pasted credential for — a bot token (Slack) or an API<br/>
        /// key (Apollo, TikHub, Semrush, …).<br/>
        /// The credential is VERIFIED against the provider's probe before anything is stored. Saving an<br/>
        /// unverified credential just moves the failure to the first real call, by which point the user<br/>
        /// has left the setup screen and has no idea which of the steps they got wrong.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ConnectWithTokenAsync(

            global::Treg.TokenConnectIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Connect With Token<br/>
        /// Connect a provider the user brings a pasted credential for — a bot token (Slack) or an API<br/>
        /// key (Apollo, TikHub, Semrush, …).<br/>
        /// The credential is VERIFIED against the provider's probe before anything is stored. Saving an<br/>
        /// unverified credential just moves the failure to the first real call, by which point the user<br/>
        /// has left the setup screen and has no idea which of the steps they got wrong.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ConnectWithTokenAsResponseAsync(

            global::Treg.TokenConnectIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Connect With Token<br/>
        /// Connect a provider the user brings a pasted credential for — a bot token (Slack) or an API<br/>
        /// key (Apollo, TikHub, Semrush, …).<br/>
        /// The credential is VERIFIED against the provider's probe before anything is stored. Saving an<br/>
        /// unverified credential just moves the failure to the first real call, by which point the user<br/>
        /// has left the setup screen and has no idea which of the steps they got wrong.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="provider"></param>
        /// <param name="token"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> ConnectWithTokenAsync(
            string provider,
            string token,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}