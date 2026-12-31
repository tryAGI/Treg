
#nullable enable

namespace Treg
{
    /// <summary>
    /// The team's prepaid balance in millionths of a US dollar.
    /// </summary>
    public sealed partial class BalanceSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_id")]
        public long? OrgId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balance_micro")]
        public long? BalanceMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balance_usd")]
        public object? BalanceUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promo_grant_micro")]
        public long? PromoGrantMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signup_credit")]
        public string? SignupCredit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signup_credit_note")]
        public string? SignupCreditNote { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blocks")]
        public object? Blocks { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("holds")]
        public object? Holds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entries")]
        public object? Entries { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceSummary" /> class.
        /// </summary>
        /// <param name="orgId"></param>
        /// <param name="balanceMicro"></param>
        /// <param name="balanceUsd"></param>
        /// <param name="promoGrantMicro"></param>
        /// <param name="signupCredit"></param>
        /// <param name="signupCreditNote"></param>
        /// <param name="blocks"></param>
        /// <param name="holds"></param>
        /// <param name="entries"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BalanceSummary(
            long? orgId,
            long? balanceMicro,
            object? balanceUsd,
            long? promoGrantMicro,
            string? signupCredit,
            string? signupCreditNote,
            object? blocks,
            object? holds,
            object? entries)
        {
            this.OrgId = orgId;
            this.BalanceMicro = balanceMicro;
            this.BalanceUsd = balanceUsd;
            this.PromoGrantMicro = promoGrantMicro;
            this.SignupCredit = signupCredit;
            this.SignupCreditNote = signupCreditNote;
            this.Blocks = blocks;
            this.Holds = holds;
            this.Entries = entries;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BalanceSummary" /> class.
        /// </summary>
        public BalanceSummary()
        {
        }

    }
}