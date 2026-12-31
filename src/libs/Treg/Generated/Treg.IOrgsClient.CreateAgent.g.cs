#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Create Agent<br/>
        /// Mint (or ROTATE) an agent token: a member identity for a machine caller, with its own cap, tool<br/>
        /// ACL and audit trail. Re-POSTing the same name rotates the token — the previous one dies here, the<br/>
        /// same instant-revocation idiom as the public token. Admin+; only an owner may mint an admin agent.<br/>
        /// On a ROTATE, a field the caller did not send is LEFT AS IT IS — a rotate replaces the token, never<br/>
        /// the agent's limits. Reading an absent field as its default would silently widen a scoped agent to<br/>
        /// every tool (`tool_access=None`), to unlimited calls (`daily_call_cap=-1`) and back to local runs<br/>
        /// (`local_run_enabled=True`) — the dashboard's Rotate button sends only {name, role, cap}, so this<br/>
        /// would fire on the ordinary path. Same shape `set_member_access` already uses for `project_access`.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CreateAgentAsync(
            int orgId,

            global::Treg.AgentIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Agent<br/>
        /// Mint (or ROTATE) an agent token: a member identity for a machine caller, with its own cap, tool<br/>
        /// ACL and audit trail. Re-POSTing the same name rotates the token — the previous one dies here, the<br/>
        /// same instant-revocation idiom as the public token. Admin+; only an owner may mint an admin agent.<br/>
        /// On a ROTATE, a field the caller did not send is LEFT AS IT IS — a rotate replaces the token, never<br/>
        /// the agent's limits. Reading an absent field as its default would silently widen a scoped agent to<br/>
        /// every tool (`tool_access=None`), to unlimited calls (`daily_call_cap=-1`) and back to local runs<br/>
        /// (`local_run_enabled=True`) — the dashboard's Rotate button sends only {name, role, cap}, so this<br/>
        /// would fire on the ordinary path. Same shape `set_member_access` already uses for `project_access`.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CreateAgentAsResponseAsync(
            int orgId,

            global::Treg.AgentIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Agent<br/>
        /// Mint (or ROTATE) an agent token: a member identity for a machine caller, with its own cap, tool<br/>
        /// ACL and audit trail. Re-POSTing the same name rotates the token — the previous one dies here, the<br/>
        /// same instant-revocation idiom as the public token. Admin+; only an owner may mint an admin agent.<br/>
        /// On a ROTATE, a field the caller did not send is LEFT AS IT IS — a rotate replaces the token, never<br/>
        /// the agent's limits. Reading an absent field as its default would silently widen a scoped agent to<br/>
        /// every tool (`tool_access=None`), to unlimited calls (`daily_call_cap=-1`) and back to local runs<br/>
        /// (`local_run_enabled=True`) — the dashboard's Rotate button sends only {name, role, cap}, so this<br/>
        /// would fire on the ordinary path. Same shape `set_member_access` already uses for `project_access`.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="name"></param>
        /// <param name="role">
        /// Default Value: member
        /// </param>
        /// <param name="dailyCallCap">
        /// Default Value: -1
        /// </param>
        /// <param name="dailySpendCapMicro"></param>
        /// <param name="toolAccess"></param>
        /// <param name="projectAccess"></param>
        /// <param name="localRunEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="promotedMember"></param>
        /// <param name="promotedClient"></param>
        /// <param name="pinnedTags"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> CreateAgentAsync(
            int orgId,
            string name,
            string? xTregOrg = default,
            string? role = default,
            int? dailyCallCap = default,
            int? dailySpendCapMicro = default,
            global::System.Collections.Generic.IList<string>? toolAccess = default,
            global::System.Collections.Generic.IList<object>? projectAccess = default,
            bool? localRunEnabled = default,
            string? promotedMember = default,
            string? promotedClient = default,
            object? pinnedTags = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}