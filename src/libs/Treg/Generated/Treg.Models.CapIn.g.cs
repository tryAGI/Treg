
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CapIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_call_cap")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int DailyCallCap { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CapIn" /> class.
        /// </summary>
        /// <param name="dailyCallCap"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CapIn(
            int dailyCallCap)
        {
            this.DailyCallCap = dailyCallCap;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapIn" /> class.
        /// </summary>
        public CapIn()
        {
        }

    }
}