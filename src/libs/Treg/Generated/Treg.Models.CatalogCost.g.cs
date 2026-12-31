
#nullable enable

namespace Treg
{
    /// <summary>
    /// What a call costs. `usd` is the price to plan with; `X-Treg-Cost-Micro` is the charge.
    /// </summary>
    public sealed partial class CatalogCost
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public object? Value { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        public string? Currency { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usd")]
        public double? Usd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usd_min")]
        public double? UsdMin { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("note")]
        public string? Note { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        public string? Confidence { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checked")]
        public string? Checked { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("varies")]
        public bool? Varies { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogCost" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <param name="currency"></param>
        /// <param name="unit"></param>
        /// <param name="usd"></param>
        /// <param name="usdMin"></param>
        /// <param name="note"></param>
        /// <param name="source"></param>
        /// <param name="confidence"></param>
        /// <param name="checked"></param>
        /// <param name="varies"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CatalogCost(
            string? type,
            object? value,
            string? currency,
            string? unit,
            double? usd,
            double? usdMin,
            string? note,
            string? source,
            string? confidence,
            string? @checked,
            bool? varies)
        {
            this.Type = type;
            this.Value = value;
            this.Currency = currency;
            this.Unit = unit;
            this.Usd = usd;
            this.UsdMin = usdMin;
            this.Note = note;
            this.Source = source;
            this.Confidence = confidence;
            this.Checked = @checked;
            this.Varies = varies;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogCost" /> class.
        /// </summary>
        public CatalogCost()
        {
        }

    }
}