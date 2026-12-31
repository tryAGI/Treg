#nullable enable

namespace Treg
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Agent Checkin<br/>
        /// The handshake at the end of the setup instruction: the agent calls in AS ITSELF, proving the<br/>
        /// token landed in the right environment. Audited synchronously (not fire-and-forget) so the<br/>
        /// dashboard's poll sees `connected` flip the moment this returns. Works for any member token —<br/>
        /// for a human it is just a no-op ping.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> AgentCheckinAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Agent Checkin<br/>
        /// The handshake at the end of the setup instruction: the agent calls in AS ITSELF, proving the<br/>
        /// token landed in the right environment. Audited synchronously (not fire-and-forget) so the<br/>
        /// dashboard's poll sees `connected` flip the moment this returns. Works for any member token —<br/>
        /// for a human it is just a no-op ping.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> AgentCheckinAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}