#nullable enable

namespace LlamaParse.JsonConverters
{
    /// <inheritdoc />
    public sealed class QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType?>
    {
        /// <inheritdoc />
        public override global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType? Read(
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
                        return global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
