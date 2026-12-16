
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UploadFileMultipartApiV2ParseUploadPostRequest
    {
        /// <summary>
        /// The file to upload and parse.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("file")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] File { get; set; }

        /// <summary>
        /// The file to upload and parse.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// JSON-serialized parse configuration. Accepts the same options as `POST /api/v2/parse`, except `file_id` and `source_url`.<br/>
        /// Example: {"tier": "agentic", "version": "latest"}
        /// </summary>
        /// <example>{"tier": "agentic", "version": "latest"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("configuration")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Configuration { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadFileMultipartApiV2ParseUploadPostRequest" /> class.
        /// </summary>
        /// <param name="file">
        /// The file to upload and parse.
        /// </param>
        /// <param name="filename">
        /// The file to upload and parse.
        /// </param>
        /// <param name="configuration">
        /// JSON-serialized parse configuration. Accepts the same options as `POST /api/v2/parse`, except `file_id` and `source_url`.<br/>
        /// Example: {"tier": "agentic", "version": "latest"}
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UploadFileMultipartApiV2ParseUploadPostRequest(
            byte[] file,
            string filename,
            string configuration)
        {
            this.File = file ?? throw new global::System.ArgumentNullException(nameof(file));
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.Configuration = configuration ?? throw new global::System.ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadFileMultipartApiV2ParseUploadPostRequest" /> class.
        /// </summary>
        public UploadFileMultipartApiV2ParseUploadPostRequest()
        {
        }

    }
}