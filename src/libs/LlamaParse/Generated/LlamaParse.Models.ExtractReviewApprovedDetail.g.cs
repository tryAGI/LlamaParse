
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// What an `approved` entry records when validation rules still failed.
    /// </summary>
    public sealed partial class ExtractReviewApprovedDetail
    {
        /// <summary>
        /// Names of the validation rules the approved result fails.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_rules")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> FailedRules { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractReviewApprovedDetail" /> class.
        /// </summary>
        /// <param name="failedRules">
        /// Names of the validation rules the approved result fails.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExtractReviewApprovedDetail(
            global::System.Collections.Generic.IList<string> failedRules)
        {
            this.FailedRules = failedRules ?? throw new global::System.ArgumentNullException(nameof(failedRules));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtractReviewApprovedDetail" /> class.
        /// </summary>
        public ExtractReviewApprovedDetail()
        {
        }

    }
}