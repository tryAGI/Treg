#nullable enable

namespace Treg
{
    public partial interface IHubClient
    {
        /// <summary>
        /// Publish Hub Tool<br/>
        /// Create (or add a version to) a hub tool: validate the four files, store the version, run<br/>
        /// check.json once for real on the maker's balance. Live on pass; `failed` with the reason on<br/>
        /// fail — the version is kept so the maker can read what happened.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> PublishHubToolAsync(

            global::Treg.PublishIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Publish Hub Tool<br/>
        /// Create (or add a version to) a hub tool: validate the four files, store the version, run<br/>
        /// check.json once for real on the maker's balance. Live on pass; `failed` with the reason on<br/>
        /// fail — the version is kept so the maker can read what happened.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> PublishHubToolAsResponseAsync(

            global::Treg.PublishIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Publish Hub Tool<br/>
        /// Create (or add a version to) a hub tool: validate the four files, store the version, run<br/>
        /// check.json once for real on the maker's balance. Live on pass; `failed` with the reason on<br/>
        /// fail — the version is kept so the maker can read what happened.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="manifest"></param>
        /// <param name="script"></param>
        /// <param name="check"></param>
        /// <param name="readme"></param>
        /// <param name="data"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> PublishHubToolAsync(
            object manifest,
            object check,
            string readme,
            string? xTregOrg = default,
            string? script = default,
            string? data = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}