#nullable enable

namespace Treg
{
    public partial interface ICallsClient
    {
        /// <summary>
        /// Get Call<br/>
        /// One call by the `X-Treg-Call-Id` it returned — the join key for a builder's own records.<br/>
        /// Also reports the LEDGER's view of the same reference, because that is the durable one: the audit<br/>
        /// row is fire-and-forget and may have been shed, while the money entries were written synchronously.<br/>
        /// A 404 here therefore means "no audit row", not "this call never happened" — check `ledger` in the<br/>
        /// body before concluding anything about money.<br/>
        /// With `X-Treg-End-User`, only a call made as that end user. Only the audit row names the end user,<br/>
        /// so without it the answer is a 404, ledger included.
        /// </summary>
        /// <param name="callRef"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetCallAsync(
            string callRef,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Call<br/>
        /// One call by the `X-Treg-Call-Id` it returned — the join key for a builder's own records.<br/>
        /// Also reports the LEDGER's view of the same reference, because that is the durable one: the audit<br/>
        /// row is fire-and-forget and may have been shed, while the money entries were written synchronously.<br/>
        /// A 404 here therefore means "no audit row", not "this call never happened" — check `ledger` in the<br/>
        /// body before concluding anything about money.<br/>
        /// With `X-Treg-End-User`, only a call made as that end user. Only the audit row names the end user,<br/>
        /// so without it the answer is a 404, ledger included.
        /// </summary>
        /// <param name="callRef"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> GetCallAsResponseAsync(
            string callRef,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}