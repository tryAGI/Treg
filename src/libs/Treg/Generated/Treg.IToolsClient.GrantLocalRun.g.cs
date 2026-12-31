#nullable enable

namespace Treg
{
    public partial interface IToolsClient
    {
        /// <summary>
        /// Grant Local Run<br/>
        /// Mint the process material for ONE local run of this tool's CLI: the audited, owner-opt-in<br/>
        /// exception to "values are never returned". OAuth secrets release only the expiring leaf; the<br/>
        /// deny check happens here, where the secret lives. Unlike /call (which injects server-side and<br/>
        /// leaks nothing), a grant HANDS the credential value to the caller's machine — so it needs member+<br/>
        /// (a viewer may call but not extract). Loosening this to a per-tool run ACL is a future policy knob.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GrantLocalRunAsync(
            string name,

            global::Treg.GrantIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Grant Local Run<br/>
        /// Mint the process material for ONE local run of this tool's CLI: the audited, owner-opt-in<br/>
        /// exception to "values are never returned". OAuth secrets release only the expiring leaf; the<br/>
        /// deny check happens here, where the secret lives. Unlike /call (which injects server-side and<br/>
        /// leaks nothing), a grant HANDS the credential value to the caller's machine — so it needs member+<br/>
        /// (a viewer may call but not extract). Loosening this to a per-tool run ACL is a future policy knob.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> GrantLocalRunAsResponseAsync(
            string name,

            global::Treg.GrantIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Grant Local Run<br/>
        /// Mint the process material for ONE local run of this tool's CLI: the audited, owner-opt-in<br/>
        /// exception to "values are never returned". OAuth secrets release only the expiring leaf; the<br/>
        /// deny check happens here, where the secret lives. Unlike /call (which injects server-side and<br/>
        /// leaks nothing), a grant HANDS the credential value to the caller's machine — so it needs member+<br/>
        /// (a viewer may call but not extract). Loosening this to a per-tool run ACL is a future policy knob.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="argv">
        /// Default Value: []
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> GrantLocalRunAsync(
            string name,
            string? xTregOrg = default,
            global::System.Collections.Generic.IList<string>? argv = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}