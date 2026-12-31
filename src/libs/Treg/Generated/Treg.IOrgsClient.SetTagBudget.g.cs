#nullable enable

namespace Treg
{
    public partial interface IOrgsClient
    {
        /// <summary>
        /// Set Tag Budget<br/>
        /// Set (or update) one limit — `PUT /orgs/1/budgets/customer/cust_8123 {"daily_cap_micro": 5000000}`.<br/>
        /// An UPSERT that leaves unsent fields alone, the same `model_fields_set` shape `create_agent` uses:<br/>
        /// a PUT that only flips `status` must not silently wipe the caps someone set last week.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="val"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SetTagBudgetAsync(
            int orgId,
            string dim,
            string val,

            global::Treg.TagBudgetIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Tag Budget<br/>
        /// Set (or update) one limit — `PUT /orgs/1/budgets/customer/cust_8123 {"daily_cap_micro": 5000000}`.<br/>
        /// An UPSERT that leaves unsent fields alone, the same `model_fields_set` shape `create_agent` uses:<br/>
        /// a PUT that only flips `status` must not silently wipe the caps someone set last week.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="val"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SetTagBudgetAsResponseAsync(
            int orgId,
            string dim,
            string val,

            global::Treg.TagBudgetIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Tag Budget<br/>
        /// Set (or update) one limit — `PUT /orgs/1/budgets/customer/cust_8123 {"daily_cap_micro": 5000000}`.<br/>
        /// An UPSERT that leaves unsent fields alone, the same `model_fields_set` shape `create_agent` uses:<br/>
        /// a PUT that only flips `status` must not silently wipe the caps someone set last week.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="dim"></param>
        /// <param name="val"></param>
        /// <param name="xTregOrg"></param>
        /// <param name="dailyCapMicro"></param>
        /// <param name="monthlyCapMicro"></param>
        /// <param name="callsPerDay"></param>
        /// <param name="status"></param>
        /// <param name="note"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SetTagBudgetAsync(
            int orgId,
            string dim,
            string val,
            string? xTregOrg = default,
            int? dailyCapMicro = default,
            int? monthlyCapMicro = default,
            int? callsPerDay = default,
            string? status = default,
            string? note = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}