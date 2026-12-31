#nullable enable

namespace Treg
{
    public partial interface IConnectionsClient
    {
        /// <summary>
        /// Set Connection Resource
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetConnectionResourceAsync(
            int secretId,

            global::Treg.ResourceRefIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Connection Resource
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetConnectionResourceAsResponseAsync(
            int secretId,

            global::Treg.ResourceRefIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Connection Resource
        /// </summary>
        /// <param name="secretId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="resourceRef"></param>
        /// <param name="resourceName"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetConnectionResourceAsync(
            int secretId,
            string resourceRef,
            string? xTregOrg = default,
            string? resourceName = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}