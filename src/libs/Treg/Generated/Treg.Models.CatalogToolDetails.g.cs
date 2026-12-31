
#nullable enable

namespace Treg
{
    /// <summary>
    /// Everything about one tool: parameters, price and the providers of the same job.
    /// </summary>
    public sealed partial class CatalogToolDetails
    {
        /// <summary>
        /// One callable tool of the catalog.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoint")]
        public global::Treg.CatalogTool? Endpoint { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public object? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("siblings")]
        public global::System.Collections.Generic.IList<global::Treg.CatalogTool>? Siblings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("siblings_ranked")]
        public bool? SiblingsRanked { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("related_capabilities")]
        public object? RelatedCapabilities { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routing")]
        public object? Routing { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_template")]
        public string? CallTemplate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("example_response")]
        public object? ExampleResponse { get; set; }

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
        /// Initializes a new instance of the <see cref="CatalogToolDetails" /> class.
        /// </summary>
        /// <param name="endpoint">
        /// One callable tool of the catalog.
        /// </param>
        /// <param name="provider"></param>
        /// <param name="siblings"></param>
        /// <param name="siblingsRanked"></param>
        /// <param name="relatedCapabilities"></param>
        /// <param name="routing"></param>
        /// <param name="callTemplate"></param>
        /// <param name="exampleResponse"></param>
        /// <param name="hints"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CatalogToolDetails(
            global::Treg.CatalogTool? endpoint,
            object? provider,
            global::System.Collections.Generic.IList<global::Treg.CatalogTool>? siblings,
            bool? siblingsRanked,
            object? relatedCapabilities,
            object? routing,
            string? callTemplate,
            object? exampleResponse,
            global::System.Collections.Generic.IList<string>? hints)
        {
            this.Endpoint = endpoint;
            this.Provider = provider;
            this.Siblings = siblings;
            this.SiblingsRanked = siblingsRanked;
            this.RelatedCapabilities = relatedCapabilities;
            this.Routing = routing;
            this.CallTemplate = callTemplate;
            this.ExampleResponse = exampleResponse;
            this.Hints = hints;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogToolDetails" /> class.
        /// </summary>
        public CatalogToolDetails()
        {
        }

    }
}