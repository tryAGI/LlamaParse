
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>), TypeInfoPropertyName = "CloudAstraDBVectorStore_7213cc45d352cf78")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>), TypeInfoPropertyName = "CloudBoxDataSource_44c4d8909c0abf11")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>?), TypeInfoPropertyName = "CloudAstraDBVectorStore_2b857d4e76ac6e71")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>?), TypeInfoPropertyName = "CloudBoxDataSource_ee99e0e6ec633008")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AdvancedModeTransformConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.NoneSegmentationConfig, global::LlamaParse.PageSegmentationConfig, global::LlamaParse.ElementSegmentationConfig>), TypeInfoPropertyName = "AnyOfNoneSegmentationConfigPageSegmentationConfigElementSegmentationConfig2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.NoneSegmentationConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PageSegmentationConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ElementSegmentationConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.NoneChunkingConfig, global::LlamaParse.CharacterChunkingConfig, global::LlamaParse.TokenChunkingConfig, global::LlamaParse.SentenceChunkingConfig, global::LlamaParse.SemanticChunkingConfig>), TypeInfoPropertyName = "AnyOfNoneChunkingConfigCharacterChunkingConfigTokenChunkingConfigSentenceChunkingConfigSemanticChunkingConfig2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.NoneChunkingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CharacterChunkingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TokenChunkingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SentenceChunkingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SemanticChunkingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AgentData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AgentDataAggregateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AggregateGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AggregateGroup))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AgentDataCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AgentDataSearchResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AgentData>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AgentDataUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AggregateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::LlamaParse.FilterOperation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FilterOperation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AttachmentRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeConfigurationEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeParsingConf))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<double?, string>), TypeInfoPropertyName = "AnyOfDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, string>), TypeInfoPropertyName = "AnyOfInt32String2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeConfigurationEntryMinComplexity), TypeInfoPropertyName = "AutoModeConfigurationEntryMinComplexity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeCropBox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeIgnoreOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeParsingConfTier), TypeInfoPropertyName = "AutoModeParsingConfTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.AutoModeParsingConfVersion?, string>), TypeInfoPropertyName = "AnyOfAutoModeParsingConfVersionString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeParsingConfVersion), TypeInfoPropertyName = "AutoModeParsingConfVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeParsingConfSpecializedChartParsing), TypeInfoPropertyName = "AutoModeParsingConfSpecializedChartParsing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeSpatialTextOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModePresentationOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoTransformConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AzureOpenAIEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AzureOpenAIEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BBox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchJobConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.WebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchJobReference))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.BatchResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, global::System.Guid?>), TypeInfoPropertyName = "AnyOfStringGuid2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchResponseStatus), TypeInfoPropertyName = "BatchResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.BatchResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BedrockEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BedrockEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BodyImportPipelineMetadataApiV1PipelinesPipelineIdMetadataPut))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BodyRunJobOnFileApiV1ExtractionJobsFilePost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BodyScreenshotApiV1ParsingScreenshotPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BodyUploadFileApiV1BetaFilesPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BodyUploadFileApiV1ParsingUploadPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ParserLanguages>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParserLanguages), TypeInfoPropertyName = "ParserLanguages2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsingMode), TypeInfoPropertyName = "ParsingMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FailPageMode), TypeInfoPropertyName = "FailPageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BodyUploadFileToDirectoryApiV1BetaDirectoriesDirectoryIdFilesUploadPost))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BoxAuthMechanism), TypeInfoPropertyName = "BoxAuthMechanism2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ChatData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PresetRetrievalParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LLMParameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ChatInputParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.InputMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.InputMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ChatMessage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.MessageAnnotation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MessageAnnotation))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MessageRole), TypeInfoPropertyName = "MessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ChatParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ChatSessionSummary))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.JobMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ChatSessionSummarySharedAccess), TypeInfoPropertyName = "ChatSessionSummarySharedAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyConfigurationWarning))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyConfigurationWarningCode), TypeInfoPropertyName = "ClassifyConfigurationWarningCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2Configuration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ClassifyV2Rule>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2Rule))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2ParsingConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ClassifyV2JobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobResponseStatus), TypeInfoPropertyName = "ClassifyV2JobResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobResponseDocumentInputType), TypeInfoPropertyName = "ClassifyV2JobResponseDocumentInputType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ClassifyConfigurationWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2Result))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2Parameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudAstraDBVectorStore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudAzStorageBlobDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudAzureAISearchVectorStore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudBoxDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudConfluenceDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FailureHandlingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudDocument))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudDocumentCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudGoogleDriveDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudJiraDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudJiraDataSourceV2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudJiraDataSourceV2ApiVersion), TypeInfoPropertyName = "CloudJiraDataSourceV2ApiVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudMilvusVectorStore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudMongoDBAtlasVectorSearch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudNotionPageDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudOneDriveDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudPineconeVectorStore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudPostgresVectorStore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PGVectorHNSWSettings))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudQdrantVectorStore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudS3DataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudSharepointDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudSlackDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CodeItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.BBox>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CohereEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CohereEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CompositeRetrievalMode), TypeInfoPropertyName = "CompositeRetrievalMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CompositeRetrievalParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ReRankConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CompositeRetrievalResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.CompositeRetrievedTextNodeWithScore>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CompositeRetrievedTextNodeWithScore))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PageScreenshotNodeWithScore>))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PageScreenshotNodeWithScore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PageFigureNodeWithScore>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PageFigureNodeWithScore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CompositeRetrievedTextNode))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurableDataSinkNames), TypeInfoPropertyName = "ConfigurableDataSinkNames2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurableDataSourceNames), TypeInfoPropertyName = "ConfigurableDataSourceNames2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Parameters2), TypeInfoPropertyName = "Parameters22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitV1Parameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2Parameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseV2Parameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SpreadsheetV1Parameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UntypedParameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationCreateRequestParametersDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationCreateRequestParametersDiscriminatorProductType), TypeInfoPropertyName = "ConfigurationCreateRequestParametersDiscriminatorProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationInUseDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ConfigurationReference>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationReference))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationInUseResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ConfigurationResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationReferenceKind), TypeInfoPropertyName = "ConfigurationReferenceKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationReferenceProductType), TypeInfoPropertyName = "ConfigurationReferenceProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationResponseProductType), TypeInfoPropertyName = "ConfigurationResponseProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Parameters), TypeInfoPropertyName = "Parameters2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationResponseParametersDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationResponseParametersDiscriminatorProductType), TypeInfoPropertyName = "ConfigurationResponseParametersDiscriminatorProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParametersVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationUpdateRequestParametersVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductType), TypeInfoPropertyName = "ConfigurationUpdateRequestParametersVariant1DiscriminatorProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSink))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSinkCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSinkQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.DataSink>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSinkUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfObjectIListObjectStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSourceReaderVersionMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSourceCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSourceReaderVersionMetadataReaderVersion), TypeInfoPropertyName = "DataSourceReaderVersionMetadataReaderVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSourceSyncRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSourceUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DeleteRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectRetrievalParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.RetrieverPipeline>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrieverPipeline))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryConflictDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryConflictResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryCreateRequestType), TypeInfoPropertyName = "DirectoryCreateRequestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryFileBulkDeleteRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryFileCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::LlamaParse.MetadataValue>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryFileQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.DirectoryFileResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryFileResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PresignedUrl))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryFileUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.DirectoryResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryResponseType), TypeInfoPropertyName = "DirectoryResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DocumentChunkMode), TypeInfoPropertyName = "DocumentChunkMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DocumentCountByStatusResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfig), TypeInfoPropertyName = "EmbeddingConfig2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GeminiEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HuggingFaceInferenceAPIEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.OpenAIEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VertexAIEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigEmbeddingConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigEmbeddingConfigDiscriminatorType), TypeInfoPropertyName = "EmbeddingModelConfigEmbeddingConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfig2), TypeInfoPropertyName = "EmbeddingConfig22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigCreateEmbeddingConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType), TypeInfoPropertyName = "EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfigVariant14))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigUpdateEmbeddingConfigVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType), TypeInfoPropertyName = "EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractAgent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractAgentCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, string>), TypeInfoPropertyName = "AnyOfObjectString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractAgentQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ExtractAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractAgentUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigPriority), TypeInfoPropertyName = "ExtractConfigPriority2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractTarget), TypeInfoPropertyName = "ExtractTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractMode), TypeInfoPropertyName = "ExtractMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PublicModelName), TypeInfoPropertyName = "PublicModelName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ExtractModels?, string>), TypeInfoPropertyName = "AnyOfExtractModelsString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractModels), TypeInfoPropertyName = "ExtractModels2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigurationTier), TypeInfoPropertyName = "ExtractConfigurationTier2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigurationExtractionTarget), TypeInfoPropertyName = "ExtractConfigurationExtractionTarget2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigurationParseTier), TypeInfoPropertyName = "ExtractConfigurationParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJob))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobStatus), TypeInfoPropertyName = "ExtractJobStatus2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.File))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobCreatePriority), TypeInfoPropertyName = "ExtractJobCreatePriority2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobCreateBatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractedFieldMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractResultset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::System.Collections.Generic.IList<object>>), TypeInfoPropertyName = "AnyOfObjectIListObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewApproveRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewApprovedDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewCreatedDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewCreatedDetailOrigin), TypeInfoPropertyName = "ExtractReviewCreatedDetailOrigin2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewEventKind), TypeInfoPropertyName = "ExtractReviewEventKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ExtractReviewCreatedDetail, global::LlamaParse.ExtractReviewRejectedDetail, global::LlamaParse.ExtractReviewSignedOffDetail>), TypeInfoPropertyName = "AnyOfExtractReviewCreatedDetailExtractReviewRejectedDetailExtractReviewSignedOffDetail2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewRejectedDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewSignedOffDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewEventListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ExtractReviewEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFieldAction))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFieldActionAction), TypeInfoPropertyName = "ExtractReviewFieldActionAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFieldChange))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFieldChangeChange), TypeInfoPropertyName = "ExtractReviewFieldChangeChange2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFieldsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ExtractReviewFieldChange>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFlag))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFlagReason), TypeInfoPropertyName = "ExtractReviewFlagReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFlagCell))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewRejectRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewResponseStatus), TypeInfoPropertyName = "ExtractReviewResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::LlamaParse.ExtractReviewFieldAction>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ExtractReviewFlag>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewRevisionRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractState), TypeInfoPropertyName = "ExtractState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractSchemaGenerateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractSchemaGenerateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractSchemaValidateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractSchemaValidateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractStatelessRequest))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileData))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2Job))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2JobMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2JobCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2JobQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ExtractV2Job>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2ParametersTier), TypeInfoPropertyName = "ExtractV2ParametersTier2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2ParametersExtractionTarget), TypeInfoPropertyName = "ExtractV2ParametersExtractionTarget2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2ParametersParseTier), TypeInfoPropertyName = "ExtractV2ParametersParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2SchemaGenerateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2SchemaValidateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2SchemaValidateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractValidationResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ValidationRuleResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationRuleResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FailedFormsPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FailedMarkdownPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FailedStructuredPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileAttachmentListResponse))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.FileAttachmentMetadata>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileAttachmentMetadata))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileCountByStatusResponse))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileFilter))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileFindEntry))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileFindParams))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileFindResult))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.FileFindEntry>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileGrepMatch))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileGrepParams))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileGrepResult))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.FileGrepMatch>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileQueryRequest))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileQueryResponseV2))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.FileV2>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileV2))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileReadParams))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FileReadResult))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FilterCondition), TypeInfoPropertyName = "FilterCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<double?, int?, string, global::System.DateTime?>), TypeInfoPropertyName = "AnyOfDoubleInt32StringDateTime2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<double?, int?, string, global::System.DateTime?>?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FilterOperator), TypeInfoPropertyName = "FilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FooterItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem), TypeInfoPropertyName = "ItemsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TextItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HeadingItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TableItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ImageItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LinkItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FooterItemItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FooterItemItemDiscriminatorType), TypeInfoPropertyName = "FooterItemItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Form))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.JsonItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.JsonItem), TypeInfoPropertyName = "JsonItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormSection))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormField))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormTable))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormText))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormJsonItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormJsonItemDiscriminatorType), TypeInfoPropertyName = "FormJsonItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormListItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormFieldGrounding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormFieldField), TypeInfoPropertyName = "FormFieldField2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, bool?>), TypeInfoPropertyName = "AnyOfStringBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ValueItemsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValueItemsVariant1Item), TypeInfoPropertyName = "ValueItemsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormFieldValueItemsVariant1ItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormFieldValueItemsVariant1ItemDiscriminatorType), TypeInfoPropertyName = "FormFieldValueItemsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<long>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormTextGrounding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<global::LlamaParse.FormListTextItem, global::LlamaParse.FormListItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.FormListTextItem, global::LlamaParse.FormListItem>), TypeInfoPropertyName = "AnyOfFormListTextItemFormListItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormListTextItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormSectionGrounding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ItemsItem3>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem3), TypeInfoPropertyName = "ItemsItem32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormSectionItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormSectionItemDiscriminatorType), TypeInfoPropertyName = "FormSectionItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormTableGrounding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, global::LlamaParse.FormTableCellItems>?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, global::LlamaParse.FormTableCellItems>?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, global::LlamaParse.FormTableCellItems>), TypeInfoPropertyName = "AnyOfStringFormTableCellItems2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormTableCellItems))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ItemsItem5>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem5), TypeInfoPropertyName = "ItemsItem52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormTableCellItemsItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormTableCellItemsItemDiscriminatorType), TypeInfoPropertyName = "FormTableCellItemsItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.FormTextGrounding>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::LlamaParse.FormTextGrounding>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.GroundedLine>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GroundedLine))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormatRuleTemplate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormatRuleTemplateNamedFormat), TypeInfoPropertyName = "FormatRuleTemplateNamedFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormsResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<global::LlamaParse.FormsResultPage, global::LlamaParse.FailedFormsPage>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.FormsResultPage, global::LlamaParse.FailedFormsPage>), TypeInfoPropertyName = "AnyOfFormsResultPageFailedFormsPage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormsResultPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.Form>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GeminiEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Grant))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Principal), TypeInfoPropertyName = "Principal2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UserPrincipal))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.InvitePrincipal))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantPrincipalDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantPrincipalDiscriminatorType), TypeInfoPropertyName = "GrantPrincipalDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Scope), TypeInfoPropertyName = "Scope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.OrganizationScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ProjectScope))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantScopeDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantScopeDiscriminatorType), TypeInfoPropertyName = "GrantScopeDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantRole), TypeInfoPropertyName = "GrantRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantCreateRequestRole), TypeInfoPropertyName = "GrantCreateRequestRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.Grant>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantUpdateRequestRole), TypeInfoPropertyName = "GrantUpdateRequestRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GroundedChar))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.GroundedWord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GroundedWord))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.GroundedChar>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HTTPValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HeaderItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ItemsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem2), TypeInfoPropertyName = "ItemsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HeaderItemItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HeaderItemItemDiscriminatorType), TypeInfoPropertyName = "HeaderItemItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HuggingFaceInferenceAPIEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Pooling), TypeInfoPropertyName = "Pooling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<bool?, string>), TypeInfoPropertyName = "AnyOfBooleanString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ImageAttachmentRef))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ImageMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ImageMetadataCategory), TypeInfoPropertyName = "ImageMetadataCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ImageMetadataBBox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ImagesContentMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ImageMetadata>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.IndexProductEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexProductEntry))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexCreateRequestVectorTarget), TypeInfoPropertyName = "IndexCreateRequestVectorTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexDeleteConflictResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.IndexResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IngestionErrorResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.JobNameMapping), TypeInfoPropertyName = "JobNameMapping2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.JobUsage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SupportedLLMModelNames), TypeInfoPropertyName = "SupportedLLMModelNames2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<global::LlamaParse.TextItem, global::LlamaParse.ListItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.TextItem, global::LlamaParse.ListItem>), TypeInfoPropertyName = "AnyOfTextItemListItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseAgenticOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseCostOptimizerParameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseCropBox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseFastOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseHtmlOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseIgnoreOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseImageOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseInputOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParsePdfOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseSpreadsheetOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParsePresentationOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseJobFailureConditions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseMarkdownOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseTables))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOcrParameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOutputOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseSpatialTextOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseTablesAsSpreadsheetOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling), TypeInfoPropertyName = "LlamaParseOutputOptionsWatermarkHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item), TypeInfoPropertyName = "LlamaParseOutputOptionsImagesToSaveVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseOutputOptionsGranularBboxe>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOutputOptionsGranularBboxe), TypeInfoPropertyName = "LlamaParseOutputOptionsGranularBboxe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParsePageRanges))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseParameters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.StoredWebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StoredWebhookConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseParametersPriority), TypeInfoPropertyName = "LlamaParseParametersPriority2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item), TypeInfoPropertyName = "LlamaParseParametersImagesToSaveVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseProcessingControl))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseTimeouts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseProcessingOptions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseProcessingOptionsSpecializedChartParsing), TypeInfoPropertyName = "LlamaParseProcessingOptionsSpecializedChartParsing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AutoModeConfigurationEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseProcessingOptionsForms), TypeInfoPropertyName = "LlamaParseProcessingOptionsForms2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseSupportedFileExtensions), TypeInfoPropertyName = "LlamaParseSupportedFileExtensions2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseWebhookConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseWebhookConfigurationWebhookOutputFormat), TypeInfoPropertyName = "LlamaParseWebhookConfigurationWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ManagedIngestionStatus), TypeInfoPropertyName = "ManagedIngestionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ManagedIngestionStatusResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.IngestionErrorResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ManagedOpenAIEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ManagedOpenAIEmbeddingConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MarkdownLineNumberAnnotation))]
    internal sealed partial class SourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>), TypeInfoPropertyName = "CloudAstraDBVectorStore_7213cc45d352cf78")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>), TypeInfoPropertyName = "CloudBoxDataSource_44c4d8909c0abf11")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>?), TypeInfoPropertyName = "CloudAstraDBVectorStore_2b857d4e76ac6e71")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>?), TypeInfoPropertyName = "CloudBoxDataSource_ee99e0e6ec633008")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MarkdownResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<global::LlamaParse.MarkdownResultPage, global::LlamaParse.FailedMarkdownPage>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.MarkdownResultPage, global::LlamaParse.FailedMarkdownPage>), TypeInfoPropertyName = "AnyOfMarkdownResultPageFailedMarkdownPage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MarkdownResultPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.MarkdownLineNumberAnnotation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MemberAccessRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MemberAccessRequestOrganizationRole), TypeInfoPropertyName = "MemberAccessRequestOrganizationRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ProjectRoleAssignment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ProjectRoleAssignment))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MemberAccessResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataValue), TypeInfoPropertyName = "MetadataValue2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?, string, global::System.Collections.Generic.IList<string>, global::System.Collections.Generic.IList<double>, global::System.Collections.Generic.IList<int>>), TypeInfoPropertyName = "AnyOfInt32DoubleStringIListStringIListDoubleIListInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataFilters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<global::LlamaParse.MetadataFilter, global::LlamaParse.MetadataFilters>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.MetadataFilter, global::LlamaParse.MetadataFilters>), TypeInfoPropertyName = "AnyOfMetadataFilterMetadataFilters2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.MetadataResultPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataResultPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataResultDocument))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataResultDocumentConfidenceBreakdown))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataScalarValue), TypeInfoPropertyName = "MetadataScalarValue2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MongoStaticFilters))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StringFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.NodeRelationship), TypeInfoPropertyName = "NodeRelationship2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.NumericRangeFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.NumericRangeFilterOperator), TypeInfoPropertyName = "NumericRangeFilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?, global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<int?, double?>>>), TypeInfoPropertyName = "AnyOfInt32DoubleIListAnyOfInt32Double2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<int?, double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?>), TypeInfoPropertyName = "AnyOfInt32Double2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ObjectType), TypeInfoPropertyName = "ObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.OpenAIEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Organization))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsePlanLevel), TypeInfoPropertyName = "ParsePlanLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, bool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.OrganizationQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.OrganizationResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.OrganizationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PGVectorDistanceMethod), TypeInfoPropertyName = "PGVectorDistanceMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PGVectorVectorType), TypeInfoPropertyName = "PGVectorVectorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PageFigureMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PageScreenshotMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PaginatedExtractRunsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ExtractRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PaginatedListCloudDocumentsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.CloudDocument>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PaginatedListPipelineFilesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PipelineFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFile))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseConcernItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobDeleteConflictDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobDeleteConflictResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobDeleteResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ParseJobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobResponseStatus), TypeInfoPropertyName = "ParseJobResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseJobResponseErrorCode?, string>), TypeInfoPropertyName = "AnyOfParseJobResponseErrorCodeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobResponseErrorCode), TypeInfoPropertyName = "ParseJobResponseErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseLatestVersions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseRequestConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseRequestConfigurationTier?, string>), TypeInfoPropertyName = "AnyOfParseRequestConfigurationTierString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseRequestConfigurationTier), TypeInfoPropertyName = "ParseRequestConfigurationTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseRequestConfigurationVersion?, string>), TypeInfoPropertyName = "AnyOfParseRequestConfigurationVersionString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseRequestConfigurationVersion), TypeInfoPropertyName = "ParseRequestConfigurationVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseWebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseResultResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::LlamaParse.ResultTypeMetadata>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ResultTypeMetadata))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TextResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StructuredResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseV2ParametersTier), TypeInfoPropertyName = "ParseV2ParametersTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseV2ParametersVersion?, string>), TypeInfoPropertyName = "AnyOfParseV2ParametersVersionString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseV2ParametersVersion), TypeInfoPropertyName = "ParseV2ParametersVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.StoredParseWebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StoredParseWebhookConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ParseVersionsResponseFastItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseFastItem), TypeInfoPropertyName = "ParseVersionsResponseFastItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ParseVersionsResponseCostEffectiveItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseCostEffectiveItem), TypeInfoPropertyName = "ParseVersionsResponseCostEffectiveItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ParseVersionsResponseAgenticItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseAgenticItem), TypeInfoPropertyName = "ParseVersionsResponseAgenticItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ParseVersionsResponseAgenticPlu>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseAgenticPlu), TypeInfoPropertyName = "ParseVersionsResponseAgenticPlu2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsingJob))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StatusEnum), TypeInfoPropertyName = "StatusEnum2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsingJobJsonResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsingJobMarkdownResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsingJobStructuredResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsingJobTextResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Pipeline))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineType), TypeInfoPropertyName = "PipelineType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SparseModelConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineConfigurationHashes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>), TypeInfoPropertyName = "AnyOfAutoTransformConfigAdvancedModeTransformConfig2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineStatus), TypeInfoPropertyName = "PipelineStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusV1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineMetadataConfig))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfig3), TypeInfoPropertyName = "EmbeddingConfig32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineEmbeddingConfigDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineEmbeddingConfigDiscriminatorType), TypeInfoPropertyName = "PipelineEmbeddingConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfigVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineCreateEmbeddingConfigVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineCreateEmbeddingConfigVariant1DiscriminatorType), TypeInfoPropertyName = "PipelineCreateEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDataSource))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDataSourceStatus), TypeInfoPropertyName = "PipelineDataSourceStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDataSourceCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDataSourceUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatus))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusState), TypeInfoPropertyName = "PipelineDeletionStatusState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusReason), TypeInfoPropertyName = "PipelineDeletionStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusV1State), TypeInfoPropertyName = "PipelineDeletionStatusV1State2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusV1Reason), TypeInfoPropertyName = "PipelineDeletionStatusV1Reason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileStatus), TypeInfoPropertyName = "PipelineFileStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileListResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PipelineFileResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileResponseStatus), TypeInfoPropertyName = "PipelineFileResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineListItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineListItemStatus), TypeInfoPropertyName = "PipelineListItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfigVariant13))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineListItemEmbeddingConfigVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineListItemEmbeddingConfigVariant1DiscriminatorType), TypeInfoPropertyName = "PipelineListItemEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PipelineResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineResponsePipelineType), TypeInfoPropertyName = "PipelineResponsePipelineType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineResponseStatus), TypeInfoPropertyName = "PipelineResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfigVariant12))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineUpdateEmbeddingConfigVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineUpdateEmbeddingConfigVariant1DiscriminatorType), TypeInfoPropertyName = "PipelineUpdateEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PlaygroundSession))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ChatMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrievalMode), TypeInfoPropertyName = "RetrievalMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Project))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ProjectQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ProjectResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ProjectResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ProjectRoleAssignmentRole), TypeInfoPropertyName = "ProjectRoleAssignmentRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ReRankerType), TypeInfoPropertyName = "ReRankerType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RelatedNodeInfo))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ObjectType?, string>), TypeInfoPropertyName = "AnyOfObjectTypeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RequiredWhenRuleTemplate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RuleCondition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RerankConfig2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrievalParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrievalResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StaticFields))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrieveParams))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ValueFilter, global::System.Collections.Generic.IList<global::LlamaParse.NumericRangeFilter>>), TypeInfoPropertyName = "AnyOfValueFilterIListNumericRangeFilter2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValueFilter))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.NumericRangeFilter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrieveResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.RetrievalResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrieveResults))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.TextNodeWithScore>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TextNodeWithScore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Retriever))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrieverCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrieverQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.Retriever>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrieverUpdate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Revision))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RevisionType), TypeInfoPropertyName = "RevisionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RevisionBBox))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.RevisionTargetSpan>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RevisionTargetSpan))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RoleDefinition))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RoleDefinitionName), TypeInfoPropertyName = "RoleDefinitionName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RoleDefinitionScopeType), TypeInfoPropertyName = "RoleDefinitionScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.RoleDefinitionPermission>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RoleDefinitionPermission), TypeInfoPropertyName = "RoleDefinitionPermission2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RuleConditionOperator), TypeInfoPropertyName = "RuleConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, double?, bool?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, double?, bool?>), TypeInfoPropertyName = "AnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SearchRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionCreate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionCreateSharedAccess), TypeInfoPropertyName = "SessionCreateSharedAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionDetailSharedAccess), TypeInfoPropertyName = "SessionDetailSharedAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.EventsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EventsItem), TypeInfoPropertyName = "EventsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ThinkingDeltaEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TextDeltaEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ThinkingEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TextEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ToolCallEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ToolResultEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StopEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UserInputEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionDetailEventDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionDetailEventDiscriminatorType), TypeInfoPropertyName = "SessionDetailEventDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionList))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ChatSessionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SparseModelType), TypeInfoPropertyName = "SparseModelType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitCategory))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.SplitCategory>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitStrategy))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitConfigurationParseTier), TypeInfoPropertyName = "SplitConfigurationParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitConfigurationBeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitConfigurationWarning))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitConfigurationWarningCode), TypeInfoPropertyName = "SplitConfigurationWarningCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitCreateRequestBeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitDocumentInput))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitJobQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.SplitJobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitJobResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitJobQueryResponseBeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.SplitJobResponseBeta>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitJobResponseBeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitJobResponseDocumentInputType), TypeInfoPropertyName = "SplitJobResponseDocumentInputType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.SplitConfigurationWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitResultResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.SplitSegmentResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitSegmentResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitStrategyAllowUncategorized), TypeInfoPropertyName = "SplitStrategyAllowUncategorized2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitStrategySegmentBoundary), TypeInfoPropertyName = "SplitStrategySegmentBoundary2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitV1ParametersParseTier), TypeInfoPropertyName = "SplitV1ParametersParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SpreadsheetV1ParametersTier), TypeInfoPropertyName = "SpreadsheetV1ParametersTier2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SpreadsheetV1ParametersTableMergeSensitivity), TypeInfoPropertyName = "SpreadsheetV1ParametersTableMergeSensitivity2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AttachmentRef>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Usage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StoredParseWebhookConfigurationWebhookOutputFormat), TypeInfoPropertyName = "StoredParseWebhookConfigurationWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item), TypeInfoPropertyName = "StoredWebhookConfigurationWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StringFilterOperator), TypeInfoPropertyName = "StringFilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, global::System.Collections.Generic.IList<string>>), TypeInfoPropertyName = "AnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<global::LlamaParse.StructuredResultPage, global::LlamaParse.FailedStructuredPage>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.StructuredResultPage, global::LlamaParse.FailedStructuredPage>), TypeInfoPropertyName = "AnyOfStructuredResultPageFailedStructuredPage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StructuredResultPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ItemsItem6>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem6), TypeInfoPropertyName = "ItemsItem62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StructuredResultPageItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StructuredResultPageItemDiscriminatorType), TypeInfoPropertyName = "StructuredResultPageItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.Revision>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ParseConcernItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SumRuleTemplate))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TableCellStyle))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.TableTextRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TableTextRun))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, double?>?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, double?>?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, double?>), TypeInfoPropertyName = "AnyOfStringInt32Double2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.TableCellStyle>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TextNode))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.RelatedNodeInfo, global::System.Collections.Generic.IList<global::LlamaParse.RelatedNodeInfo>>), TypeInfoPropertyName = "AnyOfRelatedNodeInfoIListRelatedNodeInfo2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.RelatedNodeInfo>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.TextResultPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TextResultPage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetric))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetricEventType), TypeInfoPropertyName = "UsageMetricEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetricAggregateBucket))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetricAggregateResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.UsageMetricAggregateResponseGroupByItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetricAggregateResponseGroupByItem), TypeInfoPropertyName = "UsageMetricAggregateResponseGroupByItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.UsageMetricAggregateBucket>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetricQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.UsageMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?>), TypeInfoPropertyName = "AnyOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationFailure))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationRule))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.TemplateVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationRuleTemplateVariant1Discriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType), TypeInfoPropertyName = "ValidationRuleTemplateVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ValidationFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationRules))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ValidationRule>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValueFilterOperator), TypeInfoPropertyName = "ValueFilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, bool?, double?, global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, bool?, double?>>>), TypeInfoPropertyName = "AnyOfStringInt32BooleanDoubleIListAnyOfStringInt32BooleanDouble2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, bool?, double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, bool?, double?>), TypeInfoPropertyName = "AnyOfStringInt32BooleanDouble2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyCompositeScore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyCompositeScores))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyConfiguration))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyConfigurationTier), TypeInfoPropertyName = "VerifyConfigurationTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyDegradedTool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyEvidence))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyHeatmap))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyJobDetailsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.VerifyRegion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyRegion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.VerifyEvidence>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.VerifyDegradedTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.VerifyHeatmap>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.VerifyPageDimension>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyPageDimension))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyJobQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.VerifyJobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyJobResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyJobResponseStatus), TypeInfoPropertyName = "VerifyJobResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyJobResponseDocumentInputType), TypeInfoPropertyName = "VerifyJobResponseDocumentInputType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyResult))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyResultVerdict), TypeInfoPropertyName = "VerifyResultVerdict2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.VerifySuspectRegion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifySuspectRegion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VertexTextEmbedding))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VertexEmbeddingMode), TypeInfoPropertyName = "VertexEmbeddingMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigCreateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item), TypeInfoPropertyName = "WebhookConfigCreateRequestWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookOutputFormat), TypeInfoPropertyName = "WebhookConfigCreateRequestWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigQueryResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.WebhookConfigResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigResponseTenantType), TypeInfoPropertyName = "WebhookConfigResponseTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item), TypeInfoPropertyName = "WebhookConfigResponseWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigResponseWebhookOutputFormat), TypeInfoPropertyName = "WebhookConfigResponseWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigUpdateRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item), TypeInfoPropertyName = "WebhookConfigUpdateRequestWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookOutputFormat), TypeInfoPropertyName = "WebhookConfigUpdateRequestWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item), TypeInfoPropertyName = "WebhookConfigurationWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PipelineDataSourceCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PipelineFileCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.CloudDocumentCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UploadFileMultipartApiV2ParseUploadPostRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item), TypeInfoPropertyName = "ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy), TypeInfoPropertyName = "ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy), TypeInfoPropertyName = "PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListSplitJobsApiV1SplitJobsGetStatus), TypeInfoPropertyName = "ListSplitJobsApiV1SplitJobsGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition), TypeInfoPropertyName = "GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem), TypeInfoPropertyName = "AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetType), TypeInfoPropertyName = "ListDirectoriesApiV1BetaDirectoriesGetType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item), TypeInfoPropertyName = "ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item), TypeInfoPropertyName = "ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType), TypeInfoPropertyName = "CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType), TypeInfoPropertyName = "ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType), TypeInfoPropertyName = "GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType), TypeInfoPropertyName = "UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType), TypeInfoPropertyName = "DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListSplitJobsApiV1BetaSplitJobsGetStatus), TypeInfoPropertyName = "ListSplitJobsApiV1BetaSplitJobsGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item), TypeInfoPropertyName = "ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListParseJobsApiV2ParseGetStatus), TypeInfoPropertyName = "ListParseJobsApiV2ParseGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition), TypeInfoPropertyName = "GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListClassifyJobsApiV2ClassifyGetStatus), TypeInfoPropertyName = "ListClassifyJobsApiV2ClassifyGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition), TypeInfoPropertyName = "GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetStatus), TypeInfoPropertyName = "ListExtractJobsApiV2ExtractGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetReviewStatus), TypeInfoPropertyName = "ListExtractJobsApiV2ExtractGetReviewStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition), TypeInfoPropertyName = "GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CreateExtractReviewApiV2ExtractJobIdReviewPostOrigin), TypeInfoPropertyName = "CreateExtractReviewApiV2ExtractJobIdReviewPostOrigin2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelinesApiV2PipelinesGetPipelineType), TypeInfoPropertyName = "ListPipelinesApiV2PipelinesGetPipelineType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.QueryWebhookConfigsApiV2WebhookConfigsGetTenantType), TypeInfoPropertyName = "QueryWebhookConfigsApiV2WebhookConfigsGetTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType), TypeInfoPropertyName = "QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListBatchesApiV2BatchesGetStatus), TypeInfoPropertyName = "ListBatchesApiV2BatchesGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListVerifyJobsApiAlphaVerifyGetStatus), TypeInfoPropertyName = "ListVerifyJobsApiAlphaVerifyGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.DataSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.EmbeddingModelConfig>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.Organization>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.Project>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PageScreenshotMetadata>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PageFigureMetadata>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PipelineListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.PipelineDataSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.TextNode>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.LlamaParseSupportedFileExtensions>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.ExtractJob>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::LlamaParse.RoleDefinition>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.NoneSegmentationConfig, global::LlamaParse.PageSegmentationConfig, global::LlamaParse.ElementSegmentationConfig>?), TypeInfoPropertyName = "NullableAnyOfNoneSegmentationConfigPageSegmentationConfigElementSegmentationConfig2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.NoneChunkingConfig, global::LlamaParse.CharacterChunkingConfig, global::LlamaParse.TokenChunkingConfig, global::LlamaParse.SentenceChunkingConfig, global::LlamaParse.SemanticChunkingConfig>?), TypeInfoPropertyName = "NullableAnyOfNoneChunkingConfigCharacterChunkingConfigTokenChunkingConfigSentenceChunkingConfigSemanticChunkingConfig2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<double?, string>?), TypeInfoPropertyName = "NullableAnyOfDoubleString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, string>?), TypeInfoPropertyName = "NullableAnyOfInt32String2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeConfigurationEntryMinComplexity?), TypeInfoPropertyName = "NullableAutoModeConfigurationEntryMinComplexity2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeParsingConfTier?), TypeInfoPropertyName = "NullableAutoModeParsingConfTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.AutoModeParsingConfVersion?, string>?), TypeInfoPropertyName = "NullableAnyOfAutoModeParsingConfVersionString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeParsingConfVersion?), TypeInfoPropertyName = "NullableAutoModeParsingConfVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AutoModeParsingConfSpecializedChartParsing?), TypeInfoPropertyName = "NullableAutoModeParsingConfSpecializedChartParsing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, global::System.Guid?>?), TypeInfoPropertyName = "NullableAnyOfStringGuid2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Guid?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BatchResponseStatus?), TypeInfoPropertyName = "NullableBatchResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParserLanguages?), TypeInfoPropertyName = "NullableParserLanguages2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsingMode?), TypeInfoPropertyName = "NullableParsingMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FailPageMode?), TypeInfoPropertyName = "NullableFailPageMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.BoxAuthMechanism?), TypeInfoPropertyName = "NullableBoxAuthMechanism2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MessageRole?), TypeInfoPropertyName = "NullableMessageRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ChatSessionSummarySharedAccess?), TypeInfoPropertyName = "NullableChatSessionSummarySharedAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyConfigurationWarningCode?), TypeInfoPropertyName = "NullableClassifyConfigurationWarningCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobResponseStatus?), TypeInfoPropertyName = "NullableClassifyV2JobResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ClassifyV2JobResponseDocumentInputType?), TypeInfoPropertyName = "NullableClassifyV2JobResponseDocumentInputType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CloudJiraDataSourceV2ApiVersion?), TypeInfoPropertyName = "NullableCloudJiraDataSourceV2ApiVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CompositeRetrievalMode?), TypeInfoPropertyName = "NullableCompositeRetrievalMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurableDataSinkNames?), TypeInfoPropertyName = "NullableConfigurableDataSinkNames2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurableDataSourceNames?), TypeInfoPropertyName = "NullableConfigurableDataSourceNames2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Parameters2?), TypeInfoPropertyName = "NullableParameters22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationCreateRequestParametersDiscriminatorProductType?), TypeInfoPropertyName = "NullableConfigurationCreateRequestParametersDiscriminatorProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationReferenceKind?), TypeInfoPropertyName = "NullableConfigurationReferenceKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationReferenceProductType?), TypeInfoPropertyName = "NullableConfigurationReferenceProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationResponseProductType?), TypeInfoPropertyName = "NullableConfigurationResponseProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Parameters?), TypeInfoPropertyName = "NullableParameters2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationResponseParametersDiscriminatorProductType?), TypeInfoPropertyName = "NullableConfigurationResponseParametersDiscriminatorProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductType?), TypeInfoPropertyName = "NullableConfigurationUpdateRequestParametersVariant1DiscriminatorProductType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>?), TypeInfoPropertyName = "NullableAnyOfObjectIListObjectStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DataSourceReaderVersionMetadataReaderVersion?), TypeInfoPropertyName = "NullableDataSourceReaderVersionMetadataReaderVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryCreateRequestType?), TypeInfoPropertyName = "NullableDirectoryCreateRequestType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DirectoryResponseType?), TypeInfoPropertyName = "NullableDirectoryResponseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DocumentChunkMode?), TypeInfoPropertyName = "NullableDocumentChunkMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfig?), TypeInfoPropertyName = "NullableEmbeddingConfig2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigEmbeddingConfigDiscriminatorType?), TypeInfoPropertyName = "NullableEmbeddingModelConfigEmbeddingConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfig2?), TypeInfoPropertyName = "NullableEmbeddingConfig22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType?), TypeInfoPropertyName = "NullableEmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType?), TypeInfoPropertyName = "NullableEmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, string>?), TypeInfoPropertyName = "NullableAnyOfObjectString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigPriority?), TypeInfoPropertyName = "NullableExtractConfigPriority2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractTarget?), TypeInfoPropertyName = "NullableExtractTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractMode?), TypeInfoPropertyName = "NullableExtractMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PublicModelName?), TypeInfoPropertyName = "NullablePublicModelName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ExtractModels?, string>?), TypeInfoPropertyName = "NullableAnyOfExtractModelsString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractModels?), TypeInfoPropertyName = "NullableExtractModels2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigurationTier?), TypeInfoPropertyName = "NullableExtractConfigurationTier2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigurationExtractionTarget?), TypeInfoPropertyName = "NullableExtractConfigurationExtractionTarget2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractConfigurationParseTier?), TypeInfoPropertyName = "NullableExtractConfigurationParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobStatus?), TypeInfoPropertyName = "NullableExtractJobStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractJobCreatePriority?), TypeInfoPropertyName = "NullableExtractJobCreatePriority2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::System.Collections.Generic.IList<object>>?), TypeInfoPropertyName = "NullableAnyOfObjectIListObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewCreatedDetailOrigin?), TypeInfoPropertyName = "NullableExtractReviewCreatedDetailOrigin2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewEventKind?), TypeInfoPropertyName = "NullableExtractReviewEventKind2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ExtractReviewCreatedDetail, global::LlamaParse.ExtractReviewRejectedDetail, global::LlamaParse.ExtractReviewSignedOffDetail>?), TypeInfoPropertyName = "NullableAnyOfExtractReviewCreatedDetailExtractReviewRejectedDetailExtractReviewSignedOffDetail2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFieldActionAction?), TypeInfoPropertyName = "NullableExtractReviewFieldActionAction2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFieldChangeChange?), TypeInfoPropertyName = "NullableExtractReviewFieldChangeChange2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewFlagReason?), TypeInfoPropertyName = "NullableExtractReviewFlagReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractReviewResponseStatus?), TypeInfoPropertyName = "NullableExtractReviewResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractState?), TypeInfoPropertyName = "NullableExtractState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2ParametersTier?), TypeInfoPropertyName = "NullableExtractV2ParametersTier2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2ParametersExtractionTarget?), TypeInfoPropertyName = "NullableExtractV2ParametersExtractionTarget2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ExtractV2ParametersParseTier?), TypeInfoPropertyName = "NullableExtractV2ParametersParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FilterCondition?), TypeInfoPropertyName = "NullableFilterCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<double?, int?, string, global::System.DateTime?>?), TypeInfoPropertyName = "NullableAnyOfDoubleInt32StringDateTime2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FilterOperator?), TypeInfoPropertyName = "NullableFilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem?), TypeInfoPropertyName = "NullableItemsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FooterItemItemDiscriminatorType?), TypeInfoPropertyName = "NullableFooterItemItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.JsonItem?), TypeInfoPropertyName = "NullableJsonItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormJsonItemDiscriminatorType?), TypeInfoPropertyName = "NullableFormJsonItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormFieldField?), TypeInfoPropertyName = "NullableFormFieldField2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, bool?>?), TypeInfoPropertyName = "NullableAnyOfStringBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValueItemsVariant1Item?), TypeInfoPropertyName = "NullableValueItemsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormFieldValueItemsVariant1ItemDiscriminatorType?), TypeInfoPropertyName = "NullableFormFieldValueItemsVariant1ItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.FormListTextItem, global::LlamaParse.FormListItem>?), TypeInfoPropertyName = "NullableAnyOfFormListTextItemFormListItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem3?), TypeInfoPropertyName = "NullableItemsItem32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormSectionItemDiscriminatorType?), TypeInfoPropertyName = "NullableFormSectionItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, global::LlamaParse.FormTableCellItems>?), TypeInfoPropertyName = "NullableAnyOfStringFormTableCellItems2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem5?), TypeInfoPropertyName = "NullableItemsItem52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormTableCellItemsItemDiscriminatorType?), TypeInfoPropertyName = "NullableFormTableCellItemsItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.FormatRuleTemplateNamedFormat?), TypeInfoPropertyName = "NullableFormatRuleTemplateNamedFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.FormsResultPage, global::LlamaParse.FailedFormsPage>?), TypeInfoPropertyName = "NullableAnyOfFormsResultPageFailedFormsPage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Principal?), TypeInfoPropertyName = "NullablePrincipal2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantPrincipalDiscriminatorType?), TypeInfoPropertyName = "NullableGrantPrincipalDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Scope?), TypeInfoPropertyName = "NullableScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantScopeDiscriminatorType?), TypeInfoPropertyName = "NullableGrantScopeDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantRole?), TypeInfoPropertyName = "NullableGrantRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantCreateRequestRole?), TypeInfoPropertyName = "NullableGrantCreateRequestRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GrantUpdateRequestRole?), TypeInfoPropertyName = "NullableGrantUpdateRequestRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem2?), TypeInfoPropertyName = "NullableItemsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.HeaderItemItemDiscriminatorType?), TypeInfoPropertyName = "NullableHeaderItemItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.Pooling?), TypeInfoPropertyName = "NullablePooling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<bool?, string>?), TypeInfoPropertyName = "NullableAnyOfBooleanString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ImageMetadataCategory?), TypeInfoPropertyName = "NullableImageMetadataCategory2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.IndexCreateRequestVectorTarget?), TypeInfoPropertyName = "NullableIndexCreateRequestVectorTarget2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.JobNameMapping?), TypeInfoPropertyName = "NullableJobNameMapping2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SupportedLLMModelNames?), TypeInfoPropertyName = "NullableSupportedLLMModelNames2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.TextItem, global::LlamaParse.ListItem>?), TypeInfoPropertyName = "NullableAnyOfTextItemListItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling?), TypeInfoPropertyName = "NullableLlamaParseOutputOptionsWatermarkHandling2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item?), TypeInfoPropertyName = "NullableLlamaParseOutputOptionsImagesToSaveVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseOutputOptionsGranularBboxe?), TypeInfoPropertyName = "NullableLlamaParseOutputOptionsGranularBboxe2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseParametersPriority?), TypeInfoPropertyName = "NullableLlamaParseParametersPriority2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item?), TypeInfoPropertyName = "NullableLlamaParseParametersImagesToSaveVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseProcessingOptionsSpecializedChartParsing?), TypeInfoPropertyName = "NullableLlamaParseProcessingOptionsSpecializedChartParsing2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseProcessingOptionsForms?), TypeInfoPropertyName = "NullableLlamaParseProcessingOptionsForms2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseSupportedFileExtensions?), TypeInfoPropertyName = "NullableLlamaParseSupportedFileExtensions2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.LlamaParseWebhookConfigurationWebhookOutputFormat?), TypeInfoPropertyName = "NullableLlamaParseWebhookConfigurationWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ManagedIngestionStatus?), TypeInfoPropertyName = "NullableManagedIngestionStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.MarkdownResultPage, global::LlamaParse.FailedMarkdownPage>?), TypeInfoPropertyName = "NullableAnyOfMarkdownResultPageFailedMarkdownPage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MemberAccessRequestOrganizationRole?), TypeInfoPropertyName = "NullableMemberAccessRequestOrganizationRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataValue?), TypeInfoPropertyName = "NullableMetadataValue2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?, string, global::System.Collections.Generic.IList<string>, global::System.Collections.Generic.IList<double>, global::System.Collections.Generic.IList<int>>?), TypeInfoPropertyName = "NullableAnyOfInt32DoubleStringIListStringIListDoubleIListInt322")]
    internal sealed partial class SourceGenerationContextChunk1 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }

    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>), TypeInfoPropertyName = "CloudAstraDBVectorStore_7213cc45d352cf78")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>), TypeInfoPropertyName = "CloudBoxDataSource_44c4d8909c0abf11")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>?), TypeInfoPropertyName = "CloudAstraDBVectorStore_2b857d4e76ac6e71")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>?), TypeInfoPropertyName = "CloudBoxDataSource_ee99e0e6ec633008")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.MetadataFilter, global::LlamaParse.MetadataFilters>?), TypeInfoPropertyName = "NullableAnyOfMetadataFilterMetadataFilters2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.MetadataScalarValue?), TypeInfoPropertyName = "NullableMetadataScalarValue2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.NodeRelationship?), TypeInfoPropertyName = "NullableNodeRelationship2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.NumericRangeFilterOperator?), TypeInfoPropertyName = "NullableNumericRangeFilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?, global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<int?, double?>>>?), TypeInfoPropertyName = "NullableAnyOfInt32DoubleIListAnyOfInt32Double2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?>?), TypeInfoPropertyName = "NullableAnyOfInt32Double2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ObjectType?), TypeInfoPropertyName = "NullableObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParsePlanLevel?), TypeInfoPropertyName = "NullableParsePlanLevel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PGVectorDistanceMethod?), TypeInfoPropertyName = "NullablePGVectorDistanceMethod2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PGVectorVectorType?), TypeInfoPropertyName = "NullablePGVectorVectorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobResponseStatus?), TypeInfoPropertyName = "NullableParseJobResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseJobResponseErrorCode?, string>?), TypeInfoPropertyName = "NullableAnyOfParseJobResponseErrorCodeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseJobResponseErrorCode?), TypeInfoPropertyName = "NullableParseJobResponseErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseRequestConfigurationTier?, string>?), TypeInfoPropertyName = "NullableAnyOfParseRequestConfigurationTierString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseRequestConfigurationTier?), TypeInfoPropertyName = "NullableParseRequestConfigurationTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseRequestConfigurationVersion?, string>?), TypeInfoPropertyName = "NullableAnyOfParseRequestConfigurationVersionString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseRequestConfigurationVersion?), TypeInfoPropertyName = "NullableParseRequestConfigurationVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseV2ParametersTier?), TypeInfoPropertyName = "NullableParseV2ParametersTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ParseV2ParametersVersion?, string>?), TypeInfoPropertyName = "NullableAnyOfParseV2ParametersVersionString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseV2ParametersVersion?), TypeInfoPropertyName = "NullableParseV2ParametersVersion2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseFastItem?), TypeInfoPropertyName = "NullableParseVersionsResponseFastItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseCostEffectiveItem?), TypeInfoPropertyName = "NullableParseVersionsResponseCostEffectiveItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseAgenticItem?), TypeInfoPropertyName = "NullableParseVersionsResponseAgenticItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ParseVersionsResponseAgenticPlu?), TypeInfoPropertyName = "NullableParseVersionsResponseAgenticPlu2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StatusEnum?), TypeInfoPropertyName = "NullableStatusEnum2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineType?), TypeInfoPropertyName = "NullablePipelineType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>?), TypeInfoPropertyName = "NullableAnyOfAutoTransformConfigAdvancedModeTransformConfig2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineStatus?), TypeInfoPropertyName = "NullablePipelineStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EmbeddingConfig3?), TypeInfoPropertyName = "NullableEmbeddingConfig32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineEmbeddingConfigDiscriminatorType?), TypeInfoPropertyName = "NullablePipelineEmbeddingConfigDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineCreateEmbeddingConfigVariant1DiscriminatorType?), TypeInfoPropertyName = "NullablePipelineCreateEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDataSourceStatus?), TypeInfoPropertyName = "NullablePipelineDataSourceStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusState?), TypeInfoPropertyName = "NullablePipelineDeletionStatusState2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusReason?), TypeInfoPropertyName = "NullablePipelineDeletionStatusReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusV1State?), TypeInfoPropertyName = "NullablePipelineDeletionStatusV1State2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineDeletionStatusV1Reason?), TypeInfoPropertyName = "NullablePipelineDeletionStatusV1Reason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileStatus?), TypeInfoPropertyName = "NullablePipelineFileStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineFileResponseStatus?), TypeInfoPropertyName = "NullablePipelineFileResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineListItemStatus?), TypeInfoPropertyName = "NullablePipelineListItemStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineListItemEmbeddingConfigVariant1DiscriminatorType?), TypeInfoPropertyName = "NullablePipelineListItemEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineResponsePipelineType?), TypeInfoPropertyName = "NullablePipelineResponsePipelineType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineResponseStatus?), TypeInfoPropertyName = "NullablePipelineResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PipelineUpdateEmbeddingConfigVariant1DiscriminatorType?), TypeInfoPropertyName = "NullablePipelineUpdateEmbeddingConfigVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RetrievalMode?), TypeInfoPropertyName = "NullableRetrievalMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ProjectRoleAssignmentRole?), TypeInfoPropertyName = "NullableProjectRoleAssignmentRole2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ReRankerType?), TypeInfoPropertyName = "NullableReRankerType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ObjectType?, string>?), TypeInfoPropertyName = "NullableAnyOfObjectTypeString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ValueFilter, global::System.Collections.Generic.IList<global::LlamaParse.NumericRangeFilter>>?), TypeInfoPropertyName = "NullableAnyOfValueFilterIListNumericRangeFilter2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RevisionType?), TypeInfoPropertyName = "NullableRevisionType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RoleDefinitionName?), TypeInfoPropertyName = "NullableRoleDefinitionName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RoleDefinitionScopeType?), TypeInfoPropertyName = "NullableRoleDefinitionScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RoleDefinitionPermission?), TypeInfoPropertyName = "NullableRoleDefinitionPermission2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.RuleConditionOperator?), TypeInfoPropertyName = "NullableRuleConditionOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, double?, bool?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32DoubleBoolean2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionCreateSharedAccess?), TypeInfoPropertyName = "NullableSessionCreateSharedAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionDetailSharedAccess?), TypeInfoPropertyName = "NullableSessionDetailSharedAccess2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.EventsItem?), TypeInfoPropertyName = "NullableEventsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SessionDetailEventDiscriminatorType?), TypeInfoPropertyName = "NullableSessionDetailEventDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SparseModelType?), TypeInfoPropertyName = "NullableSparseModelType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitConfigurationParseTier?), TypeInfoPropertyName = "NullableSplitConfigurationParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitConfigurationWarningCode?), TypeInfoPropertyName = "NullableSplitConfigurationWarningCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitJobResponseDocumentInputType?), TypeInfoPropertyName = "NullableSplitJobResponseDocumentInputType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitStrategyAllowUncategorized?), TypeInfoPropertyName = "NullableSplitStrategyAllowUncategorized2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitStrategySegmentBoundary?), TypeInfoPropertyName = "NullableSplitStrategySegmentBoundary2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SplitV1ParametersParseTier?), TypeInfoPropertyName = "NullableSplitV1ParametersParseTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SpreadsheetV1ParametersTier?), TypeInfoPropertyName = "NullableSpreadsheetV1ParametersTier2")]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.SpreadsheetV1ParametersTableMergeSensitivity?), TypeInfoPropertyName = "NullableSpreadsheetV1ParametersTableMergeSensitivity2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StoredParseWebhookConfigurationWebhookOutputFormat?), TypeInfoPropertyName = "NullableStoredParseWebhookConfigurationWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item?), TypeInfoPropertyName = "NullableStoredWebhookConfigurationWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StringFilterOperator?), TypeInfoPropertyName = "NullableStringFilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, global::System.Collections.Generic.IList<string>>?), TypeInfoPropertyName = "NullableAnyOfStringIListString2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.StructuredResultPage, global::LlamaParse.FailedStructuredPage>?), TypeInfoPropertyName = "NullableAnyOfStructuredResultPageFailedStructuredPage2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ItemsItem6?), TypeInfoPropertyName = "NullableItemsItem62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.StructuredResultPageItemDiscriminatorType?), TypeInfoPropertyName = "NullableStructuredResultPageItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, double?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32Double2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.RelatedNodeInfo, global::System.Collections.Generic.IList<global::LlamaParse.RelatedNodeInfo>>?), TypeInfoPropertyName = "NullableAnyOfRelatedNodeInfoIListRelatedNodeInfo2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetricEventType?), TypeInfoPropertyName = "NullableUsageMetricEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UsageMetricAggregateResponseGroupByItem?), TypeInfoPropertyName = "NullableUsageMetricAggregateResponseGroupByItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?>?), TypeInfoPropertyName = "NullableAnyOfStringInt322")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType?), TypeInfoPropertyName = "NullableValidationRuleTemplateVariant1DiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ValueFilterOperator?), TypeInfoPropertyName = "NullableValueFilterOperator2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, bool?, double?, global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, bool?, double?>>>?), TypeInfoPropertyName = "NullableAnyOfStringInt32BooleanDoubleIListAnyOfStringInt32BooleanDouble2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, bool?, double?>?), TypeInfoPropertyName = "NullableAnyOfStringInt32BooleanDouble2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyConfigurationTier?), TypeInfoPropertyName = "NullableVerifyConfigurationTier2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyJobResponseStatus?), TypeInfoPropertyName = "NullableVerifyJobResponseStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyJobResponseDocumentInputType?), TypeInfoPropertyName = "NullableVerifyJobResponseDocumentInputType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VerifyResultVerdict?), TypeInfoPropertyName = "NullableVerifyResultVerdict2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.VertexEmbeddingMode?), TypeInfoPropertyName = "NullableVertexEmbeddingMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item?), TypeInfoPropertyName = "NullableWebhookConfigCreateRequestWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookOutputFormat?), TypeInfoPropertyName = "NullableWebhookConfigCreateRequestWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigResponseTenantType?), TypeInfoPropertyName = "NullableWebhookConfigResponseTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item?), TypeInfoPropertyName = "NullableWebhookConfigResponseWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigResponseWebhookOutputFormat?), TypeInfoPropertyName = "NullableWebhookConfigResponseWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item?), TypeInfoPropertyName = "NullableWebhookConfigUpdateRequestWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookOutputFormat?), TypeInfoPropertyName = "NullableWebhookConfigUpdateRequestWebhookOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item?), TypeInfoPropertyName = "NullableWebhookConfigurationWebhookEventsVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item?), TypeInfoPropertyName = "NullableListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy?), TypeInfoPropertyName = "NullableListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy?), TypeInfoPropertyName = "NullablePaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListSplitJobsApiV1SplitJobsGetStatus?), TypeInfoPropertyName = "NullableListSplitJobsApiV1SplitJobsGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition?), TypeInfoPropertyName = "NullableGetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem?), TypeInfoPropertyName = "NullableAggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetType?), TypeInfoPropertyName = "NullableListDirectoriesApiV1BetaDirectoriesGetType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item?), TypeInfoPropertyName = "NullableListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item?), TypeInfoPropertyName = "NullableListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType?), TypeInfoPropertyName = "NullableCreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType?), TypeInfoPropertyName = "NullableListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType?), TypeInfoPropertyName = "NullableGetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType?), TypeInfoPropertyName = "NullableUpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType?), TypeInfoPropertyName = "NullableDeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListSplitJobsApiV1BetaSplitJobsGetStatus?), TypeInfoPropertyName = "NullableListSplitJobsApiV1BetaSplitJobsGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item?), TypeInfoPropertyName = "NullableListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListParseJobsApiV2ParseGetStatus?), TypeInfoPropertyName = "NullableListParseJobsApiV2ParseGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition?), TypeInfoPropertyName = "NullableGetParseJobCompletionApiV2ParseJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListClassifyJobsApiV2ClassifyGetStatus?), TypeInfoPropertyName = "NullableListClassifyJobsApiV2ClassifyGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition?), TypeInfoPropertyName = "NullableGetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetStatus?), TypeInfoPropertyName = "NullableListExtractJobsApiV2ExtractGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetReviewStatus?), TypeInfoPropertyName = "NullableListExtractJobsApiV2ExtractGetReviewStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition?), TypeInfoPropertyName = "NullableGetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.CreateExtractReviewApiV2ExtractJobIdReviewPostOrigin?), TypeInfoPropertyName = "NullableCreateExtractReviewApiV2ExtractJobIdReviewPostOrigin2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListPipelinesApiV2PipelinesGetPipelineType?), TypeInfoPropertyName = "NullableListPipelinesApiV2PipelinesGetPipelineType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.QueryWebhookConfigsApiV2WebhookConfigsGetTenantType?), TypeInfoPropertyName = "NullableQueryWebhookConfigsApiV2WebhookConfigsGetTenantType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType?), TypeInfoPropertyName = "NullableQueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListBatchesApiV2BatchesGetStatus?), TypeInfoPropertyName = "NullableListBatchesApiV2BatchesGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.ListVerifyJobsApiAlphaVerifyGetStatus?), TypeInfoPropertyName = "NullableListVerifyJobsApiAlphaVerifyGetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AggregateGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AgentData>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.WebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.BatchResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.BatchResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ParserLanguages>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.InputMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.MessageAnnotation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ClassifyV2Rule>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ClassifyV2JobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ClassifyConfigurationWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<int>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.BBox>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.CompositeRetrievedTextNodeWithScore>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PageScreenshotNodeWithScore>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PageFigureNodeWithScore>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ConfigurationReference>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ConfigurationResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.DataSink>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::System.Collections.Generic.List<object>, string, int?, double?, bool?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Guid>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.RetrieverPipeline>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.DirectoryFileResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.DirectoryResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ExtractAgent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<object, global::System.Collections.Generic.List<object>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ExtractReviewEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ExtractReviewFieldChange>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ExtractReviewFlag>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ExtractV2Job>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ValidationRuleResult>))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.FileAttachmentMetadata>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.FileFindEntry>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.FileGrepMatch>))]
    #pragma warning restore CS0618
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.FileV2>))]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<double?, int?, string, global::System.DateTime?>?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.JsonItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ValueItemsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<long>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<global::LlamaParse.FormListTextItem, global::LlamaParse.FormListItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ItemsItem3>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, global::LlamaParse.FormTableCellItems>?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, global::LlamaParse.FormTableCellItems>?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ItemsItem5>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.FormTextGrounding>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::LlamaParse.FormTextGrounding>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.GroundedLine>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<global::LlamaParse.FormsResultPage, global::LlamaParse.FailedFormsPage>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.Form>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.Grant>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.GroundedWord>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.GroundedChar>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ValidationError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ItemsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ImageMetadata>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.IndexProductEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.IndexResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<global::LlamaParse.TextItem, global::LlamaParse.ListItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.LlamaParseOutputOptionsGranularBboxe>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.StoredWebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AutoModeConfigurationEntry>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.IngestionErrorResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<global::LlamaParse.MarkdownResultPage, global::LlamaParse.FailedMarkdownPage>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.MarkdownLineNumberAnnotation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ProjectRoleAssignment>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?, string, global::System.Collections.Generic.List<string>, global::System.Collections.Generic.List<double>, global::System.Collections.Generic.List<int>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<global::LlamaParse.MetadataFilter, global::LlamaParse.MetadataFilters>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.MetadataResultPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<int?, double?, global::System.Collections.Generic.List<global::LlamaParse.AnyOf<int?, double?>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<int?, double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.OrganizationResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ExtractRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.CloudDocument>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PipelineFile>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ParseJobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.LlamaParseWebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.StoredParseWebhookConfiguration>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ParseVersionsResponseFastItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ParseVersionsResponseCostEffectiveItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ParseVersionsResponseAgenticItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ParseVersionsResponseAgenticPlu>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PipelineFileResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PipelineResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ChatMessage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ProjectResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.ValueFilter, global::System.Collections.Generic.List<global::LlamaParse.NumericRangeFilter>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.NumericRangeFilter>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.RetrievalResult>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.TextNodeWithScore>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.Retriever>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.RevisionTargetSpan>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.RoleDefinitionPermission>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, int?, double?, bool?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.EventsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ChatSessionSummary>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.SplitCategory>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.SplitJobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.SplitJobResponseBeta>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.SplitConfigurationWarning>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.SplitSegmentResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AttachmentRef>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, global::System.Collections.Generic.List<string>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<global::LlamaParse.StructuredResultPage, global::LlamaParse.FailedStructuredPage>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ItemsItem6>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.Revision>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ParseConcernItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.TableTextRun>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, int?, double?>?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, int?, double?>?>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.TableCellStyle>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<global::LlamaParse.RelatedNodeInfo, global::System.Collections.Generic.List<global::LlamaParse.RelatedNodeInfo>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.RelatedNodeInfo>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.TextResultPage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.UsageMetricAggregateResponseGroupByItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.UsageMetricAggregateBucket>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.UsageMetric>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, int?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ValidationFailure>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ValidationRule>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::LlamaParse.AnyOf<string, int?, bool?, double?, global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, int?, bool?, double?>>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AnyOf<string, int?, bool?, double?>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.VerifyRegion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.VerifyEvidence>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.VerifyDegradedTool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.VerifyHeatmap>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.VerifyPageDimension>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.VerifyJobResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.VerifySuspectRegion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.WebhookConfigResponse>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PipelineDataSourceCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PipelineFileCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.CloudDocumentCreate>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.DataSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.EmbeddingModelConfig>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.Organization>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.Project>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PageScreenshotMetadata>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PageFigureMetadata>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PipelineListItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.PipelineDataSource>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.TextNode>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.LlamaParseSupportedFileExtensions>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.ExtractJob>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::LlamaParse.RoleDefinition>))]
    internal sealed partial class SourceGenerationContextChunk2 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static SourceGenerationContext Default { get; } = new(DefaultOptions);

        private SourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

                internal static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::LlamaParse.JsonConverters.Parameters2JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ParametersJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ParametersVariant1JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EmbeddingConfigJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EmbeddingConfig2JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EmbeddingConfigVariant14JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ItemsItemJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.JsonItemJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ValueItemsVariant1ItemJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ItemsItem3JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ItemsItem5JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.PrincipalJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ScopeJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ItemsItem2JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.MetadataScalarValueJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.MetadataValueJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EmbeddingConfig3JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EmbeddingConfigVariant1JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EmbeddingConfigVariant13JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EmbeddingConfigVariant12JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.EventsItemJsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.ItemsItem6JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.TemplateVariant1JsonConverter());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.NoneSegmentationConfig, global::LlamaParse.PageSegmentationConfig, global::LlamaParse.ElementSegmentationConfig>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.NoneChunkingConfig, global::LlamaParse.CharacterChunkingConfig, global::LlamaParse.TokenChunkingConfig, global::LlamaParse.SentenceChunkingConfig, global::LlamaParse.SemanticChunkingConfig>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.AutoModeParsingConfVersion?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, global::System.Guid?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, global::System.Guid?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::LlamaParse.CloudPineconeVectorStore, global::LlamaParse.CloudPostgresVectorStore, global::LlamaParse.CloudQdrantVectorStore, global::LlamaParse.CloudAzureAISearchVectorStore, global::LlamaParse.CloudMongoDBAtlasVectorSearch, global::LlamaParse.CloudMilvusVectorStore, global::LlamaParse.CloudAstraDBVectorStore>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ExtractModels?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ExtractReviewCreatedDetail, global::LlamaParse.ExtractReviewRejectedDetail, global::LlamaParse.ExtractReviewSignedOffDetail>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<double?, int?, string, global::System.DateTime?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.FormListTextItem, global::LlamaParse.FormListItem>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, global::LlamaParse.FormTableCellItems>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.FormsResultPage, global::LlamaParse.FailedFormsPage>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<bool?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, global::System.Guid?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.TextItem, global::LlamaParse.ListItem>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.MarkdownResultPage, global::LlamaParse.FailedMarkdownPage>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, double?, string, global::System.Collections.Generic.IList<string>, global::System.Collections.Generic.IList<double>, global::System.Collections.Generic.IList<int>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.MetadataFilter, global::LlamaParse.MetadataFilters>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, double?, global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<int?, double?>>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<int?, double?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ParseJobResponseErrorCode?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ParseRequestConfigurationTier?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ParseRequestConfigurationVersion?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ParseV2ParametersVersion?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::LlamaParse.CloudS3DataSource, global::LlamaParse.CloudAzStorageBlobDataSource, global::LlamaParse.CloudGoogleDriveDataSource, global::LlamaParse.CloudOneDriveDataSource, global::LlamaParse.CloudSharepointDataSource, global::LlamaParse.CloudSlackDataSource, global::LlamaParse.CloudNotionPageDataSource, global::LlamaParse.CloudConfluenceDataSource, global::LlamaParse.CloudJiraDataSource, global::LlamaParse.CloudJiraDataSourceV2, global::LlamaParse.CloudBoxDataSource>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.AutoTransformConfig, global::LlamaParse.AdvancedModeTransformConfig>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ObjectType?, string>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<object, global::System.Collections.Generic.IList<object>, string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.ValueFilter, global::System.Collections.Generic.IList<global::LlamaParse.NumericRangeFilter>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, int?, double?, bool?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.StructuredResultPage, global::LlamaParse.FailedStructuredPage>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, int?, double?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<global::LlamaParse.RelatedNodeInfo, global::System.Collections.Generic.IList<global::LlamaParse.RelatedNodeInfo>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, int?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, int?, bool?, double?, global::System.Collections.Generic.IList<global::LlamaParse.AnyOf<string, int?, bool?, double?>>>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, int?, bool?, double?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.AnyOfJsonConverter<string, global::System.Guid?>());
            options.Converters.Add(new global::LlamaParse.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::LlamaParse.AutoModeConfigurationEntryMinComplexity)

                    || typeToConvert == typeof(global::LlamaParse.AutoModeConfigurationEntryMinComplexity?)

                    || typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfTier)

                    || typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfTier?)

                    || typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfVersion)

                    || typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfVersion?)

                    || typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfSpecializedChartParsing)

                    || typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfSpecializedChartParsing?)

                    || typeToConvert == typeof(global::LlamaParse.BatchResponseStatus)

                    || typeToConvert == typeof(global::LlamaParse.BatchResponseStatus?)

                    || typeToConvert == typeof(global::LlamaParse.BoxAuthMechanism)

                    || typeToConvert == typeof(global::LlamaParse.BoxAuthMechanism?)

                    || typeToConvert == typeof(global::LlamaParse.ChatSessionSummarySharedAccess)

                    || typeToConvert == typeof(global::LlamaParse.ChatSessionSummarySharedAccess?)

                    || typeToConvert == typeof(global::LlamaParse.ClassifyConfigurationWarningCode)

                    || typeToConvert == typeof(global::LlamaParse.ClassifyConfigurationWarningCode?)

                    || typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseStatus)

                    || typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseStatus?)

                    || typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseDocumentInputType)

                    || typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseDocumentInputType?)

                    || typeToConvert == typeof(global::LlamaParse.CloudJiraDataSourceV2ApiVersion)

                    || typeToConvert == typeof(global::LlamaParse.CloudJiraDataSourceV2ApiVersion?)

                    || typeToConvert == typeof(global::LlamaParse.CompositeRetrievalMode)

                    || typeToConvert == typeof(global::LlamaParse.CompositeRetrievalMode?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurableDataSinkNames)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurableDataSinkNames?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurableDataSourceNames)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurableDataSourceNames?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationCreateRequestParametersDiscriminatorProductType)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationCreateRequestParametersDiscriminatorProductType?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceKind)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceKind?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceProductType)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceProductType?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationResponseProductType)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationResponseProductType?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationResponseParametersDiscriminatorProductType)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationResponseParametersDiscriminatorProductType?)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductType)

                    || typeToConvert == typeof(global::LlamaParse.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductType?)

                    || typeToConvert == typeof(global::LlamaParse.DataSourceReaderVersionMetadataReaderVersion)

                    || typeToConvert == typeof(global::LlamaParse.DataSourceReaderVersionMetadataReaderVersion?)

                    || typeToConvert == typeof(global::LlamaParse.DirectoryCreateRequestType)

                    || typeToConvert == typeof(global::LlamaParse.DirectoryCreateRequestType?)

                    || typeToConvert == typeof(global::LlamaParse.DirectoryResponseType)

                    || typeToConvert == typeof(global::LlamaParse.DirectoryResponseType?)

                    || typeToConvert == typeof(global::LlamaParse.DocumentChunkMode)

                    || typeToConvert == typeof(global::LlamaParse.DocumentChunkMode?)

                    || typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigEmbeddingConfigDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigEmbeddingConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigPriority)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigPriority?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigurationTier)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigurationTier?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigurationExtractionTarget)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigurationExtractionTarget?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigurationParseTier)

                    || typeToConvert == typeof(global::LlamaParse.ExtractConfigurationParseTier?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractJobStatus)

                    || typeToConvert == typeof(global::LlamaParse.ExtractJobStatus?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractJobCreatePriority)

                    || typeToConvert == typeof(global::LlamaParse.ExtractJobCreatePriority?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractMode)

                    || typeToConvert == typeof(global::LlamaParse.ExtractMode?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractModels)

                    || typeToConvert == typeof(global::LlamaParse.ExtractModels?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewCreatedDetailOrigin)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewCreatedDetailOrigin?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewEventKind)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewEventKind?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldActionAction)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldActionAction?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldChangeChange)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldChangeChange?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewFlagReason)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewFlagReason?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewResponseStatus)

                    || typeToConvert == typeof(global::LlamaParse.ExtractReviewResponseStatus?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractState)

                    || typeToConvert == typeof(global::LlamaParse.ExtractState?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractTarget)

                    || typeToConvert == typeof(global::LlamaParse.ExtractTarget?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersTier)

                    || typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersTier?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersExtractionTarget)

                    || typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersExtractionTarget?)

                    || typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersParseTier)

                    || typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersParseTier?)

                    || typeToConvert == typeof(global::LlamaParse.FailPageMode)

                    || typeToConvert == typeof(global::LlamaParse.FailPageMode?)

                    || typeToConvert == typeof(global::LlamaParse.FilterCondition)

                    || typeToConvert == typeof(global::LlamaParse.FilterCondition?)

                    || typeToConvert == typeof(global::LlamaParse.FilterOperator)

                    || typeToConvert == typeof(global::LlamaParse.FilterOperator?)

                    || typeToConvert == typeof(global::LlamaParse.FooterItemItemDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.FooterItemItemDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.FormJsonItemDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.FormJsonItemDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.FormFieldField)

                    || typeToConvert == typeof(global::LlamaParse.FormFieldField?)

                    || typeToConvert == typeof(global::LlamaParse.FormFieldValueItemsVariant1ItemDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.FormFieldValueItemsVariant1ItemDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.FormSectionItemDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.FormSectionItemDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.FormTableCellItemsItemDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.FormTableCellItemsItemDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.FormatRuleTemplateNamedFormat)

                    || typeToConvert == typeof(global::LlamaParse.FormatRuleTemplateNamedFormat?)

                    || typeToConvert == typeof(global::LlamaParse.GrantPrincipalDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.GrantPrincipalDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.GrantScopeDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.GrantScopeDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.GrantRole)

                    || typeToConvert == typeof(global::LlamaParse.GrantRole?)

                    || typeToConvert == typeof(global::LlamaParse.GrantCreateRequestRole)

                    || typeToConvert == typeof(global::LlamaParse.GrantCreateRequestRole?)

                    || typeToConvert == typeof(global::LlamaParse.GrantUpdateRequestRole)

                    || typeToConvert == typeof(global::LlamaParse.GrantUpdateRequestRole?)

                    || typeToConvert == typeof(global::LlamaParse.HeaderItemItemDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.HeaderItemItemDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.ImageMetadataCategory)

                    || typeToConvert == typeof(global::LlamaParse.ImageMetadataCategory?)

                    || typeToConvert == typeof(global::LlamaParse.IndexCreateRequestVectorTarget)

                    || typeToConvert == typeof(global::LlamaParse.IndexCreateRequestVectorTarget?)

                    || typeToConvert == typeof(global::LlamaParse.JobNameMapping)

                    || typeToConvert == typeof(global::LlamaParse.JobNameMapping?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsGranularBboxe)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsGranularBboxe?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseParametersPriority)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseParametersPriority?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsSpecializedChartParsing)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsSpecializedChartParsing?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsForms)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsForms?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseSupportedFileExtensions)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseSupportedFileExtensions?)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseWebhookConfigurationWebhookOutputFormat)

                    || typeToConvert == typeof(global::LlamaParse.LlamaParseWebhookConfigurationWebhookOutputFormat?)

                    || typeToConvert == typeof(global::LlamaParse.ManagedIngestionStatus)

                    || typeToConvert == typeof(global::LlamaParse.ManagedIngestionStatus?)

                    || typeToConvert == typeof(global::LlamaParse.MemberAccessRequestOrganizationRole)

                    || typeToConvert == typeof(global::LlamaParse.MemberAccessRequestOrganizationRole?)

                    || typeToConvert == typeof(global::LlamaParse.MessageRole)

                    || typeToConvert == typeof(global::LlamaParse.MessageRole?)

                    || typeToConvert == typeof(global::LlamaParse.NodeRelationship)

                    || typeToConvert == typeof(global::LlamaParse.NodeRelationship?)

                    || typeToConvert == typeof(global::LlamaParse.NumericRangeFilterOperator)

                    || typeToConvert == typeof(global::LlamaParse.NumericRangeFilterOperator?)

                    || typeToConvert == typeof(global::LlamaParse.ObjectType)

                    || typeToConvert == typeof(global::LlamaParse.ObjectType?)

                    || typeToConvert == typeof(global::LlamaParse.PGVectorDistanceMethod)

                    || typeToConvert == typeof(global::LlamaParse.PGVectorDistanceMethod?)

                    || typeToConvert == typeof(global::LlamaParse.PGVectorVectorType)

                    || typeToConvert == typeof(global::LlamaParse.PGVectorVectorType?)

                    || typeToConvert == typeof(global::LlamaParse.ParseJobResponseStatus)

                    || typeToConvert == typeof(global::LlamaParse.ParseJobResponseStatus?)

                    || typeToConvert == typeof(global::LlamaParse.ParseJobResponseErrorCode)

                    || typeToConvert == typeof(global::LlamaParse.ParseJobResponseErrorCode?)

                    || typeToConvert == typeof(global::LlamaParse.ParsePlanLevel)

                    || typeToConvert == typeof(global::LlamaParse.ParsePlanLevel?)

                    || typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationTier)

                    || typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationTier?)

                    || typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationVersion)

                    || typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationVersion?)

                    || typeToConvert == typeof(global::LlamaParse.ParseV2ParametersTier)

                    || typeToConvert == typeof(global::LlamaParse.ParseV2ParametersTier?)

                    || typeToConvert == typeof(global::LlamaParse.ParseV2ParametersVersion)

                    || typeToConvert == typeof(global::LlamaParse.ParseV2ParametersVersion?)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseFastItem)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseFastItem?)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseCostEffectiveItem)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseCostEffectiveItem?)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticItem)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticItem?)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticPlu)

                    || typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticPlu?)

                    || typeToConvert == typeof(global::LlamaParse.ParserLanguages)

                    || typeToConvert == typeof(global::LlamaParse.ParserLanguages?)

                    || typeToConvert == typeof(global::LlamaParse.ParsingMode)

                    || typeToConvert == typeof(global::LlamaParse.ParsingMode?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineStatus)

                    || typeToConvert == typeof(global::LlamaParse.PipelineStatus?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineEmbeddingConfigDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.PipelineEmbeddingConfigDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineCreateEmbeddingConfigVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.PipelineCreateEmbeddingConfigVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDataSourceStatus)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDataSourceStatus?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusState)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusState?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusReason)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusReason?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1State)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1State?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1Reason)

                    || typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1Reason?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineFileStatus)

                    || typeToConvert == typeof(global::LlamaParse.PipelineFileStatus?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineFileResponseStatus)

                    || typeToConvert == typeof(global::LlamaParse.PipelineFileResponseStatus?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineListItemStatus)

                    || typeToConvert == typeof(global::LlamaParse.PipelineListItemStatus?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineListItemEmbeddingConfigVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.PipelineListItemEmbeddingConfigVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineResponsePipelineType)

                    || typeToConvert == typeof(global::LlamaParse.PipelineResponsePipelineType?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineResponseStatus)

                    || typeToConvert == typeof(global::LlamaParse.PipelineResponseStatus?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineType)

                    || typeToConvert == typeof(global::LlamaParse.PipelineType?)

                    || typeToConvert == typeof(global::LlamaParse.PipelineUpdateEmbeddingConfigVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.PipelineUpdateEmbeddingConfigVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.Pooling)

                    || typeToConvert == typeof(global::LlamaParse.Pooling?)

                    || typeToConvert == typeof(global::LlamaParse.ProjectRoleAssignmentRole)

                    || typeToConvert == typeof(global::LlamaParse.ProjectRoleAssignmentRole?)

                    || typeToConvert == typeof(global::LlamaParse.PublicModelName)

                    || typeToConvert == typeof(global::LlamaParse.PublicModelName?)

                    || typeToConvert == typeof(global::LlamaParse.ReRankerType)

                    || typeToConvert == typeof(global::LlamaParse.ReRankerType?)

                    || typeToConvert == typeof(global::LlamaParse.RetrievalMode)

                    || typeToConvert == typeof(global::LlamaParse.RetrievalMode?)

                    || typeToConvert == typeof(global::LlamaParse.RevisionType)

                    || typeToConvert == typeof(global::LlamaParse.RevisionType?)

                    || typeToConvert == typeof(global::LlamaParse.RoleDefinitionName)

                    || typeToConvert == typeof(global::LlamaParse.RoleDefinitionName?)

                    || typeToConvert == typeof(global::LlamaParse.RoleDefinitionScopeType)

                    || typeToConvert == typeof(global::LlamaParse.RoleDefinitionScopeType?)

                    || typeToConvert == typeof(global::LlamaParse.RoleDefinitionPermission)

                    || typeToConvert == typeof(global::LlamaParse.RoleDefinitionPermission?)

                    || typeToConvert == typeof(global::LlamaParse.RuleConditionOperator)

                    || typeToConvert == typeof(global::LlamaParse.RuleConditionOperator?)

                    || typeToConvert == typeof(global::LlamaParse.SessionCreateSharedAccess)

                    || typeToConvert == typeof(global::LlamaParse.SessionCreateSharedAccess?)

                    || typeToConvert == typeof(global::LlamaParse.SessionDetailSharedAccess)

                    || typeToConvert == typeof(global::LlamaParse.SessionDetailSharedAccess?)

                    || typeToConvert == typeof(global::LlamaParse.SessionDetailEventDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.SessionDetailEventDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.SparseModelType)

                    || typeToConvert == typeof(global::LlamaParse.SparseModelType?)

                    || typeToConvert == typeof(global::LlamaParse.SplitConfigurationParseTier)

                    || typeToConvert == typeof(global::LlamaParse.SplitConfigurationParseTier?)

                    || typeToConvert == typeof(global::LlamaParse.SplitConfigurationWarningCode)

                    || typeToConvert == typeof(global::LlamaParse.SplitConfigurationWarningCode?)

                    || typeToConvert == typeof(global::LlamaParse.SplitJobResponseDocumentInputType)

                    || typeToConvert == typeof(global::LlamaParse.SplitJobResponseDocumentInputType?)

                    || typeToConvert == typeof(global::LlamaParse.SplitStrategyAllowUncategorized)

                    || typeToConvert == typeof(global::LlamaParse.SplitStrategyAllowUncategorized?)

                    || typeToConvert == typeof(global::LlamaParse.SplitStrategySegmentBoundary)

                    || typeToConvert == typeof(global::LlamaParse.SplitStrategySegmentBoundary?)

                    || typeToConvert == typeof(global::LlamaParse.SplitV1ParametersParseTier)

                    || typeToConvert == typeof(global::LlamaParse.SplitV1ParametersParseTier?)

                    || typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTier)

                    || typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTier?)

                    || typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTableMergeSensitivity)

                    || typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTableMergeSensitivity?)

                    || typeToConvert == typeof(global::LlamaParse.StatusEnum)

                    || typeToConvert == typeof(global::LlamaParse.StatusEnum?)

                    || typeToConvert == typeof(global::LlamaParse.StoredParseWebhookConfigurationWebhookOutputFormat)

                    || typeToConvert == typeof(global::LlamaParse.StoredParseWebhookConfigurationWebhookOutputFormat?)

                    || typeToConvert == typeof(global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.StringFilterOperator)

                    || typeToConvert == typeof(global::LlamaParse.StringFilterOperator?)

                    || typeToConvert == typeof(global::LlamaParse.StructuredResultPageItemDiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.StructuredResultPageItemDiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.SupportedLLMModelNames)

                    || typeToConvert == typeof(global::LlamaParse.SupportedLLMModelNames?)

                    || typeToConvert == typeof(global::LlamaParse.UsageMetricEventType)

                    || typeToConvert == typeof(global::LlamaParse.UsageMetricEventType?)

                    || typeToConvert == typeof(global::LlamaParse.UsageMetricAggregateResponseGroupByItem)

                    || typeToConvert == typeof(global::LlamaParse.UsageMetricAggregateResponseGroupByItem?)

                    || typeToConvert == typeof(global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType)

                    || typeToConvert == typeof(global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType?)

                    || typeToConvert == typeof(global::LlamaParse.ValueFilterOperator)

                    || typeToConvert == typeof(global::LlamaParse.ValueFilterOperator?)

                    || typeToConvert == typeof(global::LlamaParse.VerifyConfigurationTier)

                    || typeToConvert == typeof(global::LlamaParse.VerifyConfigurationTier?)

                    || typeToConvert == typeof(global::LlamaParse.VerifyJobResponseStatus)

                    || typeToConvert == typeof(global::LlamaParse.VerifyJobResponseStatus?)

                    || typeToConvert == typeof(global::LlamaParse.VerifyJobResponseDocumentInputType)

                    || typeToConvert == typeof(global::LlamaParse.VerifyJobResponseDocumentInputType?)

                    || typeToConvert == typeof(global::LlamaParse.VerifyResultVerdict)

                    || typeToConvert == typeof(global::LlamaParse.VerifyResultVerdict?)

                    || typeToConvert == typeof(global::LlamaParse.VertexEmbeddingMode)

                    || typeToConvert == typeof(global::LlamaParse.VertexEmbeddingMode?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookOutputFormat)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookOutputFormat?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseTenantType)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseTenantType?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookOutputFormat)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookOutputFormat?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookOutputFormat)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookOutputFormat?)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy?)

                    || typeToConvert == typeof(global::LlamaParse.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy)

                    || typeToConvert == typeof(global::LlamaParse.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy?)

                    || typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1SplitJobsGetStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1SplitJobsGetStatus?)

                    || typeToConvert == typeof(global::LlamaParse.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition)

                    || typeToConvert == typeof(global::LlamaParse.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition?)

                    || typeToConvert == typeof(global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem)

                    || typeToConvert == typeof(global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem?)

                    || typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetType)

                    || typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetType?)

                    || typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType)

                    || typeToConvert == typeof(global::LlamaParse.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType?)

                    || typeToConvert == typeof(global::LlamaParse.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType)

                    || typeToConvert == typeof(global::LlamaParse.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType?)

                    || typeToConvert == typeof(global::LlamaParse.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType)

                    || typeToConvert == typeof(global::LlamaParse.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType?)

                    || typeToConvert == typeof(global::LlamaParse.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType)

                    || typeToConvert == typeof(global::LlamaParse.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType?)

                    || typeToConvert == typeof(global::LlamaParse.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType)

                    || typeToConvert == typeof(global::LlamaParse.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType?)

                    || typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1BetaSplitJobsGetStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1BetaSplitJobsGetStatus?)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item?)

                    || typeToConvert == typeof(global::LlamaParse.ListParseJobsApiV2ParseGetStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListParseJobsApiV2ParseGetStatus?)

                    || typeToConvert == typeof(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition)

                    || typeToConvert == typeof(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition?)

                    || typeToConvert == typeof(global::LlamaParse.ListClassifyJobsApiV2ClassifyGetStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListClassifyJobsApiV2ClassifyGetStatus?)

                    || typeToConvert == typeof(global::LlamaParse.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition)

                    || typeToConvert == typeof(global::LlamaParse.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition?)

                    || typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetStatus?)

                    || typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetReviewStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetReviewStatus?)

                    || typeToConvert == typeof(global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition)

                    || typeToConvert == typeof(global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition?)

                    || typeToConvert == typeof(global::LlamaParse.CreateExtractReviewApiV2ExtractJobIdReviewPostOrigin)

                    || typeToConvert == typeof(global::LlamaParse.CreateExtractReviewApiV2ExtractJobIdReviewPostOrigin?)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelinesApiV2PipelinesGetPipelineType)

                    || typeToConvert == typeof(global::LlamaParse.ListPipelinesApiV2PipelinesGetPipelineType?)

                    || typeToConvert == typeof(global::LlamaParse.QueryWebhookConfigsApiV2WebhookConfigsGetTenantType)

                    || typeToConvert == typeof(global::LlamaParse.QueryWebhookConfigsApiV2WebhookConfigsGetTenantType?)

                    || typeToConvert == typeof(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType)

                    || typeToConvert == typeof(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType?)

                    || typeToConvert == typeof(global::LlamaParse.ListBatchesApiV2BatchesGetStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListBatchesApiV2BatchesGetStatus?)

                    || typeToConvert == typeof(global::LlamaParse.ListVerifyJobsApiAlphaVerifyGetStatus)

                    || typeToConvert == typeof(global::LlamaParse.ListVerifyJobsApiAlphaVerifyGetStatus?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::LlamaParse.AutoModeConfigurationEntryMinComplexity))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeConfigurationEntryMinComplexityJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AutoModeConfigurationEntryMinComplexity?))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeConfigurationEntryMinComplexityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfTier))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeParsingConfTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfTier?))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeParsingConfTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfVersion))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeParsingConfVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfVersion?))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeParsingConfVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfSpecializedChartParsing))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeParsingConfSpecializedChartParsingJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AutoModeParsingConfSpecializedChartParsing?))
                {
                    return new global::LlamaParse.JsonConverters.AutoModeParsingConfSpecializedChartParsingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.BatchResponseStatus))
                {
                    return new global::LlamaParse.JsonConverters.BatchResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.BatchResponseStatus?))
                {
                    return new global::LlamaParse.JsonConverters.BatchResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.BoxAuthMechanism))
                {
                    return new global::LlamaParse.JsonConverters.BoxAuthMechanismJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.BoxAuthMechanism?))
                {
                    return new global::LlamaParse.JsonConverters.BoxAuthMechanismNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ChatSessionSummarySharedAccess))
                {
                    return new global::LlamaParse.JsonConverters.ChatSessionSummarySharedAccessJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ChatSessionSummarySharedAccess?))
                {
                    return new global::LlamaParse.JsonConverters.ChatSessionSummarySharedAccessNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ClassifyConfigurationWarningCode))
                {
                    return new global::LlamaParse.JsonConverters.ClassifyConfigurationWarningCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ClassifyConfigurationWarningCode?))
                {
                    return new global::LlamaParse.JsonConverters.ClassifyConfigurationWarningCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseStatus))
                {
                    return new global::LlamaParse.JsonConverters.ClassifyV2JobResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ClassifyV2JobResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseDocumentInputType))
                {
                    return new global::LlamaParse.JsonConverters.ClassifyV2JobResponseDocumentInputTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ClassifyV2JobResponseDocumentInputType?))
                {
                    return new global::LlamaParse.JsonConverters.ClassifyV2JobResponseDocumentInputTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CloudJiraDataSourceV2ApiVersion))
                {
                    return new global::LlamaParse.JsonConverters.CloudJiraDataSourceV2ApiVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CloudJiraDataSourceV2ApiVersion?))
                {
                    return new global::LlamaParse.JsonConverters.CloudJiraDataSourceV2ApiVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CompositeRetrievalMode))
                {
                    return new global::LlamaParse.JsonConverters.CompositeRetrievalModeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CompositeRetrievalMode?))
                {
                    return new global::LlamaParse.JsonConverters.CompositeRetrievalModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurableDataSinkNames))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurableDataSinkNamesJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurableDataSinkNames?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurableDataSinkNamesNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurableDataSourceNames))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurableDataSourceNamesJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurableDataSourceNames?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurableDataSourceNamesNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationCreateRequestParametersDiscriminatorProductType))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationCreateRequestParametersDiscriminatorProductTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationCreateRequestParametersDiscriminatorProductType?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationCreateRequestParametersDiscriminatorProductTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceKind))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationReferenceKindJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceKind?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationReferenceKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceProductType))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationReferenceProductTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationReferenceProductType?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationReferenceProductTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationResponseProductType))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationResponseProductTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationResponseProductType?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationResponseProductTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationResponseParametersDiscriminatorProductType))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationResponseParametersDiscriminatorProductTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationResponseParametersDiscriminatorProductType?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationResponseParametersDiscriminatorProductTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductType))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductType?))
                {
                    return new global::LlamaParse.JsonConverters.ConfigurationUpdateRequestParametersVariant1DiscriminatorProductTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DataSourceReaderVersionMetadataReaderVersion))
                {
                    return new global::LlamaParse.JsonConverters.DataSourceReaderVersionMetadataReaderVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DataSourceReaderVersionMetadataReaderVersion?))
                {
                    return new global::LlamaParse.JsonConverters.DataSourceReaderVersionMetadataReaderVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DirectoryCreateRequestType))
                {
                    return new global::LlamaParse.JsonConverters.DirectoryCreateRequestTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DirectoryCreateRequestType?))
                {
                    return new global::LlamaParse.JsonConverters.DirectoryCreateRequestTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DirectoryResponseType))
                {
                    return new global::LlamaParse.JsonConverters.DirectoryResponseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DirectoryResponseType?))
                {
                    return new global::LlamaParse.JsonConverters.DirectoryResponseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DocumentChunkMode))
                {
                    return new global::LlamaParse.JsonConverters.DocumentChunkModeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DocumentChunkMode?))
                {
                    return new global::LlamaParse.JsonConverters.DocumentChunkModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigEmbeddingConfigDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.EmbeddingModelConfigEmbeddingConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigEmbeddingConfigDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.EmbeddingModelConfigEmbeddingConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.EmbeddingModelConfigCreateEmbeddingConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.EmbeddingModelConfigUpdateEmbeddingConfigVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigPriority))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigPriorityJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigPriority?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigPriorityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigurationTier))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigurationTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigurationTier?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigurationTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigurationExtractionTarget))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigurationExtractionTargetJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigurationExtractionTarget?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigurationExtractionTargetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigurationParseTier))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigurationParseTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractConfigurationParseTier?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractConfigurationParseTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractJobStatus))
                {
                    return new global::LlamaParse.JsonConverters.ExtractJobStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractJobStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractJobStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractJobCreatePriority))
                {
                    return new global::LlamaParse.JsonConverters.ExtractJobCreatePriorityJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractJobCreatePriority?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractJobCreatePriorityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractMode))
                {
                    return new global::LlamaParse.JsonConverters.ExtractModeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractMode?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractModels))
                {
                    return new global::LlamaParse.JsonConverters.ExtractModelsJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractModels?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractModelsNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewCreatedDetailOrigin))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewCreatedDetailOriginJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewCreatedDetailOrigin?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewCreatedDetailOriginNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewEventKind))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewEventKindJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewEventKind?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewEventKindNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldActionAction))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewFieldActionActionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldActionAction?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewFieldActionActionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldChangeChange))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewFieldChangeChangeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewFieldChangeChange?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewFieldChangeChangeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewFlagReason))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewFlagReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewFlagReason?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewFlagReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewResponseStatus))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractReviewResponseStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractReviewResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractState))
                {
                    return new global::LlamaParse.JsonConverters.ExtractStateJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractState?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractTarget))
                {
                    return new global::LlamaParse.JsonConverters.ExtractTargetJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractTarget?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractTargetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersTier))
                {
                    return new global::LlamaParse.JsonConverters.ExtractV2ParametersTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersTier?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractV2ParametersTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersExtractionTarget))
                {
                    return new global::LlamaParse.JsonConverters.ExtractV2ParametersExtractionTargetJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersExtractionTarget?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractV2ParametersExtractionTargetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersParseTier))
                {
                    return new global::LlamaParse.JsonConverters.ExtractV2ParametersParseTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ExtractV2ParametersParseTier?))
                {
                    return new global::LlamaParse.JsonConverters.ExtractV2ParametersParseTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FailPageMode))
                {
                    return new global::LlamaParse.JsonConverters.FailPageModeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FailPageMode?))
                {
                    return new global::LlamaParse.JsonConverters.FailPageModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FilterCondition))
                {
                    return new global::LlamaParse.JsonConverters.FilterConditionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FilterCondition?))
                {
                    return new global::LlamaParse.JsonConverters.FilterConditionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FilterOperator))
                {
                    return new global::LlamaParse.JsonConverters.FilterOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FilterOperator?))
                {
                    return new global::LlamaParse.JsonConverters.FilterOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FooterItemItemDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.FooterItemItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FooterItemItemDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.FooterItemItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormJsonItemDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.FormJsonItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormJsonItemDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.FormJsonItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormFieldField))
                {
                    return new global::LlamaParse.JsonConverters.FormFieldFieldJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormFieldField?))
                {
                    return new global::LlamaParse.JsonConverters.FormFieldFieldNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormFieldValueItemsVariant1ItemDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.FormFieldValueItemsVariant1ItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormFieldValueItemsVariant1ItemDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.FormFieldValueItemsVariant1ItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormSectionItemDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.FormSectionItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormSectionItemDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.FormSectionItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormTableCellItemsItemDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.FormTableCellItemsItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormTableCellItemsItemDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.FormTableCellItemsItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormatRuleTemplateNamedFormat))
                {
                    return new global::LlamaParse.JsonConverters.FormatRuleTemplateNamedFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.FormatRuleTemplateNamedFormat?))
                {
                    return new global::LlamaParse.JsonConverters.FormatRuleTemplateNamedFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantPrincipalDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.GrantPrincipalDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantPrincipalDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.GrantPrincipalDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantScopeDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.GrantScopeDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantScopeDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.GrantScopeDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantRole))
                {
                    return new global::LlamaParse.JsonConverters.GrantRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantRole?))
                {
                    return new global::LlamaParse.JsonConverters.GrantRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantCreateRequestRole))
                {
                    return new global::LlamaParse.JsonConverters.GrantCreateRequestRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantCreateRequestRole?))
                {
                    return new global::LlamaParse.JsonConverters.GrantCreateRequestRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantUpdateRequestRole))
                {
                    return new global::LlamaParse.JsonConverters.GrantUpdateRequestRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GrantUpdateRequestRole?))
                {
                    return new global::LlamaParse.JsonConverters.GrantUpdateRequestRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.HeaderItemItemDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.HeaderItemItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.HeaderItemItemDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.HeaderItemItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ImageMetadataCategory))
                {
                    return new global::LlamaParse.JsonConverters.ImageMetadataCategoryJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ImageMetadataCategory?))
                {
                    return new global::LlamaParse.JsonConverters.ImageMetadataCategoryNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.IndexCreateRequestVectorTarget))
                {
                    return new global::LlamaParse.JsonConverters.IndexCreateRequestVectorTargetJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.IndexCreateRequestVectorTarget?))
                {
                    return new global::LlamaParse.JsonConverters.IndexCreateRequestVectorTargetNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.JobNameMapping))
                {
                    return new global::LlamaParse.JsonConverters.JobNameMappingJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.JobNameMapping?))
                {
                    return new global::LlamaParse.JsonConverters.JobNameMappingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseOutputOptionsWatermarkHandlingJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsWatermarkHandling?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseOutputOptionsWatermarkHandlingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseOutputOptionsImagesToSaveVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsImagesToSaveVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseOutputOptionsImagesToSaveVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsGranularBboxe))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseOutputOptionsGranularBboxeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseOutputOptionsGranularBboxe?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseOutputOptionsGranularBboxeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseParametersPriority))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseParametersPriorityJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseParametersPriority?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseParametersPriorityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseParametersImagesToSaveVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseParametersImagesToSaveVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseParametersImagesToSaveVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsSpecializedChartParsing))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseProcessingOptionsSpecializedChartParsingJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsSpecializedChartParsing?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseProcessingOptionsSpecializedChartParsingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsForms))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseProcessingOptionsFormsJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseProcessingOptionsForms?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseProcessingOptionsFormsNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseSupportedFileExtensions))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseSupportedFileExtensionsJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseSupportedFileExtensions?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseSupportedFileExtensionsNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseWebhookConfigurationWebhookOutputFormat))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseWebhookConfigurationWebhookOutputFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.LlamaParseWebhookConfigurationWebhookOutputFormat?))
                {
                    return new global::LlamaParse.JsonConverters.LlamaParseWebhookConfigurationWebhookOutputFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ManagedIngestionStatus))
                {
                    return new global::LlamaParse.JsonConverters.ManagedIngestionStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ManagedIngestionStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ManagedIngestionStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.MemberAccessRequestOrganizationRole))
                {
                    return new global::LlamaParse.JsonConverters.MemberAccessRequestOrganizationRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.MemberAccessRequestOrganizationRole?))
                {
                    return new global::LlamaParse.JsonConverters.MemberAccessRequestOrganizationRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.MessageRole))
                {
                    return new global::LlamaParse.JsonConverters.MessageRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.MessageRole?))
                {
                    return new global::LlamaParse.JsonConverters.MessageRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.NodeRelationship))
                {
                    return new global::LlamaParse.JsonConverters.NodeRelationshipJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.NodeRelationship?))
                {
                    return new global::LlamaParse.JsonConverters.NodeRelationshipNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.NumericRangeFilterOperator))
                {
                    return new global::LlamaParse.JsonConverters.NumericRangeFilterOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.NumericRangeFilterOperator?))
                {
                    return new global::LlamaParse.JsonConverters.NumericRangeFilterOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ObjectType))
                {
                    return new global::LlamaParse.JsonConverters.ObjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ObjectType?))
                {
                    return new global::LlamaParse.JsonConverters.ObjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PGVectorDistanceMethod))
                {
                    return new global::LlamaParse.JsonConverters.PGVectorDistanceMethodJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PGVectorDistanceMethod?))
                {
                    return new global::LlamaParse.JsonConverters.PGVectorDistanceMethodNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PGVectorVectorType))
                {
                    return new global::LlamaParse.JsonConverters.PGVectorVectorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PGVectorVectorType?))
                {
                    return new global::LlamaParse.JsonConverters.PGVectorVectorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseJobResponseStatus))
                {
                    return new global::LlamaParse.JsonConverters.ParseJobResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseJobResponseStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ParseJobResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseJobResponseErrorCode))
                {
                    return new global::LlamaParse.JsonConverters.ParseJobResponseErrorCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseJobResponseErrorCode?))
                {
                    return new global::LlamaParse.JsonConverters.ParseJobResponseErrorCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParsePlanLevel))
                {
                    return new global::LlamaParse.JsonConverters.ParsePlanLevelJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParsePlanLevel?))
                {
                    return new global::LlamaParse.JsonConverters.ParsePlanLevelNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationTier))
                {
                    return new global::LlamaParse.JsonConverters.ParseRequestConfigurationTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationTier?))
                {
                    return new global::LlamaParse.JsonConverters.ParseRequestConfigurationTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationVersion))
                {
                    return new global::LlamaParse.JsonConverters.ParseRequestConfigurationVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseRequestConfigurationVersion?))
                {
                    return new global::LlamaParse.JsonConverters.ParseRequestConfigurationVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseV2ParametersTier))
                {
                    return new global::LlamaParse.JsonConverters.ParseV2ParametersTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseV2ParametersTier?))
                {
                    return new global::LlamaParse.JsonConverters.ParseV2ParametersTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseV2ParametersVersion))
                {
                    return new global::LlamaParse.JsonConverters.ParseV2ParametersVersionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseV2ParametersVersion?))
                {
                    return new global::LlamaParse.JsonConverters.ParseV2ParametersVersionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseFastItem))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseFastItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseFastItem?))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseFastItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseCostEffectiveItem))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseCostEffectiveItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseCostEffectiveItem?))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseCostEffectiveItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticItem))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseAgenticItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticItem?))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseAgenticItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticPlu))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseAgenticPluJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParseVersionsResponseAgenticPlu?))
                {
                    return new global::LlamaParse.JsonConverters.ParseVersionsResponseAgenticPluNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParserLanguages))
                {
                    return new global::LlamaParse.JsonConverters.ParserLanguagesJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParserLanguages?))
                {
                    return new global::LlamaParse.JsonConverters.ParserLanguagesNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParsingMode))
                {
                    return new global::LlamaParse.JsonConverters.ParsingModeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ParsingMode?))
                {
                    return new global::LlamaParse.JsonConverters.ParsingModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineStatus))
                {
                    return new global::LlamaParse.JsonConverters.PipelineStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineStatus?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineEmbeddingConfigDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.PipelineEmbeddingConfigDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineEmbeddingConfigDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineEmbeddingConfigDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineCreateEmbeddingConfigVariant1DiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.PipelineCreateEmbeddingConfigVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineCreateEmbeddingConfigVariant1DiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineCreateEmbeddingConfigVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDataSourceStatus))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDataSourceStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDataSourceStatus?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDataSourceStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusState))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusStateJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusState?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusStateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusReason))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusReason?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1State))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusV1StateJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1State?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusV1StateNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1Reason))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusV1ReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineDeletionStatusV1Reason?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineDeletionStatusV1ReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineFileStatus))
                {
                    return new global::LlamaParse.JsonConverters.PipelineFileStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineFileStatus?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineFileStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineFileResponseStatus))
                {
                    return new global::LlamaParse.JsonConverters.PipelineFileResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineFileResponseStatus?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineFileResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineListItemStatus))
                {
                    return new global::LlamaParse.JsonConverters.PipelineListItemStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineListItemStatus?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineListItemStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineListItemEmbeddingConfigVariant1DiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.PipelineListItemEmbeddingConfigVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineListItemEmbeddingConfigVariant1DiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineListItemEmbeddingConfigVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineResponsePipelineType))
                {
                    return new global::LlamaParse.JsonConverters.PipelineResponsePipelineTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineResponsePipelineType?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineResponsePipelineTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineResponseStatus))
                {
                    return new global::LlamaParse.JsonConverters.PipelineResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineResponseStatus?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineType))
                {
                    return new global::LlamaParse.JsonConverters.PipelineTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineType?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineUpdateEmbeddingConfigVariant1DiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.PipelineUpdateEmbeddingConfigVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PipelineUpdateEmbeddingConfigVariant1DiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.PipelineUpdateEmbeddingConfigVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.Pooling))
                {
                    return new global::LlamaParse.JsonConverters.PoolingJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.Pooling?))
                {
                    return new global::LlamaParse.JsonConverters.PoolingNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ProjectRoleAssignmentRole))
                {
                    return new global::LlamaParse.JsonConverters.ProjectRoleAssignmentRoleJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ProjectRoleAssignmentRole?))
                {
                    return new global::LlamaParse.JsonConverters.ProjectRoleAssignmentRoleNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PublicModelName))
                {
                    return new global::LlamaParse.JsonConverters.PublicModelNameJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PublicModelName?))
                {
                    return new global::LlamaParse.JsonConverters.PublicModelNameNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ReRankerType))
                {
                    return new global::LlamaParse.JsonConverters.ReRankerTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ReRankerType?))
                {
                    return new global::LlamaParse.JsonConverters.ReRankerTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RetrievalMode))
                {
                    return new global::LlamaParse.JsonConverters.RetrievalModeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RetrievalMode?))
                {
                    return new global::LlamaParse.JsonConverters.RetrievalModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RevisionType))
                {
                    return new global::LlamaParse.JsonConverters.RevisionTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RevisionType?))
                {
                    return new global::LlamaParse.JsonConverters.RevisionTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RoleDefinitionName))
                {
                    return new global::LlamaParse.JsonConverters.RoleDefinitionNameJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RoleDefinitionName?))
                {
                    return new global::LlamaParse.JsonConverters.RoleDefinitionNameNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RoleDefinitionScopeType))
                {
                    return new global::LlamaParse.JsonConverters.RoleDefinitionScopeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RoleDefinitionScopeType?))
                {
                    return new global::LlamaParse.JsonConverters.RoleDefinitionScopeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RoleDefinitionPermission))
                {
                    return new global::LlamaParse.JsonConverters.RoleDefinitionPermissionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RoleDefinitionPermission?))
                {
                    return new global::LlamaParse.JsonConverters.RoleDefinitionPermissionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RuleConditionOperator))
                {
                    return new global::LlamaParse.JsonConverters.RuleConditionOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.RuleConditionOperator?))
                {
                    return new global::LlamaParse.JsonConverters.RuleConditionOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SessionCreateSharedAccess))
                {
                    return new global::LlamaParse.JsonConverters.SessionCreateSharedAccessJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SessionCreateSharedAccess?))
                {
                    return new global::LlamaParse.JsonConverters.SessionCreateSharedAccessNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SessionDetailSharedAccess))
                {
                    return new global::LlamaParse.JsonConverters.SessionDetailSharedAccessJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SessionDetailSharedAccess?))
                {
                    return new global::LlamaParse.JsonConverters.SessionDetailSharedAccessNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SessionDetailEventDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.SessionDetailEventDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SessionDetailEventDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.SessionDetailEventDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SparseModelType))
                {
                    return new global::LlamaParse.JsonConverters.SparseModelTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SparseModelType?))
                {
                    return new global::LlamaParse.JsonConverters.SparseModelTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitConfigurationParseTier))
                {
                    return new global::LlamaParse.JsonConverters.SplitConfigurationParseTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitConfigurationParseTier?))
                {
                    return new global::LlamaParse.JsonConverters.SplitConfigurationParseTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitConfigurationWarningCode))
                {
                    return new global::LlamaParse.JsonConverters.SplitConfigurationWarningCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitConfigurationWarningCode?))
                {
                    return new global::LlamaParse.JsonConverters.SplitConfigurationWarningCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitJobResponseDocumentInputType))
                {
                    return new global::LlamaParse.JsonConverters.SplitJobResponseDocumentInputTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitJobResponseDocumentInputType?))
                {
                    return new global::LlamaParse.JsonConverters.SplitJobResponseDocumentInputTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitStrategyAllowUncategorized))
                {
                    return new global::LlamaParse.JsonConverters.SplitStrategyAllowUncategorizedJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitStrategyAllowUncategorized?))
                {
                    return new global::LlamaParse.JsonConverters.SplitStrategyAllowUncategorizedNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitStrategySegmentBoundary))
                {
                    return new global::LlamaParse.JsonConverters.SplitStrategySegmentBoundaryJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitStrategySegmentBoundary?))
                {
                    return new global::LlamaParse.JsonConverters.SplitStrategySegmentBoundaryNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitV1ParametersParseTier))
                {
                    return new global::LlamaParse.JsonConverters.SplitV1ParametersParseTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SplitV1ParametersParseTier?))
                {
                    return new global::LlamaParse.JsonConverters.SplitV1ParametersParseTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTier))
                {
                    return new global::LlamaParse.JsonConverters.SpreadsheetV1ParametersTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTier?))
                {
                    return new global::LlamaParse.JsonConverters.SpreadsheetV1ParametersTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTableMergeSensitivity))
                {
                    return new global::LlamaParse.JsonConverters.SpreadsheetV1ParametersTableMergeSensitivityJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SpreadsheetV1ParametersTableMergeSensitivity?))
                {
                    return new global::LlamaParse.JsonConverters.SpreadsheetV1ParametersTableMergeSensitivityNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StatusEnum))
                {
                    return new global::LlamaParse.JsonConverters.StatusEnumJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StatusEnum?))
                {
                    return new global::LlamaParse.JsonConverters.StatusEnumNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StoredParseWebhookConfigurationWebhookOutputFormat))
                {
                    return new global::LlamaParse.JsonConverters.StoredParseWebhookConfigurationWebhookOutputFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StoredParseWebhookConfigurationWebhookOutputFormat?))
                {
                    return new global::LlamaParse.JsonConverters.StoredParseWebhookConfigurationWebhookOutputFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.StoredWebhookConfigurationWebhookEventsVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StoredWebhookConfigurationWebhookEventsVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.StoredWebhookConfigurationWebhookEventsVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StringFilterOperator))
                {
                    return new global::LlamaParse.JsonConverters.StringFilterOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StringFilterOperator?))
                {
                    return new global::LlamaParse.JsonConverters.StringFilterOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StructuredResultPageItemDiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.StructuredResultPageItemDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.StructuredResultPageItemDiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.StructuredResultPageItemDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SupportedLLMModelNames))
                {
                    return new global::LlamaParse.JsonConverters.SupportedLLMModelNamesJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.SupportedLLMModelNames?))
                {
                    return new global::LlamaParse.JsonConverters.SupportedLLMModelNamesNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.UsageMetricEventType))
                {
                    return new global::LlamaParse.JsonConverters.UsageMetricEventTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.UsageMetricEventType?))
                {
                    return new global::LlamaParse.JsonConverters.UsageMetricEventTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.UsageMetricAggregateResponseGroupByItem))
                {
                    return new global::LlamaParse.JsonConverters.UsageMetricAggregateResponseGroupByItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.UsageMetricAggregateResponseGroupByItem?))
                {
                    return new global::LlamaParse.JsonConverters.UsageMetricAggregateResponseGroupByItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType))
                {
                    return new global::LlamaParse.JsonConverters.ValidationRuleTemplateVariant1DiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ValidationRuleTemplateVariant1DiscriminatorType?))
                {
                    return new global::LlamaParse.JsonConverters.ValidationRuleTemplateVariant1DiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ValueFilterOperator))
                {
                    return new global::LlamaParse.JsonConverters.ValueFilterOperatorJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ValueFilterOperator?))
                {
                    return new global::LlamaParse.JsonConverters.ValueFilterOperatorNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyConfigurationTier))
                {
                    return new global::LlamaParse.JsonConverters.VerifyConfigurationTierJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyConfigurationTier?))
                {
                    return new global::LlamaParse.JsonConverters.VerifyConfigurationTierNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyJobResponseStatus))
                {
                    return new global::LlamaParse.JsonConverters.VerifyJobResponseStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyJobResponseStatus?))
                {
                    return new global::LlamaParse.JsonConverters.VerifyJobResponseStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyJobResponseDocumentInputType))
                {
                    return new global::LlamaParse.JsonConverters.VerifyJobResponseDocumentInputTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyJobResponseDocumentInputType?))
                {
                    return new global::LlamaParse.JsonConverters.VerifyJobResponseDocumentInputTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyResultVerdict))
                {
                    return new global::LlamaParse.JsonConverters.VerifyResultVerdictJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VerifyResultVerdict?))
                {
                    return new global::LlamaParse.JsonConverters.VerifyResultVerdictNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VertexEmbeddingMode))
                {
                    return new global::LlamaParse.JsonConverters.VertexEmbeddingModeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.VertexEmbeddingMode?))
                {
                    return new global::LlamaParse.JsonConverters.VertexEmbeddingModeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigCreateRequestWebhookEventsVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookEventsVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigCreateRequestWebhookEventsVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookOutputFormat))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigCreateRequestWebhookOutputFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigCreateRequestWebhookOutputFormat?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigCreateRequestWebhookOutputFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseTenantType))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigResponseTenantTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseTenantType?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigResponseTenantTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigResponseWebhookEventsVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookEventsVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigResponseWebhookEventsVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookOutputFormat))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigResponseWebhookOutputFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigResponseWebhookOutputFormat?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigResponseWebhookOutputFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigUpdateRequestWebhookEventsVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookEventsVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigUpdateRequestWebhookEventsVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookOutputFormat))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigUpdateRequestWebhookOutputFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigUpdateRequestWebhookOutputFormat?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigUpdateRequestWebhookOutputFormatNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigurationWebhookEventsVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.WebhookConfigurationWebhookEventsVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.WebhookConfigurationWebhookEventsVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelineFiles2ApiV1PipelinesPipelineIdFiles2GetStatusesVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicyJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicy?))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsGetStatusRefreshPolicyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy))
                {
                    return new global::LlamaParse.JsonConverters.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicyJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicy?))
                {
                    return new global::LlamaParse.JsonConverters.PaginatedListPipelineDocumentsApiV1PipelinesPipelineIdDocumentsPaginatedGetStatusRefreshPolicyNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1SplitJobsGetStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListSplitJobsApiV1SplitJobsGetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1SplitJobsGetStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListSplitJobsApiV1SplitJobsGetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition))
                {
                    return new global::LlamaParse.JsonConverters.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetConditionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetCondition?))
                {
                    return new global::LlamaParse.JsonConverters.GetSplitJobCompletionApiV1SplitJobsSplitJobIdCompletionGetConditionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem))
                {
                    return new global::LlamaParse.JsonConverters.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItem?))
                {
                    return new global::LlamaParse.JsonConverters.AggregateUsageMetricsApiV1BetaUsageMetricsAggregateGetGroupByItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetType))
                {
                    return new global::LlamaParse.JsonConverters.ListDirectoriesApiV1BetaDirectoriesGetTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetType?))
                {
                    return new global::LlamaParse.JsonConverters.ListDirectoriesApiV1BetaDirectoriesGetTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.ListDirectoriesApiV1BetaDirectoriesGetTypesVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.ListConfigurationsApiV1BetaConfigurationsGetProductTypeVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType))
                {
                    return new global::LlamaParse.JsonConverters.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantType?))
                {
                    return new global::LlamaParse.JsonConverters.CreateWebhookConfigApiV1BetaWebhookConfigsPostTenantTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType))
                {
                    return new global::LlamaParse.JsonConverters.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantType?))
                {
                    return new global::LlamaParse.JsonConverters.ListWebhookConfigsApiV1BetaWebhookConfigsGetTenantTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType))
                {
                    return new global::LlamaParse.JsonConverters.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantType?))
                {
                    return new global::LlamaParse.JsonConverters.GetWebhookConfigApiV1BetaWebhookConfigsConfigIdGetTenantTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType))
                {
                    return new global::LlamaParse.JsonConverters.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantType?))
                {
                    return new global::LlamaParse.JsonConverters.UpdateWebhookConfigApiV1BetaWebhookConfigsConfigIdPutTenantTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType))
                {
                    return new global::LlamaParse.JsonConverters.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantType?))
                {
                    return new global::LlamaParse.JsonConverters.DeleteWebhookConfigApiV1BetaWebhookConfigsConfigIdDeleteTenantTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1BetaSplitJobsGetStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListSplitJobsApiV1BetaSplitJobsGetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListSplitJobsApiV1BetaSplitJobsGetStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListSplitJobsApiV1BetaSplitJobsGetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1ItemJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1Item?))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelineFilesApiV1BetaPipelinesPipelineIdFilesGetStatusesVariant1ItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListParseJobsApiV2ParseGetStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListParseJobsApiV2ParseGetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListParseJobsApiV2ParseGetStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListParseJobsApiV2ParseGetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition))
                {
                    return new global::LlamaParse.JsonConverters.GetParseJobCompletionApiV2ParseJobIdCompletionGetConditionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetParseJobCompletionApiV2ParseJobIdCompletionGetCondition?))
                {
                    return new global::LlamaParse.JsonConverters.GetParseJobCompletionApiV2ParseJobIdCompletionGetConditionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListClassifyJobsApiV2ClassifyGetStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListClassifyJobsApiV2ClassifyGetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListClassifyJobsApiV2ClassifyGetStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListClassifyJobsApiV2ClassifyGetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition))
                {
                    return new global::LlamaParse.JsonConverters.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetConditionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetCondition?))
                {
                    return new global::LlamaParse.JsonConverters.GetClassifyJobCompletionApiV2ClassifyJobIdCompletionGetConditionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListExtractJobsApiV2ExtractGetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListExtractJobsApiV2ExtractGetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetReviewStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListExtractJobsApiV2ExtractGetReviewStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListExtractJobsApiV2ExtractGetReviewStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListExtractJobsApiV2ExtractGetReviewStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition))
                {
                    return new global::LlamaParse.JsonConverters.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetConditionJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetCondition?))
                {
                    return new global::LlamaParse.JsonConverters.GetExtractJobCompletionApiV2ExtractJobIdCompletionGetConditionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CreateExtractReviewApiV2ExtractJobIdReviewPostOrigin))
                {
                    return new global::LlamaParse.JsonConverters.CreateExtractReviewApiV2ExtractJobIdReviewPostOriginJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.CreateExtractReviewApiV2ExtractJobIdReviewPostOrigin?))
                {
                    return new global::LlamaParse.JsonConverters.CreateExtractReviewApiV2ExtractJobIdReviewPostOriginNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelinesApiV2PipelinesGetPipelineType))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelinesApiV2PipelinesGetPipelineTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListPipelinesApiV2PipelinesGetPipelineType?))
                {
                    return new global::LlamaParse.JsonConverters.ListPipelinesApiV2PipelinesGetPipelineTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.QueryWebhookConfigsApiV2WebhookConfigsGetTenantType))
                {
                    return new global::LlamaParse.JsonConverters.QueryWebhookConfigsApiV2WebhookConfigsGetTenantTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.QueryWebhookConfigsApiV2WebhookConfigsGetTenantType?))
                {
                    return new global::LlamaParse.JsonConverters.QueryWebhookConfigsApiV2WebhookConfigsGetTenantTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType))
                {
                    return new global::LlamaParse.JsonConverters.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeType?))
                {
                    return new global::LlamaParse.JsonConverters.QueryGrantsApiV2OrganizationsOrganizationIdGrantsGetScopeTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListBatchesApiV2BatchesGetStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListBatchesApiV2BatchesGetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListBatchesApiV2BatchesGetStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListBatchesApiV2BatchesGetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListVerifyJobsApiAlphaVerifyGetStatus))
                {
                    return new global::LlamaParse.JsonConverters.ListVerifyJobsApiAlphaVerifyGetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::LlamaParse.ListVerifyJobsApiAlphaVerifyGetStatus?))
                {
                    return new global::LlamaParse.JsonConverters.ListVerifyJobsApiAlphaVerifyGetStatusNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[3];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new SourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),

                    1 => new SourceGenerationContextChunk1(new global::System.Text.Json.JsonSerializerOptions()),

                    2 => new SourceGenerationContextChunk2(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}