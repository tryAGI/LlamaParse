
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A parse job.
    /// </summary>
    public sealed partial class ParseJobResponse
    {
        /// <summary>
        /// Key/value tags associated with this job.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? UserMetadata { get; set; }

        /// <summary>
        /// Unique parse job identifier
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Creation datetime
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Update datetime
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Project this job belongs to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

        /// <summary>
        /// Current job status: PENDING, RUNNING, COMPLETED, FAILED, or CANCELLED
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.ParseJobResponseStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::LlamaParse.ParseJobResponseStatus Status { get; set; }

        /// <summary>
        /// Error details when status is FAILED
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_message")]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Machine-readable failure reason when status is FAILED; null if it has no code
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ParseJobResponseErrorCode?, string>))]
        public global::LlamaParse.AnyOf<global::LlamaParse.ParseJobResponseErrorCode?, string>? ErrorCode { get; set; }

        /// <summary>
        /// Optional display name for this parse job
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Parsing tier used for this job
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        public string? Tier { get; set; }

        /// <summary>
        /// Usage recorded against this job. Requires `expand=usage`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::LlamaParse.JobUsage? Usage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ParseJobResponse" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique parse job identifier
        /// </param>
        /// <param name="projectId">
        /// Project this job belongs to
        /// </param>
        /// <param name="status">
        /// Current job status: PENDING, RUNNING, COMPLETED, FAILED, or CANCELLED
        /// </param>
        /// <param name="userMetadata">
        /// Key/value tags associated with this job.
        /// </param>
        /// <param name="createdAt">
        /// Creation datetime
        /// </param>
        /// <param name="updatedAt">
        /// Update datetime
        /// </param>
        /// <param name="errorMessage">
        /// Error details when status is FAILED
        /// </param>
        /// <param name="errorCode">
        /// Machine-readable failure reason when status is FAILED; null if it has no code
        /// </param>
        /// <param name="name">
        /// Optional display name for this parse job
        /// </param>
        /// <param name="tier">
        /// Parsing tier used for this job
        /// </param>
        /// <param name="usage">
        /// Usage recorded against this job. Requires `expand=usage`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ParseJobResponse(
            string id,
            string projectId,
            global::LlamaParse.ParseJobResponseStatus status,
            global::System.Collections.Generic.Dictionary<string, string>? userMetadata,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            string? errorMessage,
            global::LlamaParse.AnyOf<global::LlamaParse.ParseJobResponseErrorCode?, string>? errorCode,
            string? name,
            string? tier,
            global::LlamaParse.JobUsage? usage)
        {
            this.UserMetadata = userMetadata;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.Status = status;
            this.ErrorMessage = errorMessage;
            this.ErrorCode = errorCode;
            this.Name = name;
            this.Tier = tier;
            this.Usage = usage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ParseJobResponse" /> class.
        /// </summary>
        public ParseJobResponse()
        {
        }

    }
}