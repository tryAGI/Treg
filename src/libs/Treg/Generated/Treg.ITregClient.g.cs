
#nullable enable

namespace Treg
{
    /// <summary>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface ITregClient : global::System.IDisposable
    {
        /// <summary>
        /// The HttpClient instance.
        /// </summary>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <summary>
        /// The base URL for the API.
        /// </summary>
        public System.Uri? BaseUri { get; }

        /// <summary>
        /// The authorizations to use for the requests.
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.EndPointAuthorization> Authorizations { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the response content should be read as a string.
        /// True by default in debug builds, false otherwise.
        /// When false, successful responses are deserialized directly from the response stream for better performance.
        /// Error responses are always read as strings regardless of this setting,
        /// ensuring <see cref="ApiException.ResponseBody"/> is populated.
        /// </summary>
        public bool ReadResponseAsString { get; set; }
        /// <summary>
        /// Client-wide request defaults such as headers, query parameters, retries, and timeout.
        /// </summary>
        public global::Treg.AutoSDKClientOptions Options { get; }


        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        ///
        /// </summary>
        public ActivityClient Activity { get; }

        /// <summary>
        ///
        /// </summary>
        public AgentsClient Agents { get; }

        /// <summary>
        ///
        /// </summary>
        public AuthClient Auth { get; }

        /// <summary>
        ///
        /// </summary>
        public BillingClient Billing { get; }

        /// <summary>
        ///
        /// </summary>
        public BundlesClient Bundles { get; }

        /// <summary>
        ///
        /// </summary>
        public CallsClient Calls { get; }

        /// <summary>
        ///
        /// </summary>
        public CatalogClient Catalog { get; }

        /// <summary>
        ///
        /// </summary>
        public ComparisonsClient Comparisons { get; }

        /// <summary>
        ///
        /// </summary>
        public ConnectionsClient Connections { get; }

        /// <summary>
        ///
        /// </summary>
        public EndUsersClient EndUsers { get; }

        /// <summary>
        ///
        /// </summary>
        public FeedbackClient Feedback { get; }

        /// <summary>
        ///
        /// </summary>
        public HealthClient Health { get; }

        /// <summary>
        ///
        /// </summary>
        public HomeClient Home { get; }

        /// <summary>
        ///
        /// </summary>
        public HubClient Hub { get; }

        /// <summary>
        ///
        /// </summary>
        public InvitesClient Invites { get; }

        /// <summary>
        ///
        /// </summary>
        public MarksClient Marks { get; }

        /// <summary>
        ///
        /// </summary>
        public MeClient Me { get; }

        /// <summary>
        ///
        /// </summary>
        public MediaClient Media { get; }

        /// <summary>
        ///
        /// </summary>
        public MetaClient Meta { get; }

        /// <summary>
        ///
        /// </summary>
        public OauthClient Oauth { get; }

        /// <summary>
        ///
        /// </summary>
        public OrgsClient Orgs { get; }

        /// <summary>
        ///
        /// </summary>
        public ReferralsClient Referrals { get; }

        /// <summary>
        ///
        /// </summary>
        public ReviewsClient Reviews { get; }

        /// <summary>
        ///
        /// </summary>
        public RunClient Run { get; }

        /// <summary>
        ///
        /// </summary>
        public RunsClient Runs { get; }

        /// <summary>
        ///
        /// </summary>
        public SecretsClient Secrets { get; }

        /// <summary>
        ///
        /// </summary>
        public SkillsClient Skills { get; }

        /// <summary>
        ///
        /// </summary>
        public TasksClient Tasks { get; }

        /// <summary>
        ///
        /// </summary>
        public ToolsClient Tools { get; }

        /// <summary>
        ///
        /// </summary>
        public UsageClient Usage { get; }

    }
}