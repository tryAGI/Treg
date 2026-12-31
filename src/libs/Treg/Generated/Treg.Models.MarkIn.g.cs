
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MarkIn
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
        [global::System.Text.Json.Serialization.JsonPropertyName("basis")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Treg.JsonConverters.MarkInBasisJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Treg.MarkInBasis Basis { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Treg.MarkItem>? Items { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checked")]
        public int? Checked { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evidence_call_id")]
        public string? EvidenceCallId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("note")]
        public string? Note { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("replaces")]
        public int? Replaces { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkIn" /> class.
        /// </summary>
        /// <param name="callId"></param>
        /// <param name="basis"></param>
        /// <param name="items"></param>
        /// <param name="checked"></param>
        /// <param name="evidenceCallId"></param>
        /// <param name="note"></param>
        /// <param name="replaces"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarkIn(
            string callId,
            global::Treg.MarkInBasis basis,
            global::System.Collections.Generic.IList<global::Treg.MarkItem>? items,
            int? @checked,
            string? evidenceCallId,
            string? note,
            int? replaces)
        {
            this.CallId = callId ?? throw new global::System.ArgumentNullException(nameof(callId));
            this.Basis = basis;
            this.Items = items;
            this.Checked = @checked;
            this.EvidenceCallId = evidenceCallId;
            this.Note = note;
            this.Replaces = replaces;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkIn" /> class.
        /// </summary>
        public MarkIn()
        {
        }

    }
}