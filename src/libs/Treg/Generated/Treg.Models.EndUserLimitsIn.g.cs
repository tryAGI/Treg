
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class EndUserLimitsIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_cap_micro")]
        public int? DailyCapMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls_per_day")]
        public int? CallsPerDay { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EndUserLimitsIn" /> class.
        /// </summary>
        /// <param name="dailyCapMicro"></param>
        /// <param name="callsPerDay"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EndUserLimitsIn(
            int? dailyCapMicro,
            int? callsPerDay)
        {
            this.DailyCapMicro = dailyCapMicro;
            this.CallsPerDay = callsPerDay;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EndUserLimitsIn" /> class.
        /// </summary>
        public EndUserLimitsIn()
        {
        }

    }
}