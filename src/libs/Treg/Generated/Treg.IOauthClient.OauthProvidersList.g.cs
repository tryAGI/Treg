#nullable enable

namespace Treg
{
    public partial interface IOauthClient
    {
        /// <summary>
        /// Oauth Providers List<br/>
        /// Providers treg holds its own approved app for. `configured` is false when this deployment<br/>
        /// hasn't set that provider's client credentials — listed, but its flow can't run here.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> OauthProvidersListAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Oauth Providers List<br/>
        /// Providers treg holds its own approved app for. `configured` is false when this deployment<br/>
        /// hasn't set that provider's client credentials — listed, but its flow can't run here.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> OauthProvidersListAsResponseAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}