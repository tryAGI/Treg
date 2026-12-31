#nullable enable

namespace Treg
{
    public partial interface ICatalogClient
    {
        /// <summary>
        /// Catalog Search<br/>
        /// Open: free-text search across the whole catalog — the DISCOVER half of the loop.<br/>
        /// An agent that knows what it wants ("tiktok comments") shouldn't have to guess which platform<br/>
        /// shelf hides it. Ranking is plain token matching (see `catalog_store.search`) so results are<br/>
        /// reproducible and explainable; equal scores — the common case, not the edge — then break on what<br/>
        /// treg has MEASURED and on price, so the cut stops being file order. `hints` carries the next<br/>
        /// command, since finding the endpoint is never the goal — inspecting or calling it is.<br/>
        /// `added_within_days` and `sort=newest` (catalog.md "`added`") list recently added tools, with or<br/>
        /// without words; absent, this route answers exactly as it did before them.<br/>
        /// `engine=agent` answers with the search an agent's `catalog_search` gets (the same use case, the<br/>
        /// judged answer where it runs, the same records), in this route's row shape: the CLI's search.<br/>
        /// Absent, the route is the plain keyword search it always was.<br/>
        /// The header `X-Treg-Task`, percent-encoded, may carry one sentence on the whole job, which an<br/>
        /// agent's search uses to pick the skill it names (`skill_suggestion.suggest`). A header, because a<br/>
        /// URL is written to access logs.<br/>
        /// `free` keeps only the tools a caller may try at no cost (`search_app.free_page`), with or<br/>
        /// without words. Whatever the page, a row the caller may call with `:free` carries `daily_free`<br/>
        /// (`daily_free.offers`).
        /// </summary>
        /// <param name="q"></param>
        /// <param name="limit">
        /// Default Value: 25
        /// </param>
        /// <param name="addedWithinDays"></param>
        /// <param name="sort"></param>
        /// <param name="engine"></param>
        /// <param name="free">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.CatalogSearchAnswer> CatalogSearchAsync(
            string? q = default,
            int? limit = default,
            int? addedWithinDays = default,
            string? sort = default,
            string? engine = default,
            bool? free = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Catalog Search<br/>
        /// Open: free-text search across the whole catalog — the DISCOVER half of the loop.<br/>
        /// An agent that knows what it wants ("tiktok comments") shouldn't have to guess which platform<br/>
        /// shelf hides it. Ranking is plain token matching (see `catalog_store.search`) so results are<br/>
        /// reproducible and explainable; equal scores — the common case, not the edge — then break on what<br/>
        /// treg has MEASURED and on price, so the cut stops being file order. `hints` carries the next<br/>
        /// command, since finding the endpoint is never the goal — inspecting or calling it is.<br/>
        /// `added_within_days` and `sort=newest` (catalog.md "`added`") list recently added tools, with or<br/>
        /// without words; absent, this route answers exactly as it did before them.<br/>
        /// `engine=agent` answers with the search an agent's `catalog_search` gets (the same use case, the<br/>
        /// judged answer where it runs, the same records), in this route's row shape: the CLI's search.<br/>
        /// Absent, the route is the plain keyword search it always was.<br/>
        /// The header `X-Treg-Task`, percent-encoded, may carry one sentence on the whole job, which an<br/>
        /// agent's search uses to pick the skill it names (`skill_suggestion.suggest`). A header, because a<br/>
        /// URL is written to access logs.<br/>
        /// `free` keeps only the tools a caller may try at no cost (`search_app.free_page`), with or<br/>
        /// without words. Whatever the page, a row the caller may call with `:free` carries `daily_free`<br/>
        /// (`daily_free.offers`).
        /// </summary>
        /// <param name="q"></param>
        /// <param name="limit">
        /// Default Value: 25
        /// </param>
        /// <param name="addedWithinDays"></param>
        /// <param name="sort"></param>
        /// <param name="engine"></param>
        /// <param name="free">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<global::Treg.CatalogSearchAnswer>> CatalogSearchAsResponseAsync(
            string? q = default,
            int? limit = default,
            int? addedWithinDays = default,
            string? sort = default,
            string? engine = default,
            bool? free = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}