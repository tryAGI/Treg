#nullable enable

namespace Treg
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// Import Skill Folder<br/>
        /// Register selected skills from an uploaded folder: scan → build the payload (secret VALUES from<br/>
        /// the uploaded files / provided env values) → register each as a bundle. Mirrors `treg upload skills`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> ImportSkillFolderAsync(

            global::Treg.SkillImportIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import Skill Folder<br/>
        /// Register selected skills from an uploaded folder: scan → build the payload (secret VALUES from<br/>
        /// the uploaded files / provided env values) → register each as a bundle. Mirrors `treg upload skills`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> ImportSkillFolderAsResponseAsync(

            global::Treg.SkillImportIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import Skill Folder<br/>
        /// Register selected skills from an uploaded folder: scan → build the payload (secret VALUES from<br/>
        /// the uploaded files / provided env values) → register each as a bundle. Mirrors `treg upload skills`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="files">
        /// Default Value: []
        /// </param>
        /// <param name="select">
        /// Default Value: []
        /// </param>
        /// <param name="envValues">
        /// Default Value: {}
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> ImportSkillFolderAsync(
            string? xTregOrg = default,
            global::System.Collections.Generic.IList<global::Treg.SkillFileIn>? files = default,
            global::System.Collections.Generic.IList<string>? select = default,
            global::System.Collections.Generic.Dictionary<string, string>? envValues = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}