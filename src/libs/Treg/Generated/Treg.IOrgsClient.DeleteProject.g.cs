#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Delete Project<br/>
        /// Delete a project. Its tools are NOT deleted — they fall back to org-wide, which is the safe<br/>
        /// direction (a tool that quietly vanished from every listing would be far worse than one that<br/>
        /// briefly becomes visible to the whole team). Members scoped to it lose that entry.<br/>
        /// The freed tools are what keeps a scoped member from being locked out: they were the member's only<br/>
        /// tools and they are now org-wide, so the member keeps exactly what they had. The scope list itself<br/>
        /// must NOT be widened to do that (see below).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="projectId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> DeleteProjectAsync(
            int orgId,
            int projectId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Project<br/>
        /// Delete a project. Its tools are NOT deleted — they fall back to org-wide, which is the safe<br/>
        /// direction (a tool that quietly vanished from every listing would be far worse than one that<br/>
        /// briefly becomes visible to the whole team). Members scoped to it lose that entry.<br/>
        /// The freed tools are what keeps a scoped member from being locked out: they were the member's only<br/>
        /// tools and they are now org-wide, so the member keeps exactly what they had. The scope list itself<br/>
        /// must NOT be widened to do that (see below).
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="projectId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> DeleteProjectAsResponseAsync(
            int orgId,
            int projectId,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}