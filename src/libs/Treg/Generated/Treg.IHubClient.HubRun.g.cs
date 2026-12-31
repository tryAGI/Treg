#nullable enable

namespace Treg
{
    public partial interface IHubClient
    {
        /// <summary>
        /// Hub Run<br/>
        /// One finished run. The CALLER's team sees what it paid, the inputs, the trace and the<br/>
        /// output. The MAKER's team sees the run of its tool: inputs (secret inputs masked), the trace,<br/>
        /// the script's log lines and the failure's error body, never the caller's identity or the<br/>
        /// output. Anyone else: 404.
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> HubRunAsync(
            string runId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Hub Run<br/>
        /// One finished run. The CALLER's team sees what it paid, the inputs, the trace and the<br/>
        /// output. The MAKER's team sees the run of its tool: inputs (secret inputs masked), the trace,<br/>
        /// the script's log lines and the failure's error body, never the caller's identity or the<br/>
        /// output. Anyone else: 404.
        /// </summary>
        /// <param name="runId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> HubRunAsResponseAsync(
            string runId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}