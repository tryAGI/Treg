
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SpendCapIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_spend_cap_micro")]
        public int? DailySpendCapMicro { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpendCapIn" /> class.
        /// </summary>
        /// <param name="dailySpendCapMicro"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpendCapIn(
            int? dailySpendCapMicro)
        {
            this.DailySpendCapMicro = dailySpendCapMicro;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpendCapIn" /> class.
        /// </summary>
        public SpendCapIn()
        {
        }

    }
}