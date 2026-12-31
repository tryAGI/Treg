
#nullable enable

namespace Treg
{
    /// <summary>
    /// Two modes. BYO: supply client_id/client_secret/auth_uri/token_uri/scopes yourself.<br/>
    /// REGISTRY: supply `provider` (+ optional `capability`) and treg fills all of it from its own<br/>
    /// approved app — see oauth_providers.py.
    /// </summary>
    public sealed partial class OAuthStartIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        public string? Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capability")]
        public string? Capability { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connection_id")]
        public int? ConnectionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_id")]
        public string? ClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client_secret")]
        public string? ClientSecret { get; set; }

        /// <summary>
        /// Default Value: https://accounts.google.com/o/oauth2/auth
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_uri")]
        public string? AuthUri { get; set; }

        /// <summary>
        /// Default Value: https://oauth2.googleapis.com/token
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_uri")]
        public string? TokenUri { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<string>? Scopes { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redirect_uri")]
        public string? RedirectUri { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OAuthStartIn" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="provider"></param>
        /// <param name="capability"></param>
        /// <param name="connectionId"></param>
        /// <param name="clientId"></param>
        /// <param name="clientSecret"></param>
        /// <param name="authUri">
        /// Default Value: https://accounts.google.com/o/oauth2/auth
        /// </param>
        /// <param name="tokenUri">
        /// Default Value: https://oauth2.googleapis.com/token
        /// </param>
        /// <param name="scopes">
        /// Default Value: []
        /// </param>
        /// <param name="redirectUri"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OAuthStartIn(
            string? name,
            string? provider,
            string? capability,
            int? connectionId,
            string? clientId,
            string? clientSecret,
            string? authUri,
            string? tokenUri,
            global::System.Collections.Generic.IList<string>? scopes,
            string? redirectUri)
        {
            this.Name = name;
            this.Provider = provider;
            this.Capability = capability;
            this.ConnectionId = connectionId;
            this.ClientId = clientId;
            this.ClientSecret = clientSecret;
            this.AuthUri = authUri;
            this.TokenUri = tokenUri;
            this.Scopes = scopes;
            this.RedirectUri = redirectUri;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OAuthStartIn" /> class.
        /// </summary>
        public OAuthStartIn()
        {
        }

    }
}