#nullable enable

namespace Treg
{
    public partial interface IReferralsClient
    {
        /// <summary>
        /// Mint Referral Code<br/>
        /// Mint this person's referral code, or return the one they already have.<br/>
        /// Idempotent, so the dashboard can call it every time the page opens without checking first. Codes<br/>
        /// are minted here rather than at signup because most people never open this page, and a code<br/>
        /// nobody has seen is a unique index entry earning nothing.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> MintReferralCodeAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Mint Referral Code<br/>
        /// Mint this person's referral code, or return the one they already have.<br/>
        /// Idempotent, so the dashboard can call it every time the page opens without checking first. Codes<br/>
        /// are minted here rather than at signup because most people never open this page, and a code<br/>
        /// nobody has seen is a unique index entry earning nothing.
        /// </summary>
        /// <param name="xTregOrg"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Treg.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Treg.AutoSDKHttpResponse<string>> MintReferralCodeAsResponseAsync(
            string? xTregOrg = default,
            global::Treg.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}