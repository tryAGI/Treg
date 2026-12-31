#nullable enable

namespace Treg
{
    public partial interface IRunsClient
    {
        /// <summary>
        /// List Runs<br/>
        /// Audit log for CLI executions (`treg run`, both tiers), scoped to the caller's org — each row<br/>
        /// tagged `where`: "server" (RunRecord) or "local" (a `local_run` GRANT on the member's machine).<br/>
        /// Local successes carry no exit code (only failures report back), so `exit_code` is null for them.<br/>
        /// Ids are prefixed (s/l) so the two sources never collide as list keys.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="apiKeyId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ListRunsAsync(
            int? limit = default,
            int? apiKeyId = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Runs<br/>
        /// Audit log for CLI executions (`treg run`, both tiers), scoped to the caller's org — each row<br/>
        /// tagged `where`: "server" (RunRecord) or "local" (a `local_run` GRANT on the member's machine).<br/>
        /// Local successes carry no exit code (only failures report back), so `exit_code` is null for them.<br/>
        /// Ids are prefixed (s/l) so the two sources never collide as list keys.
        /// </summary>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="apiKeyId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ListRunsAsResponseAsync(
            int? limit = default,
            int? apiKeyId = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}