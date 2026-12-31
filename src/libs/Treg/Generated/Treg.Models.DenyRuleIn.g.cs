
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DenyRuleIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("host")]
        public string? Host { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path_prefix")]
        public string? PathPrefix { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        public string? Method { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public int? UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public int? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("note")]
        public string? Note { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DenyRuleIn" /> class.
        /// </summary>
        /// <param name="host"></param>
        /// <param name="pathPrefix"></param>
        /// <param name="method"></param>
        /// <param name="userId"></param>
        /// <param name="projectId"></param>
        /// <param name="note"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DenyRuleIn(
            string? host,
            string? pathPrefix,
            string? method,
            int? userId,
            int? projectId,
            string? note)
        {
            this.Host = host;
            this.PathPrefix = pathPrefix;
            this.Method = method;
            this.UserId = userId;
            this.ProjectId = projectId;
            this.Note = note;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DenyRuleIn" /> class.
        /// </summary>
        public DenyRuleIn()
        {
        }

    }
}