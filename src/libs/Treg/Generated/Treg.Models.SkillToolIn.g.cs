
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillToolIn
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
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bindings")]
        public global::System.Collections.Generic.IList<object>? Bindings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("health_check")]
        public object? HealthCheck { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("examples")]
        public global::System.Collections.Generic.IList<object>? Examples { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cli")]
        public object? Cli { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillToolIn" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="baseUrl"></param>
        /// <param name="bindings">
        /// Default Value: []
        /// </param>
        /// <param name="healthCheck"></param>
        /// <param name="examples">
        /// Default Value: []
        /// </param>
        /// <param name="cli"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillToolIn(
            string name,
            string baseUrl,
            global::System.Collections.Generic.IList<object>? bindings,
            object? healthCheck,
            global::System.Collections.Generic.IList<object>? examples,
            object? cli)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.BaseUrl = baseUrl ?? throw new global::System.ArgumentNullException(nameof(baseUrl));
            this.Bindings = bindings;
            this.HealthCheck = healthCheck;
            this.Examples = examples;
            this.Cli = cli;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillToolIn" /> class.
        /// </summary>
        public SkillToolIn()
        {
        }

    }
}