#nullable enable

namespace Treg
{
    public partial interface ICatalogClient
    {
        /// <summary>
        /// Catalog Platform<br/>
        /// Open: one platform's operations, grouped by capability so the same job across providers sits<br/>
        /// on one row — that grouping is what makes comparison (and a future failover router) possible.<br/>
        /// By default the account/utility ("management") endpoints are dropped from every shape below — the<br/>
        /// browse view is data + action. `?include_hidden=1` returns the whole surface (each endpoint still<br/>
        /// carries `kind`, so a client can file the plumbing behind an expander); `hidden_count` always<br/>
        /// reports how many were set aside so a caller can label that expander without a second request.<br/>
        /// Each endpoint carries `observed`, what its served calls say, its call counts as lower bounds<br/>
        /// (`stats.CALL_BANDS`), and a called one `usage_rank`, its place by calls on this platform, so the<br/>
        /// shelf can lead with what agents actually use. A row the caller may call with `:free` carries `daily_free`, with the<br/>
        /// paste-ready `:free` line while available; its numbers make the answer the reader's own,<br/>
        /// never kept by a shared cache, and without them it is the same for every reader.
        /// </summary>
        /// <param name="slug"></param>
        /// <param name="includeHidden">
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CatalogPlatformAsync(
            string slug,
            int? includeHidden = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Catalog Platform<br/>
        /// Open: one platform's operations, grouped by capability so the same job across providers sits<br/>
        /// on one row — that grouping is what makes comparison (and a future failover router) possible.<br/>
        /// By default the account/utility ("management") endpoints are dropped from every shape below — the<br/>
        /// browse view is data + action. `?include_hidden=1` returns the whole surface (each endpoint still<br/>
        /// carries `kind`, so a client can file the plumbing behind an expander); `hidden_count` always<br/>
        /// reports how many were set aside so a caller can label that expander without a second request.<br/>
        /// Each endpoint carries `observed`, what its served calls say, its call counts as lower bounds<br/>
        /// (`stats.CALL_BANDS`), and a called one `usage_rank`, its place by calls on this platform, so the<br/>
        /// shelf can lead with what agents actually use. A row the caller may call with `:free` carries `daily_free`, with the<br/>
        /// paste-ready `:free` line while available; its numbers make the answer the reader's own,<br/>
        /// never kept by a shared cache, and without them it is the same for every reader.
        /// </summary>
        /// <param name="slug"></param>
        /// <param name="includeHidden">
        /// Default Value: 0
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> CatalogPlatformAsResponseAsync(
            string slug,
            int? includeHidden = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}