#nullable enable

namespace LlamaParse.JsonConverters
{
    /// <inheritdoc />
    public sealed class GetParseJobCompletionApiV2ParseJobIdCompletionGetConditionNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition?>
    {
        /// <inheritdoc />
        public override global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition? Read(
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
                        return global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetConditionExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetConditionExtensions.ToValueString(value.Value));
            }
        }
    }
}
