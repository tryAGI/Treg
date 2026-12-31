
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ToolUpdate
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("base_url")]
        public string? BaseUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bindings")]
        public global::System.Collections.Generic.IList<object>? Bindings { get; set; }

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
        /// Initializes a new instance of the <see cref="ToolUpdate" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="baseUrl"></param>
        /// <param name="bindings"></param>
        /// <param name="healthCheck"></param>
        /// <param name="examples"></param>
        /// <param name="cli"></param>
        /// <param name="project"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ToolUpdate(
            string? name,
            string? baseUrl,
            global::System.Collections.Generic.IList<object>? bindings,
            object? healthCheck,
            global::System.Collections.Generic.IList<object>? examples,
            object? cli,
            global::Treg.AnyOf<string, int?>? project)
        {
            this.Name = name;
            this.BaseUrl = baseUrl;
            this.Bindings = bindings;
            this.HealthCheck = healthCheck;
            this.Examples = examples;
            this.Cli = cli;
            this.Project = project;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolUpdate" /> class.
        /// </summary>
        public ToolUpdate()
        {
        }

    }
}