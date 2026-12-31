
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SkillAnalyzeIn
    {
        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("files")]
        public global::System.Collections.Generic.IList<global::Treg.SkillFileIn>? Files { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillAnalyzeIn" /> class.
        /// </summary>
        /// <param name="files">
        /// Default Value: []
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SkillAnalyzeIn(
            global::System.Collections.Generic.IList<global::Treg.SkillFileIn>? files)
        {
            this.Files = files;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SkillAnalyzeIn" /> class.
        /// </summary>
        public SkillAnalyzeIn()
        {
        }

    }
}