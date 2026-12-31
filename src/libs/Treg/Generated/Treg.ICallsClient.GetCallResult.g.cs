#nullable enable

namespace Treg
{
    public partial interface ICallsClient
    {
        /// <summary>
        /// Get Call Result<br/>
        /// What one of this team's calls asked and what came back — the archive's copy.<br/>
        /// `call_id` is either the audit row's numeric `id` or the `X-Treg-Call-Id` the call returned (a<br/>
        /// 32-hex call ref; a short all-digit value is the row id).<br/>
        /// A 2xx answer the archive recorded has one (see docs/context/architecture/archive.md): a metered<br/>
        /// platform call, or an own-key call whose answer fit the size cap while recording was on. The<br/>
        /// audit row keeps the identities of the stored bytes; an answer is returned with treg's own<br/>
        /// credentials for its provider masked, and a metered one as its caller received it: where treg<br/>
        /// removes the provider's reported charge, without it unless this request sends<br/>
        /// `X-Treg-Keep-Reported-Charge: true`. Own-tool calls are<br/>
        /// relayed without being stored. Failure evidence stays admin-only. When `stored` is false,<br/>
        /// `note` explains why. A routed call lists its `children` and returns the verified raw provider<br/>
        /// answer when available. `served_call_ref`, `served_endpoint_id` and `served_provider` identify<br/>
        /// the child that supplied it. A pending 202 stays a receipt even after the task finishes.<br/>
        /// The request shape is the vendor-facing one<br/>
        /// BEFORE credential injection, so no secret can appear in it.<br/>
        /// A settled async submission can return its terminal JSON from the archive without an audit<br/>
        /// pointer. While settlement is pending, the receipt says so.<br/>
        /// The answer is whole unless `offset` or `limit` asks for a page: `limit` characters of the<br/>
        /// answer from `offset`, with `offset`, `total_chars` and `next_offset` (null on the last page) in<br/>
        /// `response`. Pages are cut after masking, so they join back into the whole answer; past the<br/>
        /// first page the request is left out.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="offset"></param>
        /// <param name="limit"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetCallResultAsync(
            string callId,
            int? offset = default,
            int? limit = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Call Result<br/>
        /// What one of this team's calls asked and what came back — the archive's copy.<br/>
        /// `call_id` is either the audit row's numeric `id` or the `X-Treg-Call-Id` the call returned (a<br/>
        /// 32-hex call ref; a short all-digit value is the row id).<br/>
        /// A 2xx answer the archive recorded has one (see docs/context/architecture/archive.md): a metered<br/>
        /// platform call, or an own-key call whose answer fit the size cap while recording was on. The<br/>
        /// audit row keeps the identities of the stored bytes; an answer is returned with treg's own<br/>
        /// credentials for its provider masked, and a metered one as its caller received it: where treg<br/>
        /// removes the provider's reported charge, without it unless this request sends<br/>
        /// `X-Treg-Keep-Reported-Charge: true`. Own-tool calls are<br/>
        /// relayed without being stored. Failure evidence stays admin-only. When `stored` is false,<br/>
        /// `note` explains why. A routed call lists its `children` and returns the verified raw provider<br/>
        /// answer when available. `served_call_ref`, `served_endpoint_id` and `served_provider` identify<br/>
        /// the child that supplied it. A pending 202 stays a receipt even after the task finishes.<br/>
        /// The request shape is the vendor-facing one<br/>
        /// BEFORE credential injection, so no secret can appear in it.<br/>
        /// A settled async submission can return its terminal JSON from the archive without an audit<br/>
        /// pointer. While settlement is pending, the receipt says so.<br/>
        /// The answer is whole unless `offset` or `limit` asks for a page: `limit` characters of the<br/>
        /// answer from `offset`, with `offset`, `total_chars` and `next_offset` (null on the last page) in<br/>
        /// `response`. Pages are cut after masking, so they join back into the whole answer; past the<br/>
        /// first page the request is left out.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="offset"></param>
        /// <param name="limit"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> GetCallResultAsResponseAsync(
            string callId,
            int? offset = default,
            int? limit = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}