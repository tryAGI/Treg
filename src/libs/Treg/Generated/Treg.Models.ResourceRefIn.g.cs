
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResourceRefIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_ref")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ResourceRef { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_name")]
        public string? ResourceName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceRefIn" /> class.
        /// </summary>
        /// <param name="resourceRef"></param>
        /// <param name="resourceName"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceRefIn(
            string resourceRef,
            string? resourceName)
        {
            this.ResourceRef = resourceRef ?? throw new global::System.ArgumentNullException(nameof(resourceRef));
            this.ResourceName = resourceName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceRefIn" /> class.
        /// </summary>
        public ResourceRefIn()
        {
        }

    }
}