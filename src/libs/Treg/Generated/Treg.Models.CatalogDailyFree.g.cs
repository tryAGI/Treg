
#nullable enable

namespace Treg
{
    /// <summary>
    /// Present when the tool can be called at no cost with `:free` after its id.
    /// </summary>
    public sealed partial class CatalogDailyFree
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("left")]
        public long? Left { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        public long? Limit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sponsored_by")]
        public object? SponsoredBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_max_usd")]
        public double? CallMaxUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_template")]
        public string? CallTemplate { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogDailyFree" /> class.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="limit"></param>
        /// <param name="sponsoredBy"></param>
        /// <param name="callMaxUsd"></param>
        /// <param name="callTemplate"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CatalogDailyFree(
            long? left,
            long? limit,
            object? sponsoredBy,
            double? callMaxUsd,
            string? callTemplate)
        {
            this.Left = left;
            this.Limit = limit;
            this.SponsoredBy = sponsoredBy;
            this.CallMaxUsd = callMaxUsd;
            this.CallTemplate = callTemplate;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogDailyFree" /> class.
        /// </summary>
        public CatalogDailyFree()
        {
        }

    }
}