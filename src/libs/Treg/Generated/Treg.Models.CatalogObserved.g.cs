
#nullable enable

namespace Treg
{
    /// <summary>
    /// What the calls Treg served to this tool say.
    /// </summary>
    public sealed partial class CatalogObserved
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("samples")]
        public long? Samples { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decided")]
        public long? Decided { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ok_rate")]
        public double? OkRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("p50_ms")]
        public double? P50Ms { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("p95_ms")]
        public double? P95Ms { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_ok_days")]
        public double? LastOkDays { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hit_rate")]
        public double? HitRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hit_samples")]
        public long? HitSamples { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogObserved" /> class.
        /// </summary>
        /// <param name="samples"></param>
        /// <param name="decided"></param>
        /// <param name="okRate"></param>
        /// <param name="p50Ms"></param>
        /// <param name="p95Ms"></param>
        /// <param name="lastOkDays"></param>
        /// <param name="hitRate"></param>
        /// <param name="hitSamples"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CatalogObserved(
            long? samples,
            long? decided,
            double? okRate,
            double? p50Ms,
            double? p95Ms,
            double? lastOkDays,
            double? hitRate,
            long? hitSamples)
        {
            this.Samples = samples;
            this.Decided = decided;
            this.OkRate = okRate;
            this.P50Ms = p50Ms;
            this.P95Ms = p95Ms;
            this.LastOkDays = lastOkDays;
            this.HitRate = hitRate;
            this.HitSamples = hitSamples;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogObserved" /> class.
        /// </summary>
        public CatalogObserved()
        {
        }

    }
}