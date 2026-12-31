
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AccessIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_access")]
        public global::System.Collections.Generic.IList<string>? ToolAccess { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_access")]
        public global::System.Collections.Generic.IList<global::Treg.AnyOf<string, int?>>? ProjectAccess { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("local_run_enabled")]
        public bool? LocalRunEnabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessIn" /> class.
        /// </summary>
        /// <param name="toolAccess"></param>
        /// <param name="projectAccess"></param>
        /// <param name="localRunEnabled">
        /// Default Value: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AccessIn(
            global::System.Collections.Generic.IList<string>? toolAccess,
            global::System.Collections.Generic.IList<global::Treg.AnyOf<string, int?>>? projectAccess,
            bool? localRunEnabled)
        {
            this.ToolAccess = toolAccess;
            this.ProjectAccess = projectAccess;
            this.LocalRunEnabled = localRunEnabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessIn" /> class.
        /// </summary>
        public AccessIn()
        {
        }

    }
}