
#nullable enable

namespace Treg
{
    /// <summary>
    /// A dry run of a folder: the four files plus the inputs. Nothing is stored; every step is<br/>
    /// real and charged to the maker (`treg hub run .`).
    /// </summary>
    public sealed partial class RunIn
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputs")]
        public object? Inputs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunIn" /> class.
        /// </summary>
        /// <param name="manifest"></param>
        /// <param name="check"></param>
        /// <param name="readme"></param>
        /// <param name="script"></param>
        /// <param name="data"></param>
        /// <param name="inputs"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunIn(
            object manifest,
            object check,
            string readme,
            string? script,
            string? data,
            object? inputs)
        {
            this.Manifest = manifest ?? throw new global::System.ArgumentNullException(nameof(manifest));
            this.Script = script;
            this.Check = check ?? throw new global::System.ArgumentNullException(nameof(check));
            this.Readme = readme ?? throw new global::System.ArgumentNullException(nameof(readme));
            this.Data = data;
            this.Inputs = inputs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunIn" /> class.
        /// </summary>
        public RunIn()
        {
        }

    }
}