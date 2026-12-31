
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FeedbackIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("category")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Treg.JsonConverters.FeedbackInCategoryJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Treg.FeedbackInCategory Category { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_ids")]
        public global::System.Collections.Generic.IList<string>? CallIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint_id")]
        public string? EndpointId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackIn" /> class.
        /// </summary>
        /// <param name="category"></param>
        /// <param name="message"></param>
        /// <param name="callIds"></param>
        /// <param name="endpointId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FeedbackIn(
            global::Treg.FeedbackInCategory category,
            string message,
            global::System.Collections.Generic.IList<string>? callIds,
            string? endpointId)
        {
            this.Category = category;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.CallIds = callIds;
            this.EndpointId = endpointId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackIn" /> class.
        /// </summary>
        public FeedbackIn()
        {
        }

    }
}