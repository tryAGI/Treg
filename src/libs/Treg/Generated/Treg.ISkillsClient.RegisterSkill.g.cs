#nullable enable

namespace Treg
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// Register Skill<br/>
        /// Register a skill from a raw payload (recipe + secrets + tools). The dashboard's folder importer<br/>
        /// and the CLI build this same payload; the shared core is `_register_skill_bundle`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> RegisterSkillAsync(

            global::Treg.SkillIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Register Skill<br/>
        /// Register a skill from a raw payload (recipe + secrets + tools). The dashboard's folder importer<br/>
        /// and the CLI build this same payload; the shared core is `_register_skill_bundle`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> RegisterSkillAsResponseAsync(

            global::Treg.SkillIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Register Skill<br/>
        /// Register a skill from a raw payload (recipe + secrets + tools). The dashboard's folder importer<br/>
        /// and the CLI build this same payload; the shared core is `_register_skill_bundle`.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="recipe"></param>
        /// <param name="files">
        /// Default Value: {}
        /// </param>
        /// <param name="secrets">
        /// Default Value: []
        /// </param>
        /// <param name="tools">
        /// Default Value: []
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> RegisterSkillAsync(
            string name,
            string? xTregOrg = default,
            string? recipe = default,
            global::System.Collections.Generic.Dictionary<string, string>? files = default,
            global::System.Collections.Generic.IList<global::Treg.SkillSecretIn>? secrets = default,
            global::System.Collections.Generic.IList<global::Treg.SkillToolIn>? tools = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}