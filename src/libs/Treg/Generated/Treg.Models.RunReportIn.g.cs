
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RunReportIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audit_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AuditId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exit_code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ExitCode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("verdict")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Verdict { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RunReportIn" /> class.
        /// </summary>
        /// <param name="auditId"></param>
        /// <param name="exitCode"></param>
        /// <param name="verdict"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RunReportIn(
            int auditId,
            int exitCode,
            string verdict)
        {
            this.AuditId = auditId;
            this.ExitCode = exitCode;
            this.Verdict = verdict ?? throw new global::System.ArgumentNullException(nameof(verdict));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RunReportIn" /> class.
        /// </summary>
        public RunReportIn()
        {
        }

    }
}