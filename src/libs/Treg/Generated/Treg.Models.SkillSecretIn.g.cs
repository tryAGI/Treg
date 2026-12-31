
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillSecretIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("local_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LocalName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// Default Value: env
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        public string? Kind { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillSecretIn" /> class.
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="value"></param>
        /// <param name="kind">
        /// Default Value: env
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillSecretIn(
            string localName,
            string value,
            string? kind)
        {
            this.LocalName = localName ?? throw new global::System.ArgumentNullException(nameof(localName));
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
            this.Kind = kind;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillSecretIn" /> class.
        /// </summary>
        public SkillSecretIn()
        {
        }

    }
}