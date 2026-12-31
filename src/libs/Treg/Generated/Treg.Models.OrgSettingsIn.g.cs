
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class OrgSettingsIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_cap_micro")]
        public int? DailyCapMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("member_daily_spend_cap_micro")]
        public int? MemberDailySpendCapMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_overflow")]
        public bool? PlatformOverflow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archive")]
        public bool? Archive { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("own_key_fallback")]
        public bool? OwnKeyFallback { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_skills")]
        public bool? PublicSkills { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget_dims")]
        public global::System.Collections.Generic.IList<string>? BudgetDims { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("primary_dim")]
        public string? PrimaryDim { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connect_return_hosts")]
        public global::System.Collections.Generic.IList<string>? ConnectReturnHosts { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_user_daily_cap_micro")]
        public int? EndUserDailyCapMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_user_calls_per_day")]
        public int? EndUserCallsPerDay { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_user_providers")]
        public global::System.Collections.Generic.IList<string>? EndUserProviders { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrgSettingsIn" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OrgSettingsIn(
            int? dailyCapMicro,
            int? memberDailySpendCapMicro,
            bool? platformOverflow,
            bool? archive,
            bool? ownKeyFallback,
            bool? publicSkills,
            global::System.Collections.Generic.IList<string>? budgetDims,
            string? primaryDim,
            global::System.Collections.Generic.IList<string>? connectReturnHosts,
            int? endUserDailyCapMicro,
            int? endUserCallsPerDay,
            global::System.Collections.Generic.IList<string>? endUserProviders)
        {
            this.DailyCapMicro = dailyCapMicro;
            this.MemberDailySpendCapMicro = memberDailySpendCapMicro;
            this.PlatformOverflow = platformOverflow;
            this.Archive = archive;
            this.OwnKeyFallback = ownKeyFallback;
            this.PublicSkills = publicSkills;
            this.BudgetDims = budgetDims;
            this.PrimaryDim = primaryDim;
            this.ConnectReturnHosts = connectReturnHosts;
            this.EndUserDailyCapMicro = endUserDailyCapMicro;
            this.EndUserCallsPerDay = endUserCallsPerDay;
            this.EndUserProviders = endUserProviders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrgSettingsIn" /> class.
        /// </summary>
        public OrgSettingsIn()
        {
        }

    }
}