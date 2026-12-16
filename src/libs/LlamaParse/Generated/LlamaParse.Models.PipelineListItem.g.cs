
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A pipeline returned by the legacy list endpoint.
    /// </summary>
    public sealed partial class PipelineListItem
    {
        /// <summary>
        /// Unique identifier
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid ProjectId { get; set; }

        /// <summary>
        /// The ID of the EmbeddingModelConfig this pipeline is using.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("embedding_model_config_id")]
        public global::System.Guid? EmbeddingModelConfigId { get; set; }

        /// <summary>
        /// The embedding model configuration for this pipeline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("embedding_model_config")]
        public global::LlamaParse.EmbeddingModelConfig? EmbeddingModelConfig { get; set; }

        /// <summary>
        /// Type of pipeline. Either PLAYGROUND or MANAGED.<br/>
        /// Default Value: MANAGED
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pipeline_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.PipelineTypeJsonConverter))]
        public global::LlamaParse.PipelineType? PipelineType { get; set; }

        /// <summary>
        /// The ID of the ManagedPipeline this playground pipeline is linked to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managed_pipeline_id")]
        public global::System.Guid? ManagedPipelineId { get; set; }

        /// <summary>
        /// Configuration for the sparse model used in hybrid search.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sparse_model_config")]
        public global::LlamaParse.SparseModelConfig? SparseModelConfig { get; set; }

        /// <summary>
        /// Hashes for the configuration of the pipeline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("config_hash")]
        public global::LlamaParse.PipelineConfigurationHashes? ConfigHash { get; set; }

        /// <summary>
        /// Configuration for the transformation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transform_config")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>))]
        public global::LlamaParse.AnyOf<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>? TransformConfig { get; set; }

        /// <summary>
        /// Preset retrieval parameters for the pipeline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preset_retrieval_parameters")]
        public global::LlamaParse.PresetRetrievalParams? PresetRetrievalParameters { get; set; }

        /// <summary>
        /// Settings that can be configured for how to use LlamaParse to parse files within a LlamaCloud pipeline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("llama_parse_parameters")]
        public global::LlamaParse.LlamaParseParameters? LlamaParseParameters { get; set; }

        /// <summary>
        /// The data sink for the pipeline. If None, the pipeline will use the fully managed data sink.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_sink")]
        public global::LlamaParse.DataSink? DataSink { get; set; }

        /// <summary>
        /// Status of the pipeline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public global::LlamaParse.PipelineListItemStatus? Status { get; set; }

        /// <summary>
        /// Current deletion progress, or null if no details are available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deletion_status")]
        public global::LlamaParse.PipelineDeletionStatusV1? DeletionStatus { get; set; }

        /// <summary>
        /// Metadata configuration for the pipeline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_config")]
        public global::LlamaParse.PipelineMetadataConfig? MetadataConfig { get; set; }

        /// <summary>
        /// Embedding configuration, or null when unavailable for a legacy pipeline.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("embedding_config")]
        public global::LlamaParse.EmbeddingConfigVariant13? EmbeddingConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PipelineListItem" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier
        /// </param>
        /// <param name="name"></param>
        /// <param name="projectId"></param>
        /// <param name="createdAt">
        /// Creation datetime
        /// </param>
        /// <param name="updatedAt">
        /// Update datetime
        /// </param>
        /// <param name="embeddingModelConfigId">
        /// The ID of the EmbeddingModelConfig this pipeline is using.
        /// </param>
        /// <param name="embeddingModelConfig">
        /// The embedding model configuration for this pipeline.
        /// </param>
        /// <param name="pipelineType">
        /// Type of pipeline. Either PLAYGROUND or MANAGED.<br/>
        /// Default Value: MANAGED
        /// </param>
        /// <param name="managedPipelineId">
        /// The ID of the ManagedPipeline this playground pipeline is linked to.
        /// </param>
        /// <param name="sparseModelConfig">
        /// Configuration for the sparse model used in hybrid search.
        /// </param>
        /// <param name="configHash">
        /// Hashes for the configuration of the pipeline.
        /// </param>
        /// <param name="transformConfig">
        /// Configuration for the transformation.
        /// </param>
        /// <param name="presetRetrievalParameters">
        /// Preset retrieval parameters for the pipeline.
        /// </param>
        /// <param name="llamaParseParameters">
        /// Settings that can be configured for how to use LlamaParse to parse files within a LlamaCloud pipeline.
        /// </param>
        /// <param name="dataSink">
        /// The data sink for the pipeline. If None, the pipeline will use the fully managed data sink.
        /// </param>
        /// <param name="status">
        /// Status of the pipeline.
        /// </param>
        /// <param name="deletionStatus">
        /// Current deletion progress, or null if no details are available.
        /// </param>
        /// <param name="metadataConfig">
        /// Metadata configuration for the pipeline.
        /// </param>
        /// <param name="embeddingConfig">
        /// Embedding configuration, or null when unavailable for a legacy pipeline.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PipelineListItem(
            global::System.Guid id,
            string name,
            global::System.Guid projectId,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            global::System.Guid? embeddingModelConfigId,
            global::LlamaParse.EmbeddingModelConfig? embeddingModelConfig,
            global::LlamaParse.PipelineType? pipelineType,
            global::System.Guid? managedPipelineId,
            global::LlamaParse.SparseModelConfig? sparseModelConfig,
            global::LlamaParse.PipelineConfigurationHashes? configHash,
            global::LlamaParse.AnyOf<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>? transformConfig,
            global::LlamaParse.PresetRetrievalParams? presetRetrievalParameters,
            global::LlamaParse.LlamaParseParameters? llamaParseParameters,
            global::LlamaParse.DataSink? dataSink,
            global::LlamaParse.PipelineListItemStatus? status,
            global::LlamaParse.PipelineDeletionStatusV1? deletionStatus,
            global::LlamaParse.PipelineMetadataConfig? metadataConfig,
            global::LlamaParse.EmbeddingConfigVariant13? embeddingConfig)
        {
            this.Id = id;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ProjectId = projectId;
            this.EmbeddingModelConfigId = embeddingModelConfigId;
            this.EmbeddingModelConfig = embeddingModelConfig;
            this.PipelineType = pipelineType;
            this.ManagedPipelineId = managedPipelineId;
            this.SparseModelConfig = sparseModelConfig;
            this.ConfigHash = configHash;
            this.TransformConfig = transformConfig;
            this.PresetRetrievalParameters = presetRetrievalParameters;
            this.LlamaParseParameters = llamaParseParameters;
            this.DataSink = dataSink;
            this.Status = status;
            this.DeletionStatus = deletionStatus;
            this.MetadataConfig = metadataConfig;
            this.EmbeddingConfig = embeddingConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PipelineListItem" /> class.
        /// </summary>
        public PipelineListItem()
        {
        }

    }
}