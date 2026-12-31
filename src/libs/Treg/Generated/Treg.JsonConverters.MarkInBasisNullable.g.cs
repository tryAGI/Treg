#nullable enable

namespace Treg.JsonConverters
{
    /// <inheritdoc />
    public sealed class MarkInBasisNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Treg.MarkInBasis?>
    {
        /// <inheritdoc />
        public override global::Treg.MarkInBasis? Read(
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
                        return global::Treg.MarkInBasisExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Treg.MarkInBasis)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Treg.MarkInBasis?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Treg.MarkInBasis? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Treg.MarkInBasisExtensions.ToValueString(value.Value));
            }
        }
    }
}
