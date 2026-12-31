#nullable enable

namespace Treg
{
    public partial interface IMetaClient
    {
        /// <summary>
        /// Meta<br/>
        /// Open: what the dashboard needs to render correct, shareable snippets — the public proxy URL<br/>
        /// (so copy/paste snippets use the real domain, not whatever origin the browser happens to be on)<br/>
        /// — plus the bundle version, so an open tab can detect a new deploy and offer a refresh.<br/>
        /// `treg_version` and `app_version` answer DIFFERENT questions and both are worth having.<br/>
        /// `app_version` hashes the dashboard entry and rollout policy: it changes with either, which is<br/>
        /// what an open tab compares to offer a refresh. `treg_version` is the released package version,<br/>
        /// which is what a release check needs — after publishing 0.9.0 there was no way to confirm from the<br/>
        /// live path which version was actually serving, only the commit id.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> MetaAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Meta<br/>
        /// Open: what the dashboard needs to render correct, shareable snippets — the public proxy URL<br/>
        /// (so copy/paste snippets use the real domain, not whatever origin the browser happens to be on)<br/>
        /// — plus the bundle version, so an open tab can detect a new deploy and offer a refresh.<br/>
        /// `treg_version` and `app_version` answer DIFFERENT questions and both are worth having.<br/>
        /// `app_version` hashes the dashboard entry and rollout policy: it changes with either, which is<br/>
        /// what an open tab compares to offer a refresh. `treg_version` is the released package version,<br/>
        /// which is what a release check needs — after publishing 0.9.0 there was no way to confirm from the<br/>
        /// live path which version was actually serving, only the commit id.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> MetaAsResponseAsync(
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}