
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReviewIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usefulness")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Treg.JsonConverters.ReviewInUsefulnessJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Treg.ReviewInUsefulness Usefulness { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rows")]
        public global::System.Collections.Generic.IList<global::Treg.MarkItem>? Rows { get; set; }

        /// <summary>
        /// Default Value: impression
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("basis")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Treg.JsonConverters.ReviewInBasisJsonConverter))]
        public global::Treg.ReviewInBasis? Basis { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReviewIn" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="usefulness"></param>
        /// <param name="reason"></param>
        /// <param name="rows"></param>
        /// <param name="basis">
        /// Default Value: impression
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReviewIn(
            string callId,
            global::Treg.ReviewInUsefulness usefulness,
            string? reason,
            global::System.Collections.Generic.IList<global::Treg.MarkItem>? rows,
            global::Treg.ReviewInBasis? basis)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Usefulness = usefulness;
            this.Reason = reason;
            this.Rows = rows;
            this.Basis = basis;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReviewIn" /> class.
        /// </summary>
        public ReviewIn()
        {
        }

    }
}