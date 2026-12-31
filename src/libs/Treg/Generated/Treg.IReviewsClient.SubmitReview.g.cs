#nullable enable

namespace Treg
{
    public partial interface IReviewsClient
    {
        /// <summary>
        /// Submit Review
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> SubmitReviewAsync(

            global::Treg.ReviewIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Review
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> SubmitReviewAsResponseAsync(

            global::Treg.ReviewIn request,
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Submit Review
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="callId"></param>
        /// <param name="usefulness"></param>
        /// <param name="reason"></param>
        /// <param name="rows"></param>
        /// <param name="basis">
        /// Default Value: impression
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> SubmitReviewAsync(
            string callId,
            global::Treg.ReviewInUsefulness usefulness,
            string? xTregOrg = default,
            string? reason = default,
            global::System.Collections.Generic.IList<global::Treg.MarkItem>? rows = default,
            global::Treg.ReviewInBasis? basis = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}