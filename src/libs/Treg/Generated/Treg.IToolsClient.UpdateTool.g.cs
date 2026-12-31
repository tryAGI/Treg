#nullable enable

namespace Treg
{
    public partial interface IToolsClient
    {
        /// <summary>
        /// Update Tool
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateToolAsync(
            int toolId,

            global::Treg.ToolUpdate request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Tool
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> UpdateToolAsResponseAsync(
            int toolId,

            global::Treg.ToolUpdate request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Tool
        /// </summary>
        /// <param name="toolId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="baseUrl"></param>
        /// <param name="bindings"></param>
        /// <param name="healthCheck"></param>
        /// <param name="examples"></param>
        /// <param name="cli"></param>
        /// <param name="project"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateToolAsync(
            int toolId,
            string? xTregOrg = default,
            string? name = default,
            string? baseUrl = default,
            global::System.Collections.Generic.IList<object>? bindings = default,
            object? healthCheck = default,
            global::System.Collections.Generic.IList<object>? examples = default,
            object? cli = default,
            global::Treg.AnyOf<string, int?>? project = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}