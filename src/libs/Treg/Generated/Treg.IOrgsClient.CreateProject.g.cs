#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Create Project<br/>
        /// Create a project — a sub-scope inside the team (admin+). Tools can then be filed under it and<br/>
        /// members scoped to it. Creating one changes nothing on its own: existing tools stay org-wide.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CreateProjectAsync(
            int orgId,

            global::Treg.ProjectIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Project<br/>
        /// Create a project — a sub-scope inside the team (admin+). Tools can then be filed under it and<br/>
        /// members scoped to it. Creating one changes nothing on its own: existing tools stay org-wide.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CreateProjectAsResponseAsync(
            int orgId,

            global::Treg.ProjectIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Project<br/>
        /// Create a project — a sub-scope inside the team (admin+). Tools can then be filed under it and<br/>
        /// members scoped to it. Creating one changes nothing on its own: existing tools stay org-wide.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> CreateProjectAsync(
            int orgId,
            string name,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}