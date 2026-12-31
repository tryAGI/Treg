
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TopupIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount_usd")]
        public double? AmountUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkout_source")]
        public string? CheckoutSource { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TopupIn" /> class.
        /// </summary>
        /// <param name="amountUsd"></param>
        /// <param name="checkoutSource"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TopupIn(
            double? amountUsd,
            string? checkoutSource)
        {
            this.AmountUsd = amountUsd;
            this.CheckoutSource = checkoutSource;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TopupIn" /> class.
        /// </summary>
        public TopupIn()
        {
        }

    }
}