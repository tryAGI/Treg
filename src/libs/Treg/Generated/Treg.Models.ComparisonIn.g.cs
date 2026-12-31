
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ComparisonIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("comparison_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ComparisonId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choice")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Treg.JsonConverters.ComparisonInChoiceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Treg.ComparisonInChoice Choice { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ComparisonIn" /> class.
        /// </summary>
        /// <param name="comparisonId"></param>
        /// <param name="choice"></param>
        /// <param name="reason"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ComparisonIn(
            int comparisonId,
            global::Treg.ComparisonInChoice choice,
            string? reason)
        {
            this.ComparisonId = comparisonId;
            this.Choice = choice;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ComparisonIn" /> class.
        /// </summary>
        public ComparisonIn()
        {
        }

    }
}