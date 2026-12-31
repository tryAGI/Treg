
#nullable enable

namespace Treg
{
    /// <summary>
    /// The four files a maker ships, as fields. Same shape as the folder, one request.
    /// </summary>
    public sealed partial class PublishIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("manifest")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Manifest { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("script")]
        public string? Script { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("check")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Check { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("readme")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Readme { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public string? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PublishIn" /> class.
        /// </summary>
        /// <param name="manifest"></param>
        /// <param name="check"></param>
        /// <param name="readme"></param>
        /// <param name="script"></param>
        /// <param name="data"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PublishIn(
            object manifest,
            object check,
            string readme,
            string? script,
            string? data)
        {
            this.Manifest = manifest ?? throw new global::System.ArgumentNullException(nameof(manifest));
            this.Script = script;
            this.Check = check ?? throw new global::System.ArgumentNullException(nameof(check));
            this.Readme = readme ?? throw new global::System.ArgumentNullException(nameof(readme));
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublishIn" /> class.
        /// </summary>
        public PublishIn()
        {
        }

    }
}