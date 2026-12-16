#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace LlamaParse.JsonConverters
{
    /// <inheritdoc />
    public class PrincipalJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::LlamaParse.Principal>
    {
        /// <inheritdoc />
        public override global::LlamaParse.Principal Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.GrantPrincipalDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.GrantPrincipalDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::LlamaParse.GrantPrincipalDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::LlamaParse.UserPrincipal? user = default;
            if (discriminator?.Type == global::LlamaParse.GrantPrincipalDiscriminatorType.User)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.UserPrincipal), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.UserPrincipal> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::LlamaParse.UserPrincipal)}");
                user = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::LlamaParse.InvitePrincipal? invite = default;
            if (discriminator?.Type == global::LlamaParse.GrantPrincipalDiscriminatorType.Invite)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.InvitePrincipal), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.InvitePrincipal> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::LlamaParse.InvitePrincipal)}");
                invite = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::LlamaParse.Principal(
                discriminator?.Type,
                user,

                invite
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::LlamaParse.Principal value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsUser)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.UserPrincipal), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.UserPrincipal?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::LlamaParse.UserPrincipal).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUser(), typeInfo);
            }
            else if (value.IsInvite)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::LlamaParse.InvitePrincipal), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::LlamaParse.InvitePrincipal?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::LlamaParse.InvitePrincipal).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInvite(), typeInfo);
            }
        }
    }
}