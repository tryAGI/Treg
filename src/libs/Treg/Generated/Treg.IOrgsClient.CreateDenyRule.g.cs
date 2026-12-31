#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Create Deny Rule<br/>
        /// Block calls to a host / path / method for the whole team, or for one member or agent (admin+).<br/>
        /// Enforced on the proxy AND both run tiers, and it applies to every role including owner — a deny<br/>
        /// rule is a guardrail, not a permission tier.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CreateDenyRuleAsync(
            int orgId,

            global::Treg.DenyRuleIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Deny Rule<br/>
        /// Block calls to a host / path / method for the whole team, or for one member or agent (admin+).<br/>
        /// Enforced on the proxy AND both run tiers, and it applies to every role including owner — a deny<br/>
        /// rule is a guardrail, not a permission tier.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CreateDenyRuleAsResponseAsync(
            int orgId,

            global::Treg.DenyRuleIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Deny Rule<br/>
        /// Block calls to a host / path / method for the whole team, or for one member or agent (admin+).<br/>
        /// Enforced on the proxy AND both run tiers, and it applies to every role including owner — a deny<br/>
        /// rule is a guardrail, not a permission tier.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="host"></param>
        /// <param name="pathPrefix"></param>
        /// <param name="method"></param>
        /// <param name="userId"></param>
        /// <param name="projectId"></param>
        /// <param name="note"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> CreateDenyRuleAsync(
            int orgId,
            string? xTregOrg = default,
            string? host = default,
            string? pathPrefix = default,
            string? method = default,
            int? userId = default,
            int? projectId = default,
            string? note = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}