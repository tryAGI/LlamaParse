
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The grants a member holds in an organization after their access was set.
    /// </summary>
    public sealed partial class MemberAccessResponse
    {
        /// <summary>
        /// The member's user ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// The member's grants, newest first: one per role in the request, so at most 1001.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("grants")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::LlamaParse.Grant> Grants { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAccessResponse" /> class.
        /// </summary>
        /// <param name="userId">
        /// The member's user ID.
        /// </param>
        /// <param name="grants">
        /// The member's grants, newest first: one per role in the request, so at most 1001.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberAccessResponse(
            string userId,
            global::System.Collections.Generic.IList<global::LlamaParse.Grant> grants)
        {
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.Grants = grants ?? throw new global::System.ArgumentNullException(nameof(grants));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberAccessResponse" /> class.
        /// </summary>
        public MemberAccessResponse()
        {
        }

    }
}