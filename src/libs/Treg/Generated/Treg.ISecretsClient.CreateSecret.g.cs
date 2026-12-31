#nullable enable

namespace Treg
{
    public partial interface ISecretsClient
    {
        /// <summary>
        /// Create Secret
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CreateSecretAsync(

            global::Treg.SecretIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Secret
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CreateSecretAsResponseAsync(

            global::Treg.SecretIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Secret
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="kind">
        /// Default Value: env
        /// </param>
        /// <param name="bundleId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> CreateSecretAsync(
            string name,
            string value,
            string? xTregOrg = default,
            string? kind = default,
            int? bundleId = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}