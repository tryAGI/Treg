
#nullable enable

namespace Treg
{
    /// <summary>
    /// The account, the active team and its balance in millionths of a US dollar.
    /// </summary>
    public sealed partial class HomeSummary
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account")]
        public string? Account { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("teams")]
        public long? Teams { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team")]
        public string? Team { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        public string? Role { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("catalog_tools")]
        public object? CatalogTools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balance_micro")]
        public long? BalanceMicro { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("own_tools")]
        public global::System.Collections.Generic.IList<string>? OwnTools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeSummary" /> class.
        /// </summary>
        /// <param name="account"></param>
        /// <param name="teams"></param>
        /// <param name="team"></param>
        /// <param name="role"></param>
        /// <param name="catalogTools"></param>
        /// <param name="balanceMicro"></param>
        /// <param name="ownTools"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HomeSummary(
            string? account,
            long? teams,
            string? team,
            string? role,
            object? catalogTools,
            long? balanceMicro,
            global::System.Collections.Generic.IList<string>? ownTools)
        {
            this.Account = account;
            this.Teams = teams;
            this.Team = team;
            this.Role = role;
            this.CatalogTools = catalogTools;
            this.BalanceMicro = balanceMicro;
            this.OwnTools = ownTools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HomeSummary" /> class.
        /// </summary>
        public HomeSummary()
        {
        }

    }
}