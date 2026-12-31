
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ToolIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BaseUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle_id")]
        public int? BundleId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bindings")]
        public global::System.Collections.Generic.IList<object>? Bindings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret_id")]
        public int? SecretId { get; set; }

        /// <summary>
        /// Default Value: env
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("injector")]
        public string? Injector { get; set; }

        /// <summary>
        /// Default Value: header
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_in")]
        public string? AuthIn { get; set; }

        /// <summary>
        /// Default Value: Authorization
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_name")]
        public string? AuthName { get; set; }

        /// <summary>
        /// Default Value: Bearer {secret}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_format")]
        public string? AuthFormat { get; set; }

        /// <summary>
        /// Default Value: access_token
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret_field")]
        public string? SecretField { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("health_check")]
        public object? HealthCheck { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("examples")]
        public global::System.Collections.Generic.IList<object>? Examples { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cli")]
        public object? Cli { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Treg.JsonConverters.AnyOfJsonConverter<string, int?>))]
        public global::Treg.AnyOf<string, int?>? Project { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolIn" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="baseUrl"></param>
        /// <param name="bundleId"></param>
        /// <param name="bindings"></param>
        /// <param name="secretId"></param>
        /// <param name="injector">
        /// Default Value: env
        /// </param>
        /// <param name="authIn">
        /// Default Value: header
        /// </param>
        /// <param name="authName">
        /// Default Value: Authorization
        /// </param>
        /// <param name="authFormat">
        /// Default Value: Bearer {secret}
        /// </param>
        /// <param name="secretField">
        /// Default Value: access_token
        /// </param>
        /// <param name="healthCheck"></param>
        /// <param name="examples"></param>
        /// <param name="cli"></param>
        /// <param name="project"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ToolIn(
            string name,
            string baseUrl,
            int? bundleId,
            global::System.Collections.Generic.IList<object>? bindings,
            int? secretId,
            string? injector,
            string? authIn,
            string? authName,
            string? authFormat,
            string? secretField,
            object? healthCheck,
            global::System.Collections.Generic.IList<object>? examples,
            object? cli,
            global::Treg.AnyOf<string, int?>? project)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.BaseUrl = baseUrl ?? throw new global::System.ArgumentNullException(nameof(baseUrl));
            this.BundleId = bundleId;
            this.Bindings = bindings;
            this.SecretId = secretId;
            this.Injector = injector;
            this.AuthIn = authIn;
            this.AuthName = authName;
            this.AuthFormat = authFormat;
            this.SecretField = secretField;
            this.HealthCheck = healthCheck;
            this.Examples = examples;
            this.Cli = cli;
            this.Project = project;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolIn" /> class.
        /// </summary>
        public ToolIn()
        {
        }

    }
}