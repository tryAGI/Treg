#nullable enable

namespace Treg
{
    public partial interface IAuthClient
    {
        /// <summary>
        /// Auth Me<br/>
        /// Who is the caller? Drives the dashboard's identity display in BOTH session mode (cookie) and<br/>
        /// token mode (X-Treg-Token) — the token door otherwise had no way to learn its own email, which<br/>
        /// broke `isPersonal` and join-by-code.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> AuthMeAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Auth Me<br/>
        /// Who is the caller? Drives the dashboard's identity display in BOTH session mode (cookie) and<br/>
        /// token mode (X-Treg-Token) — the token door otherwise had no way to learn its own email, which<br/>
        /// broke `isPersonal` and join-by-code.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> AuthMeAsResponseAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}