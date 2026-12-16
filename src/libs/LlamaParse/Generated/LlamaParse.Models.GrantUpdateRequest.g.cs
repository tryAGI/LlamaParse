
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Change the role a grant holds.
    /// </summary>
    public sealed partial class GrantUpdateRequest
    {
        /// <summary>
        /// The new role.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.GrantUpdateRequestRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.GrantUpdateRequestRole Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantUpdateRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// The new role.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GrantUpdateRequest(
            global::LlamaParse.GrantUpdateRequestRole role)
        {
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantUpdateRequest" /> class.
        /// </summary>
        public GrantUpdateRequest()
        {
        }

    }
}