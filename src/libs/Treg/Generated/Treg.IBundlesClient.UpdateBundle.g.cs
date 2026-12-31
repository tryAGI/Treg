#nullable enable

namespace Treg
{
    public partial interface IBundlesClient
    {
        /// <summary>
        /// Update Bundle<br/>
        /// Edit a bundle's SKILL.md text. Only its creator or an admin may. (Execution config lives on<br/>
        /// the tool's cli profile, not here.)
        /// </summary>
        /// <param name="bundleId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateBundleAsync(
            int bundleId,

            global::Treg.BundleUpdate request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Bundle<br/>
        /// Edit a bundle's SKILL.md text. Only its creator or an admin may. (Execution config lives on<br/>
        /// the tool's cli profile, not here.)
        /// </summary>
        /// <param name="bundleId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> UpdateBundleAsResponseAsync(
            int bundleId,

            global::Treg.BundleUpdate request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Bundle<br/>
        /// Edit a bundle's SKILL.md text. Only its creator or an admin may. (Execution config lives on<br/>
        /// the tool's cli profile, not here.)
        /// </summary>
        /// <param name="bundleId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="recipe"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> UpdateBundleAsync(
            int bundleId,
            string? xTregOrg = default,
            string? recipe = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}