#nullable enable

namespace Treg
{
    public partial interface IToolsClient
    {
        /// <summary>
        /// Report Local Run<br/>
        /// The client's post-run verdict (it matches stderr against the grant's error patterns LOCALLY<br/>
        /// and sends only this enum — raw output never leaves the machine). credential_invalid flips the<br/>
        /// granted secrets to invalid via the same health fields the runner uses.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ReportLocalRunAsync(
            string name,

            global::Treg.RunReportIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Report Local Run<br/>
        /// The client's post-run verdict (it matches stderr against the grant's error patterns LOCALLY<br/>
        /// and sends only this enum — raw output never leaves the machine). credential_invalid flips the<br/>
        /// granted secrets to invalid via the same health fields the runner uses.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ReportLocalRunAsResponseAsync(
            string name,

            global::Treg.RunReportIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Report Local Run<br/>
        /// The client's post-run verdict (it matches stderr against the grant's error patterns LOCALLY<br/>
        /// and sends only this enum — raw output never leaves the machine). credential_invalid flips the<br/>
        /// granted secrets to invalid via the same health fields the runner uses.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="auditId"></param>
        /// <param name="exitCode"></param>
        /// <param name="verdict"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> ReportLocalRunAsync(
            string name,
            int auditId,
            int exitCode,
            string verdict,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}