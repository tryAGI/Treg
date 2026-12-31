
#nullable enable

namespace Treg
{
    /// <summary>
    /// Tools that do the described job.
    /// </summary>
    public sealed partial class CatalogSearchAnswer
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("query")]
        public string? Query { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("count")]
        public long? Count { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("results")]
        public global::System.Collections.Generic.IList<global::Treg.CatalogTool>? Results { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hints")]
        public global::System.Collections.Generic.IList<string>? Hints { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogSearchAnswer" /> class.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="count"></param>
        /// <param name="total"></param>
        /// <param name="results"></param>
        /// <param name="hints"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CatalogSearchAnswer(
            string? query,
            long? count,
            long? total,
            global::System.Collections.Generic.IList<global::Treg.CatalogTool>? results,
            global::System.Collections.Generic.IList<string>? hints)
        {
            this.Query = query;
            this.Count = count;
            this.Total = total;
            this.Results = results;
            this.Hints = hints;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogSearchAnswer" /> class.
        /// </summary>
        public CatalogSearchAnswer()
        {
        }

    }
}