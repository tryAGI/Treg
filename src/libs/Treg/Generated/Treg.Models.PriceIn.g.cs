
#nullable enable

namespace Treg
{
    /// <summary>
    /// One PATCH, three knobs of the newest live version, none bumps the version: the seller's<br/>
    /// price, and the two distribution switches. At least one.
    /// </summary>
    public sealed partial class PriceIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("price_usd")]
        public double? PriceUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("listed")]
        public bool? Listed { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_log")]
        public bool? PublicLog { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PriceIn" /> class.
        /// </summary>
        /// <param name="priceUsd"></param>
        /// <param name="listed"></param>
        /// <param name="publicLog"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PriceIn(
            double? priceUsd,
            bool? listed,
            bool? publicLog)
        {
            this.PriceUsd = priceUsd;
            this.Listed = listed;
            this.PublicLog = publicLog;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PriceIn" /> class.
        /// </summary>
        public PriceIn()
        {
        }

    }
}