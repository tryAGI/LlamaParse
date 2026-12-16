
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A user who holds a grant.
    /// </summary>
    public sealed partial class UserPrincipal
    {
        /// <summary>
        /// Always `user`.<br/>
        /// Default Value: user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// The user's ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// The user's email address, when known.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPrincipal" /> class.
        /// </summary>
        /// <param name="userId">
        /// The user's ID.
        /// </param>
        /// <param name="type">
        /// Always `user`.<br/>
        /// Default Value: user
        /// </param>
        /// <param name="email">
        /// The user's email address, when known.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserPrincipal(
            string userId,
            string? type,
            string? email)
        {
            this.Type = type;
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.Email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserPrincipal" /> class.
        /// </summary>
        public UserPrincipal()
        {
        }

    }
}