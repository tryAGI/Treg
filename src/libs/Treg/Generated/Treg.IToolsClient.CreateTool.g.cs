#nullable enable

namespace Treg
{
    public partial interface IToolsClient
    {
        /// <summary>
        /// Create Tool
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CreateToolAsync(

            global::Treg.ToolIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Tool
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CreateToolAsResponseAsync(

            global::Treg.ToolIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Tool
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="baseUrl"></param>
        /// <param name="bundleId"></param>
        /// <param name="bindings"></param>
        /// <param name="secretId"></param>
        /// <param name="injector">
        /// Default Value: env
        /// </param>
        /// <param name="authIn">
        /// Default Value: header
        /// </param>
        /// <param name="authName">
        /// Default Value: Authorization
        /// </param>
        /// <param name="authFormat">
        /// Default Value: Bearer {secret}
        /// </param>
        /// <param name="secretField">
        /// Default Value: access_token
        /// </param>
        /// <param name="healthCheck"></param>
        /// <param name="examples"></param>
        /// <param name="cli"></param>
        /// <param name="project"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> CreateToolAsync(
            string name,
            string baseUrl,
            string? xTregOrg = default,
            int? bundleId = default,
            global::System.Collections.Generic.IList<object>? bindings = default,
            int? secretId = default,
            string? injector = default,
            string? authIn = default,
            string? authName = default,
            string? authFormat = default,
            string? secretField = default,
            object? healthCheck = default,
            global::System.Collections.Generic.IList<object>? examples = default,
            object? cli = default,
            global::Treg.AnyOf<string, int?>? project = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}