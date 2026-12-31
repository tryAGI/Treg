
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillIn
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
        [global::System.Text.Json.Serialization.JsonPropertyName("recipe")]
        public string? Recipe { get; set; }

        /// <summary>
        /// Default Value: {}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        public global::System.Collections.Generic.Dictionary<string, string>? Files { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secrets")]
        public global::System.Collections.Generic.IList<global::Treg.SkillSecretIn>? Secrets { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::Treg.SkillToolIn>? Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillIn" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="recipe"></param>
        /// <param name="files">
        /// Default Value: {}
        /// </param>
        /// <param name="secrets">
        /// Default Value: []
        /// </param>
        /// <param name="tools">
        /// Default Value: []
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillIn(
            string name,
            string? recipe,
            global::System.Collections.Generic.Dictionary<string, string>? files,
            global::System.Collections.Generic.IList<global::Treg.SkillSecretIn>? secrets,
            global::System.Collections.Generic.IList<global::Treg.SkillToolIn>? tools)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Recipe = recipe;
            this.Files = files;
            this.Secrets = secrets;
            this.Tools = tools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillIn" /> class.
        /// </summary>
        public SkillIn()
        {
        }

    }
}