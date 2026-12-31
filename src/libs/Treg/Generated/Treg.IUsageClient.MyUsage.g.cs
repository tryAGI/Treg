#nullable enable

namespace Treg
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// My Usage<br/>
        /// The caller's own usage today + cap for the active org — so a member sees 'used / cap' without<br/>
        /// admin access. `cap` is -1 when unlimited. Counted as the members list counts it.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> MyUsageAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// My Usage<br/>
        /// The caller's own usage today + cap for the active org — so a member sees 'used / cap' without<br/>
        /// admin access. `cap` is -1 when unlimited. Counted as the members list counts it.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> MyUsageAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}