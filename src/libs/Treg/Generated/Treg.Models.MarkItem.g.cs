
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MarkItem
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verdict")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Treg.JsonConverters.MarkItemVerdictJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Treg.MarkItemVerdict Verdict { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        public string? Field { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkItem" /> class.
        /// </summary>
        /// <param name="verdict"></param>
        /// <param name="index"></param>
        /// <param name="field"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarkItem(
            global::Treg.MarkItemVerdict verdict,
            int? index,
            string? field)
        {
            this.Verdict = verdict;
            this.Index = index;
            this.Field = field;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarkItem" /> class.
        /// </summary>
        public MarkItem()
        {
        }

    }
}