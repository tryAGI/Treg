#nullable enable

namespace Treg.JsonConverters
{
    /// <inheritdoc />
    public sealed class MarkItemVerdictNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Treg.MarkItemVerdict?>
    {
        /// <inheritdoc />
        public override global::Treg.MarkItemVerdict? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Treg.MarkItemVerdictExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Treg.MarkItemVerdict)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Treg.MarkItemVerdict?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Treg.MarkItemVerdict? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Treg.MarkItemVerdictExtensions.ToValueString(value.Value));
            }
        }
    }
}
