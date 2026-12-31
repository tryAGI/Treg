
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillImportIn
    {
        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        public global::System.Collections.Generic.IList<global::Treg.SkillFileIn>? Files { get; set; }

        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("select")]
        public global::System.Collections.Generic.IList<string>? Select { get; set; }

        /// <summary>
        /// Default Value: {}
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("env_values")]
        public global::System.Collections.Generic.Dictionary<string, string>? EnvValues { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillImportIn" /> class.
        /// </summary>
        /// <param name="files">
        /// Default Value: []
        /// </param>
        /// <param name="select">
        /// Default Value: []
        /// </param>
        /// <param name="envValues">
        /// Default Value: {}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillImportIn(
            global::System.Collections.Generic.IList<global::Treg.SkillFileIn>? files,
            global::System.Collections.Generic.IList<string>? select,
            global::System.Collections.Generic.Dictionary<string, string>? envValues)
        {
            this.Files = files;
            this.Select = select;
            this.EnvValues = envValues;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillImportIn" /> class.
        /// </summary>
        public SkillImportIn()
        {
        }

    }
}