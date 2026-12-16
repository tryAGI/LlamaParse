
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A pending invitation that holds a grant until someone accepts it.
    /// </summary>
    public sealed partial class InvitePrincipal
    {
        /// <summary>
        /// Always `invite`.<br/>
        /// Default Value: invite
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// The email address the invitation was sent to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InvitePrincipal" /> class.
        /// </summary>
        /// <param name="email">
        /// The email address the invitation was sent to.
        /// </param>
        /// <param name="type">
        /// Always `invite`.<br/>
        /// Default Value: invite
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InvitePrincipal(
            string email,
            string? type)
        {
            this.Type = type;
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvitePrincipal" /> class.
        /// </summary>
        public InvitePrincipal()
        {
        }

    }
}