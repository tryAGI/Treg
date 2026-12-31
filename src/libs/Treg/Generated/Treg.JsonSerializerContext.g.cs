
#nullable enable

namespace Treg
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Treg.JsonConverters.ComparisonInChoiceJsonConverter),

            typeof(global::Treg.JsonConverters.ComparisonInChoiceNullableJsonConverter),

            typeof(global::Treg.JsonConverters.FeedbackInCategoryJsonConverter),

            typeof(global::Treg.JsonConverters.FeedbackInCategoryNullableJsonConverter),

            typeof(global::Treg.JsonConverters.MarkInBasisJsonConverter),

            typeof(global::Treg.JsonConverters.MarkInBasisNullableJsonConverter),

            typeof(global::Treg.JsonConverters.MarkItemVerdictJsonConverter),

            typeof(global::Treg.JsonConverters.MarkItemVerdictNullableJsonConverter),

            typeof(global::Treg.JsonConverters.ReviewInUsefulnessJsonConverter),

            typeof(global::Treg.JsonConverters.ReviewInUsefulnessNullableJsonConverter),

            typeof(global::Treg.JsonConverters.ReviewInBasisJsonConverter),

            typeof(global::Treg.JsonConverters.ReviewInBasisNullableJsonConverter),

            typeof(global::Treg.JsonConverters.ListProviderResourcesSourceJsonConverter),

            typeof(global::Treg.JsonConverters.ListProviderResourcesSourceNullableJsonConverter),

            typeof(global::Treg.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Treg.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Treg.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Treg.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Treg.JsonConverters.AnyOfJsonConverter<string, int?>),

            typeof(global::Treg.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.AcceptIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.AccessIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Treg.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.AnyOf<string, int?>), TypeInfoPropertyName = "AnyOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.AgentIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.AutoTopupIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.BundleUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CapIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CapabilityPinIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ComparisonIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ComparisonInChoice), TypeInfoPropertyName = "ComparisonInChoice2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ConnectionRenameIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.DenyRuleIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.EndUserConnectIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.EndUserLimitsIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ExtraCredentialIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.FeedbackIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.FeedbackInCategory), TypeInfoPropertyName = "FeedbackInCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.GrantIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.HTTPValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Treg.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.InviteIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.KeyNameIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.MarkIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.MarkInBasis), TypeInfoPropertyName = "MarkInBasis2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Treg.MarkItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.MarkItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.MarkItemVerdict), TypeInfoPropertyName = "MarkItemVerdict2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.OAuthStartIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.OrgIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.OrgPatchIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.OrgSettingsIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.PriceIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ProjectIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.PublishIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ResourceRefIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ReviewIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ReviewInUsefulness), TypeInfoPropertyName = "ReviewInUsefulness2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ReviewInBasis), TypeInfoPropertyName = "ReviewInBasis2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ReviewOffersIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.RoleIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.RunIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.RunReportIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SecretIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SecretUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SkillAnalyzeIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Treg.SkillFileIn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SkillFileIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SkillImportIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SkillIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Treg.SkillSecretIn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SkillSecretIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Treg.SkillToolIn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SkillToolIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.SpendCapIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.TagBudgetIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.TokenConnectIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ToolIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ToolUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.TopupIn))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CatalogCost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CatalogObserved))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CatalogDailyFree))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CatalogTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CatalogSearchAnswer))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Treg.CatalogTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.CatalogToolDetails))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.HomeSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.BalanceSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Treg.ListProviderResourcesSource), TypeInfoPropertyName = "ListProviderResourcesSource2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Treg.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Treg.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Treg.MarkItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Treg.SkillFileIn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Treg.SkillSecretIn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Treg.SkillToolIn>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Treg.CatalogTool>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}