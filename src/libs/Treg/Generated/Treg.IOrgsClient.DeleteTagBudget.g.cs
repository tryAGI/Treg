#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Delete Tag Budget<br/>
        /// Drop a limit. The tag keeps being recorded and invoiced — only the ceiling goes away.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="val"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> DeleteTagBudgetAsync(
            int orgId,
            string dim,
            string val,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Tag Budget<br/>
        /// Drop a limit. The tag keeps being recorded and invoiced — only the ceiling goes away.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="val"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> DeleteTagBudgetAsResponseAsync(
            int orgId,
            string dim,
            string val,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}