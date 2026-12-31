
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InviteIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// Default Value: member
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        /// Default Value: 7
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_days")]
        public int? ExpiresDays { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("landing")]
        public string? Landing { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteIn" /> class.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="role">
        /// Default Value: member
        /// </param>
        /// <param name="expiresDays">
        /// Default Value: 7
        /// </param>
        /// <param name="toolAccess"></param>
        /// <param name="projectAccess"></param>
        /// <param name="localRunEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="landing"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InviteIn(
            string email,
            string? role,
            int? expiresDays,
            global::System.Collections.Generic.IList<string>? toolAccess,
            global::System.Collections.Generic.IList<global::Treg.AnyOf<string, int?>>? projectAccess,
            bool? localRunEnabled,
            string? landing)
        {
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.Role = role;
            this.ExpiresDays = expiresDays;
            this.ToolAccess = toolAccess;
            this.ProjectAccess = projectAccess;
            this.LocalRunEnabled = localRunEnabled;
            this.Landing = landing;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteIn" /> class.
        /// </summary>
        public InviteIn()
        {
        }

    }
}