#nullable enable

namespace Treg
{
    public partial interface IMarksClient
    {
        /// <summary>
        /// Submit Mark
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SubmitMarkAsync(

            global::Treg.MarkIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Mark
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SubmitMarkAsResponseAsync(

            global::Treg.MarkIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Mark
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="callId"></param>
        /// <param name="basis"></param>
        /// <param name="items"></param>
        /// <param name="checked"></param>
        /// <param name="evidenceCallId"></param>
        /// <param name="note"></param>
        /// <param name="replaces"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SubmitMarkAsync(
            string callId,
            global::Treg.MarkInBasis basis,
            string? xTregOrg = default,
            global::System.Collections.Generic.IList<global::Treg.MarkItem>? items = default,
            int? @checked = default,
            string? evidenceCallId = default,
            string? note = default,
            int? replaces = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}