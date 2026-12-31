
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GrantIn
    {
        /// <summary>
        /// Default Value: []
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("argv")]
        public global::System.Collections.Generic.IList<string>? Argv { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantIn" /> class.
        /// </summary>
        /// <param name="argv">
        /// Default Value: []
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GrantIn(
            global::System.Collections.Generic.IList<string>? argv)
        {
            this.Argv = argv;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantIn" /> class.
        /// </summary>
        public GrantIn()
        {
        }

    }
}