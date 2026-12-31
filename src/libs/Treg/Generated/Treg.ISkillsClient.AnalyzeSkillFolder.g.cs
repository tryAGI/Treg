#nullable enable

namespace Treg
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// Analyze Skill Folder<br/>
        /// Classify an uploaded skill folder WITHOUT registering — the dashboard's verify step. Same<br/>
        /// classifier as `treg upload skills`: recipe-only vs contract vs generated, plus readiness gaps.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> AnalyzeSkillFolderAsync(

            global::Treg.SkillAnalyzeIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Analyze Skill Folder<br/>
        /// Classify an uploaded skill folder WITHOUT registering — the dashboard's verify step. Same<br/>
        /// classifier as `treg upload skills`: recipe-only vs contract vs generated, plus readiness gaps.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> AnalyzeSkillFolderAsResponseAsync(

            global::Treg.SkillAnalyzeIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Analyze Skill Folder<br/>
        /// Classify an uploaded skill folder WITHOUT registering — the dashboard's verify step. Same<br/>
        /// classifier as `treg upload skills`: recipe-only vs contract vs generated, plus readiness gaps.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="files">
        /// Default Value: []
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> AnalyzeSkillFolderAsync(
            string? xTregOrg = default,
            global::System.Collections.Generic.IList<global::Treg.SkillFileIn>? files = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}