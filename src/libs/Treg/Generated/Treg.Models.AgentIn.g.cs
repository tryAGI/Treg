
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Default Value: member
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        /// Default Value: -1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_call_cap")]
        public int? DailyCallCap { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_spend_cap_micro")]
        public int? DailySpendCapMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_access")]
        public global::System.Collections.Generic.IList<string>? ToolAccess { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_access")]
        public global::System.Collections.Generic.IList<object>? ProjectAccess { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("local_run_enabled")]
        public bool? LocalRunEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promoted_member")]
        public string? PromotedMember { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("promoted_client")]
        public string? PromotedClient { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pinned_tags")]
        public object? PinnedTags { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIn" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="role">
        /// Default Value: member
        /// </param>
        /// <param name="dailyCallCap">
        /// Default Value: -1
        /// </param>
        /// <param name="dailySpendCapMicro"></param>
        /// <param name="toolAccess"></param>
        /// <param name="projectAccess"></param>
        /// <param name="localRunEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="promotedMember"></param>
        /// <param name="promotedClient"></param>
        /// <param name="pinnedTags"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentIn(
            string name,
            string? role,
            int? dailyCallCap,
            int? dailySpendCapMicro,
            global::System.Collections.Generic.IList<string>? toolAccess,
            global::System.Collections.Generic.IList<object>? projectAccess,
            bool? localRunEnabled,
            string? promotedMember,
            string? promotedClient,
            object? pinnedTags)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Role = role;
            this.DailyCallCap = dailyCallCap;
            this.DailySpendCapMicro = dailySpendCapMicro;
            this.ToolAccess = toolAccess;
            this.ProjectAccess = projectAccess;
            this.LocalRunEnabled = localRunEnabled;
            this.PromotedMember = promotedMember;
            this.PromotedClient = promotedClient;
            this.PinnedTags = pinnedTags;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIn" /> class.
        /// </summary>
        public AgentIn()
        {
        }

    }
}