#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Set Org Settings<br/>
        /// Set the team's own daily spend limit and which tag keys carry budgets. Admin+.<br/>
        /// The limit is the team's own rail, so it moves in either direction: any positive figure, or 0 to<br/>
        /// follow the deployment default (no limit, by default). Nothing is clamped silently — the value<br/>
        /// stored is the value sent.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetOrgSettingsAsync(
            int orgId,

            global::Treg.OrgSettingsIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Org Settings<br/>
        /// Set the team's own daily spend limit and which tag keys carry budgets. Admin+.<br/>
        /// The limit is the team's own rail, so it moves in either direction: any positive figure, or 0 to<br/>
        /// follow the deployment default (no limit, by default). Nothing is clamped silently — the value<br/>
        /// stored is the value sent.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetOrgSettingsAsResponseAsync(
            int orgId,

            global::Treg.OrgSettingsIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Org Settings<br/>
        /// Set the team's own daily spend limit and which tag keys carry budgets. Admin+.<br/>
        /// The limit is the team's own rail, so it moves in either direction: any positive figure, or 0 to<br/>
        /// follow the deployment default (no limit, by default). Nothing is clamped silently — the value<br/>
        /// stored is the value sent.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="dailyCapMicro"></param>
        /// <param name="memberDailySpendCapMicro"></param>
        /// <param name="platformOverflow"></param>
        /// <param name="archive"></param>
        /// <param name="ownKeyFallback"></param>
        /// <param name="publicSkills"></param>
        /// <param name="budgetDims"></param>
        /// <param name="primaryDim"></param>
        /// <param name="connectReturnHosts"></param>
        /// <param name="endUserDailyCapMicro"></param>
        /// <param name="endUserCallsPerDay"></param>
        /// <param name="endUserProviders"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetOrgSettingsAsync(
            int orgId,
            string? xTregOrg = default,
            int? dailyCapMicro = default,
            int? memberDailySpendCapMicro = default,
            bool? platformOverflow = default,
            bool? archive = default,
            bool? ownKeyFallback = default,
            bool? publicSkills = default,
            global::System.Collections.Generic.IList<string>? budgetDims = default,
            string? primaryDim = default,
            global::System.Collections.Generic.IList<string>? connectReturnHosts = default,
            int? endUserDailyCapMicro = default,
            int? endUserCallsPerDay = default,
            global::System.Collections.Generic.IList<string>? endUserProviders = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}