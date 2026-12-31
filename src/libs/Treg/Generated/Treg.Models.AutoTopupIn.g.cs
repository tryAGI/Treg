
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AutoTopupIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_usd")]
        public double? ThresholdUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount_usd")]
        public double? AmountUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_cap_usd")]
        public double? MonthlyCapUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("per_hour")]
        public int? PerHour { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("setup_url")]
        public bool? SetupUrl { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consent")]
        public bool? Consent { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoTopupIn" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="thresholdUsd"></param>
        /// <param name="amountUsd"></param>
        /// <param name="monthlyCapUsd"></param>
        /// <param name="perHour"></param>
        /// <param name="setupUrl">
        /// Default Value: true
        /// </param>
        /// <param name="consent">
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoTopupIn(
            bool enabled,
            double? thresholdUsd,
            double? amountUsd,
            double? monthlyCapUsd,
            int? perHour,
            bool? setupUrl,
            bool? consent)
        {
            this.Enabled = enabled;
            this.ThresholdUsd = thresholdUsd;
            this.AmountUsd = amountUsd;
            this.MonthlyCapUsd = monthlyCapUsd;
            this.PerHour = perHour;
            this.SetupUrl = setupUrl;
            this.Consent = consent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoTopupIn" /> class.
        /// </summary>
        public AutoTopupIn()
        {
        }

    }
}