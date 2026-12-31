#nullable enable

namespace Treg
{
    public partial interface IActivityClient
    {
        /// <summary>
        /// Activity Feed<br/>
        /// This team's calls and runs, newest first, `limit` at a time. `next` is the cursor for the<br/>
        /// page after this one (pass it as `before`), null on the last page. Analytics, not an invoice:<br/>
        /// see `/calls`.<br/>
        /// While old records cannot be read, the page ends where they begin, `old_records` says so, and<br/>
        /// `next` asks for them again.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="before"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ActivityFeedAsync(
            int? limit = default,
            string? before = default,
            int? apiKeyId = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Activity Feed<br/>
        /// This team's calls and runs, newest first, `limit` at a time. `next` is the cursor for the<br/>
        /// page after this one (pass it as `before`), null on the last page. Analytics, not an invoice:<br/>
        /// see `/calls`.<br/>
        /// While old records cannot be read, the page ends where they begin, `old_records` says so, and<br/>
        /// `next` asks for them again.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="before"></param>
        /// <param name="apiKeyId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ActivityFeedAsResponseAsync(
            int? limit = default,
            string? before = default,
            int? apiKeyId = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}