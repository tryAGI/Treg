
#nullable enable

namespace Treg
{
    /// <summary>
    /// One callable tool of the catalog.
    /// </summary>
    public sealed partial class CatalogTool
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider_display")]
        public string? ProviderDisplay { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("summary")]
        public string? Summary { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        public string? Method { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        public string? Path { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        public string? Tier { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        public string? Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        public string? Domain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("call_template")]
        public string? CallTemplate { get; set; }

        /// <summary>
        /// What a call costs. `usd` is the price to plan with; `X-Treg-Cost-Micro` is the charge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        public global::Treg.CatalogCost? Cost { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        public object? Input { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("test_request")]
        public object? TestRequest { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("miss")]
        public object? Miss { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capability")]
        public string? Capability { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capability_description")]
        public string? CapabilityDescription { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform")]
        public string? Platform { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_label")]
        public string? PlatformLabel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("routed_children")]
        public global::System.Collections.Generic.IList<string>? RoutedChildren { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_eligible")]
        public bool? PlatformEligible { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platform_blocked")]
        public object? PlatformBlocked { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_note")]
        public string? StatusNote { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("superseded_by")]
        public string? SupersededBy { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verified")]
        public object? Verified { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("added")]
        public string? Added { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("docs_url")]
        public string? DocsUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score")]
        public double? Score { get; set; }

        /// <summary>
        /// What the calls Treg served to this tool say.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("observed")]
        public global::Treg.CatalogObserved? Observed { get; set; }

        /// <summary>
        /// Present when the tool can be called at no cost with `:free` after its id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_free")]
        public global::Treg.CatalogDailyFree? DailyFree { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("async")]
        public object? Async { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogTool" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="provider"></param>
        /// <param name="providerDisplay"></param>
        /// <param name="name"></param>
        /// <param name="summary"></param>
        /// <param name="method"></param>
        /// <param name="path"></param>
        /// <param name="scope"></param>
        /// <param name="tier"></param>
        /// <param name="kind"></param>
        /// <param name="domain"></param>
        /// <param name="callTemplate"></param>
        /// <param name="cost">
        /// What a call costs. `usd` is the price to plan with; `X-Treg-Cost-Micro` is the charge.
        /// </param>
        /// <param name="input"></param>
        /// <param name="testRequest"></param>
        /// <param name="miss"></param>
        /// <param name="capability"></param>
        /// <param name="capabilityDescription"></param>
        /// <param name="platform"></param>
        /// <param name="platformLabel"></param>
        /// <param name="routedChildren"></param>
        /// <param name="platformEligible"></param>
        /// <param name="platformBlocked"></param>
        /// <param name="status"></param>
        /// <param name="statusNote"></param>
        /// <param name="supersededBy"></param>
        /// <param name="verified"></param>
        /// <param name="added"></param>
        /// <param name="docsUrl"></param>
        /// <param name="score"></param>
        /// <param name="observed">
        /// What the calls Treg served to this tool say.
        /// </param>
        /// <param name="dailyFree">
        /// Present when the tool can be called at no cost with `:free` after its id.
        /// </param>
        /// <param name="async"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CatalogTool(
            string id,
            string? provider,
            string? providerDisplay,
            string? name,
            string? summary,
            string? method,
            string? path,
            string? scope,
            string? tier,
            string? kind,
            string? domain,
            string? callTemplate,
            global::Treg.CatalogCost? cost,
            object? input,
            object? testRequest,
            object? miss,
            string? capability,
            string? capabilityDescription,
            string? platform,
            string? platformLabel,
            global::System.Collections.Generic.IList<string>? routedChildren,
            bool? platformEligible,
            object? platformBlocked,
            string? status,
            string? statusNote,
            string? supersededBy,
            object? verified,
            string? added,
            string? docsUrl,
            double? score,
            global::Treg.CatalogObserved? observed,
            global::Treg.CatalogDailyFree? dailyFree,
            object? async)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Provider = provider;
            this.ProviderDisplay = providerDisplay;
            this.Name = name;
            this.Summary = summary;
            this.Method = method;
            this.Path = path;
            this.Scope = scope;
            this.Tier = tier;
            this.Kind = kind;
            this.Domain = domain;
            this.CallTemplate = callTemplate;
            this.Cost = cost;
            this.Input = input;
            this.TestRequest = testRequest;
            this.Miss = miss;
            this.Capability = capability;
            this.CapabilityDescription = capabilityDescription;
            this.Platform = platform;
            this.PlatformLabel = platformLabel;
            this.RoutedChildren = routedChildren;
            this.PlatformEligible = platformEligible;
            this.PlatformBlocked = platformBlocked;
            this.Status = status;
            this.StatusNote = statusNote;
            this.SupersededBy = supersededBy;
            this.Verified = verified;
            this.Added = added;
            this.DocsUrl = docsUrl;
            this.Score = score;
            this.Observed = observed;
            this.DailyFree = dailyFree;
            this.Async = async;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogTool" /> class.
        /// </summary>
        public CatalogTool()
        {
        }

    }
}