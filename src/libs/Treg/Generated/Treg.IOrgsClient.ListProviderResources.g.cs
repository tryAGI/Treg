#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// List Provider Resources
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="provider"></param>
        /// <param name="kind"></param>
        /// <param name="includeDeleted">
        /// Default Value: false
        /// </param>
        /// <param name="includeEnded">
        /// Default Value: false
        /// </param>
        /// <param name="source">
        /// Default Value: auto
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ListProviderResourcesAsync(
            int orgId,
            string? provider = default,
            string? kind = default,
            bool? includeDeleted = default,
            bool? includeEnded = default,
            global::Treg.ListProviderResourcesSource? source = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Provider Resources
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="provider"></param>
        /// <param name="kind"></param>
        /// <param name="includeDeleted">
        /// Default Value: false
        /// </param>
        /// <param name="includeEnded">
        /// Default Value: false
        /// </param>
        /// <param name="source">
        /// Default Value: auto
        /// </param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ListProviderResourcesAsResponseAsync(
            int orgId,
            string? provider = default,
            string? kind = default,
            bool? includeDeleted = default,
            bool? includeEnded = default,
            global::Treg.ListProviderResourcesSource? source = default,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}