#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// List Api Keys
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="includeHidden">
        /// Default Value: false
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ListApiKeysAsync(
            int orgId,
            bool? includeHidden = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Api Keys
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="includeHidden">
        /// Default Value: false
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ListApiKeysAsResponseAsync(
            int orgId,
            bool? includeHidden = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}