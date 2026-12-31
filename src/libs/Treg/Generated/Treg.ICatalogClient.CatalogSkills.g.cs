#nullable enable

namespace Treg
{
    public partial interface ICatalogClient
    {
        /// <summary>
        /// Catalog Skills<br/>
        /// Open: the public skills this deployment lists, in the order its skill site shows them, and<br/>
        /// `page`, where that site shows them all. `prompt` is what a person pastes into their agent to run one.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CatalogSkillsAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Catalog Skills<br/>
        /// Open: the public skills this deployment lists, in the order its skill site shows them, and<br/>
        /// `page`, where that site shows them all. `prompt` is what a person pastes into their agent to run one.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CatalogSkillsAsResponseAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}