#nullable enable

namespace Treg
{
    public partial interface IHomeClient
    {
        /// <summary>
        /// Home<br/>
        /// Bare `treg` in one round trip. A member (an agent key included) answers in full; a signed-in<br/>
        /// user whose team does not resolve (none created or chosen yet, or one they have left) answers<br/>
        /// with `team: null`; every other refusal (an invalid token, a suspended account or team, SSO) is<br/>
        /// refused as everywhere else, so the CLI can say which.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.HomeSummary> HomeAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Home<br/>
        /// Bare `treg` in one round trip. A member (an agent key included) answers in full; a signed-in<br/>
        /// user whose team does not resolve (none created or chosen yet, or one they have left) answers<br/>
        /// with `team: null`; every other refusal (an invalid token, a suspended account or team, SSO) is<br/>
        /// refused as everywhere else, so the CLI can say which.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::Treg.HomeSummary>> HomeAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}