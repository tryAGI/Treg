#nullable enable

namespace Treg.JsonConverters
{
    /// <inheritdoc />
    public sealed class ReviewInUsefulnessNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Treg.ReviewInUsefulness?>
    {
        /// <inheritdoc />
        public override global::Treg.ReviewInUsefulness? Read(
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
                        return global::Treg.ReviewInUsefulnessExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Treg.ReviewInUsefulness)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Treg.ReviewInUsefulness?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Treg.ReviewInUsefulness? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Treg.ReviewInUsefulnessExtensions.ToValueString(value.Value));
            }
        }
    }
}
