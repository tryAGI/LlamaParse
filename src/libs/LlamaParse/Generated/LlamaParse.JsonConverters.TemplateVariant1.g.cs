#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace LlamaParse.JsonConverters
{
    /// <inheritdoc />
    public class TemplateVariant1JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::LlamaParse.TemplateVariant1>
    {
        /// <inheritdoc />
        public override global::LlamaParse.TemplateVariant1 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.ValidationRuleTemplateVariant1Discriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.ValidationRuleTemplateVariant1Discriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::LlamaParse.ValidationRuleTemplateVariant1Discriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::LlamaParse.SumRuleTemplate? sum = default;
            if (discriminator?.Type == global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType.Sum)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.SumRuleTemplate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.SumRuleTemplate> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::LlamaParse.SumRuleTemplate)}");
                sum = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::LlamaParse.RequiredWhenRuleTemplate? requiredWhen = default;
            if (discriminator?.Type == global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType.RequiredWhen)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.RequiredWhenRuleTemplate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.RequiredWhenRuleTemplate> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::LlamaParse.RequiredWhenRuleTemplate)}");
                requiredWhen = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::LlamaParse.FormatRuleTemplate? format = default;
            if (discriminator?.Type == global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType.Format)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.FormatRuleTemplate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.FormatRuleTemplate> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::LlamaParse.FormatRuleTemplate)}");
                format = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::LlamaParse.TemplateVariant1(
                discriminator?.Type,
                sum,

                requiredWhen,

                format
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::LlamaParse.TemplateVariant1 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsSum)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.SumRuleTemplate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.SumRuleTemplate?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::LlamaParse.SumRuleTemplate).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSum(), typeInfo);
            }
            else if (value.IsRequiredWhen)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.RequiredWhenRuleTemplate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.RequiredWhenRuleTemplate?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::LlamaParse.RequiredWhenRuleTemplate).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRequiredWhen(), typeInfo);
            }
            else if (value.IsFormat)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.FormatRuleTemplate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.FormatRuleTemplate?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::LlamaParse.FormatRuleTemplate).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickFormat(), typeInfo);
            }
        }
    }
}