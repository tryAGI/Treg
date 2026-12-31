
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TagBudgetIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_cap_micro")]
        public int? DailyCapMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_cap_micro")]
        public int? MonthlyCapMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("calls_per_day")]
        public int? CallsPerDay { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("note")]
        public string? Note { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TagBudgetIn" /> class.
        /// </summary>
        /// <param name="dailyCapMicro"></param>
        /// <param name="monthlyCapMicro"></param>
        /// <param name="callsPerDay"></param>
        /// <param name="status"></param>
        /// <param name="note"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TagBudgetIn(
            int? dailyCapMicro,
            int? monthlyCapMicro,
            int? callsPerDay,
            string? status,
            string? note)
        {
            this.DailyCapMicro = dailyCapMicro;
            this.MonthlyCapMicro = monthlyCapMicro;
            this.CallsPerDay = callsPerDay;
            this.Status = status;
            this.Note = note;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TagBudgetIn" /> class.
        /// </summary>
        public TagBudgetIn()
        {
        }

    }
}