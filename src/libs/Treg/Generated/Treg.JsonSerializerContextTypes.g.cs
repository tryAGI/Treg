
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Treg.AcceptIn? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.AccessIn? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Treg.AnyOf<string, int?>>? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.AnyOf<string, int?>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.AgentIn? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.AutoTopupIn? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.BundleUpdate? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CapIn? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CapabilityPinIn? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ComparisonIn? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ComparisonInChoice? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ConnectionRenameIn? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.DenyRuleIn? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.EndUserConnectIn? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.EndUserLimitsIn? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ExtraCredentialIn? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.FeedbackIn? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.FeedbackInCategory? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.GrantIn? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.HTTPValidationError? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Treg.ValidationError>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ValidationError? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.InviteIn? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.KeyNameIn? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.MarkIn? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.MarkInBasis? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Treg.MarkItem>? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.MarkItem? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.MarkItemVerdict? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.OAuthStartIn? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.OrgIn? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.OrgPatchIn? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.OrgSettingsIn? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.PriceIn? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ProjectIn? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.PublishIn? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ResourceRefIn? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ReviewIn? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ReviewInUsefulness? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ReviewInBasis? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.RoleIn? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.RunIn? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.RunReportIn? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SecretIn? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SecretUpdate? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SkillAnalyzeIn? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Treg.SkillFileIn>? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SkillFileIn? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SkillImportIn? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SkillIn? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Treg.SkillSecretIn>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SkillSecretIn? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Treg.SkillToolIn>? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SkillToolIn? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.SpendCapIn? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.TagBudgetIn? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.TokenConnectIn? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ToolIn? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ToolUpdate? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.TopupIn? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CatalogCost? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CatalogObserved? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CatalogDailyFree? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CatalogTool? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CatalogSearchAnswer? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Treg.CatalogTool>? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.CatalogToolDetails? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.HomeSummary? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.BalanceSummary? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Treg.ListProviderResourcesSource? Type78 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.AnyOf<string, int?>>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.ValidationError>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.MarkItem>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.SkillFileIn>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.SkillSecretIn>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.SkillToolIn>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Treg.CatalogTool>? ListType8 { get; set; }
    }
}