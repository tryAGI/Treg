
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CapabilityPinIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("capability")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Capability { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityPinIn" /> class.
        /// </summary>
        /// <param name="capability"></param>
        /// <param name="provider"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CapabilityPinIn(
            string capability,
            string provider)
        {
            this.Capability = capability ?? throw new global::System.ArgumentNullException(nameof(capability));
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityPinIn" /> class.
        /// </summary>
        public CapabilityPinIn()
        {
        }

    }
}