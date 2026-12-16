
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// The event type that is emitted
    /// </summary>
    public enum UsageMetricEventType
    {
        /// <summary>
        ///
        /// </summary>
        AudioSecondsParsed,
        /// <summary>
        ///
        /// </summary>
        ChartParsingAgentic,
        /// <summary>
        ///
        /// </summary>
        ChartParsingEfficient,
        /// <summary>
        ///
        /// </summary>
        ChartParsingPlus,
        /// <summary>
        ///
        /// </summary>
        ChatMessageSent,
        /// <summary>
        ///
        /// </summary>
        ConfidenceScoreHigh,
        /// <summary>
        ///
        /// </summary>
        CustomPromptPages,
        /// <summary>
        ///
        /// </summary>
        DirectoryCountSnapshot,
        /// <summary>
        ///
        /// </summary>
        DirectoryFileCountSnapshot,
        /// <summary>
        ///
        /// </summary>
        DirectoryFilesExported,
        /// <summary>
        ///
        /// </summary>
        DirectoryFilesIngested,
        /// <summary>
        ///
        /// </summary>
        DirectoryPagesExported,
        /// <summary>
        ///
        /// </summary>
        ExtractionEffortMaxCredits,
        /// <summary>
        ///
        /// </summary>
        ExtractionNumPages,
        /// <summary>
        ///
        /// </summary>
        ExtractionNumPagesParsed,
        /// <summary>
        ///
        /// </summary>
        FormParsingPages,
        /// <summary>
        ///
        /// </summary>
        ImageClassified,
        /// <summary>
        ///
        /// </summary>
        IndexRetrieveQuery,
        /// <summary>
        ///
        /// </summary>
        LayoutAwareChartExtraction,
        /// <summary>
        ///
        /// </summary>
        LayoutAwareParsing,
        /// <summary>
        ///
        /// </summary>
        LayoutExtracted,
        /// <summary>
        ///
        /// </summary>
        PagesClassified,
        /// <summary>
        ///
        /// </summary>
        PagesEmbedded,
        /// <summary>
        ///
        /// </summary>
        PagesIndexed,
        /// <summary>
        ///
        /// </summary>
        PagesParsed,
        /// <summary>
        ///
        /// </summary>
        PagesSplit,
        /// <summary>
        ///
        /// </summary>
        PagesVerified,
        /// <summary>
        ///
        /// </summary>
        PreciseBboxExtraction,
        /// <summary>
        ///
        /// </summary>
        SetTotalIndexes,
        /// <summary>
        ///
        /// </summary>
        SetTotalPagesIndexed,
        /// <summary>
        ///
        /// </summary>
        SpreadsheetRegionsExtracted,
        /// <summary>
        ///
        /// </summary>
        StoredFileCount,
        /// <summary>
        ///
        /// </summary>
        StoredFileMb,
        /// <summary>
        ///
        /// </summary>
        SynthDataAnchorTemplates,
        /// <summary>
        ///
        /// </summary>
        SynthDataDesignVariants,
        /// <summary>
        ///
        /// </summary>
        SynthDataPagesGenerated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UsageMetricEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UsageMetricEventType value)
        {
            return value switch
            {
                UsageMetricEventType.AudioSecondsParsed => "audio_seconds_parsed",
                UsageMetricEventType.ChartParsingAgentic => "chart_parsing_agentic",
                UsageMetricEventType.ChartParsingEfficient => "chart_parsing_efficient",
                UsageMetricEventType.ChartParsingPlus => "chart_parsing_plus",
                UsageMetricEventType.ChatMessageSent => "chat_message_sent",
                UsageMetricEventType.ConfidenceScoreHigh => "confidence_score_high",
                UsageMetricEventType.CustomPromptPages => "custom_prompt_pages",
                UsageMetricEventType.DirectoryCountSnapshot => "directory_count_snapshot",
                UsageMetricEventType.DirectoryFileCountSnapshot => "directory_file_count_snapshot",
                UsageMetricEventType.DirectoryFilesExported => "directory_files_exported",
                UsageMetricEventType.DirectoryFilesIngested => "directory_files_ingested",
                UsageMetricEventType.DirectoryPagesExported => "directory_pages_exported",
                UsageMetricEventType.ExtractionEffortMaxCredits => "extraction_effort_max_credits",
                UsageMetricEventType.ExtractionNumPages => "extraction_num_pages",
                UsageMetricEventType.ExtractionNumPagesParsed => "extraction_num_pages_parsed",
                UsageMetricEventType.FormParsingPages => "form_parsing_pages",
                UsageMetricEventType.ImageClassified => "image_classified",
                UsageMetricEventType.IndexRetrieveQuery => "index_retrieve_query",
                UsageMetricEventType.LayoutAwareChartExtraction => "layout_aware_chart_extraction",
                UsageMetricEventType.LayoutAwareParsing => "layout_aware_parsing",
                UsageMetricEventType.LayoutExtracted => "layout_extracted",
                UsageMetricEventType.PagesClassified => "pages_classified",
                UsageMetricEventType.PagesEmbedded => "pages_embedded",
                UsageMetricEventType.PagesIndexed => "pages_indexed",
                UsageMetricEventType.PagesParsed => "pages_parsed",
                UsageMetricEventType.PagesSplit => "pages_split",
                UsageMetricEventType.PagesVerified => "pages_verified",
                UsageMetricEventType.PreciseBboxExtraction => "precise_bbox_extraction",
                UsageMetricEventType.SetTotalIndexes => "set_total_indexes",
                UsageMetricEventType.SetTotalPagesIndexed => "set_total_pages_indexed",
                UsageMetricEventType.SpreadsheetRegionsExtracted => "spreadsheet_regions_extracted",
                UsageMetricEventType.StoredFileCount => "stored_file_count",
                UsageMetricEventType.StoredFileMb => "stored_file_mb",
                UsageMetricEventType.SynthDataAnchorTemplates => "synth_data_anchor_templates",
                UsageMetricEventType.SynthDataDesignVariants => "synth_data_design_variants",
                UsageMetricEventType.SynthDataPagesGenerated => "synth_data_pages_generated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UsageMetricEventType? ToEnum(string value)
        {
            return value switch
            {
                "audio_seconds_parsed" => UsageMetricEventType.AudioSecondsParsed,
                "chart_parsing_agentic" => UsageMetricEventType.ChartParsingAgentic,
                "chart_parsing_efficient" => UsageMetricEventType.ChartParsingEfficient,
                "chart_parsing_plus" => UsageMetricEventType.ChartParsingPlus,
                "chat_message_sent" => UsageMetricEventType.ChatMessageSent,
                "confidence_score_high" => UsageMetricEventType.ConfidenceScoreHigh,
                "custom_prompt_pages" => UsageMetricEventType.CustomPromptPages,
                "directory_count_snapshot" => UsageMetricEventType.DirectoryCountSnapshot,
                "directory_file_count_snapshot" => UsageMetricEventType.DirectoryFileCountSnapshot,
                "directory_files_exported" => UsageMetricEventType.DirectoryFilesExported,
                "directory_files_ingested" => UsageMetricEventType.DirectoryFilesIngested,
                "directory_pages_exported" => UsageMetricEventType.DirectoryPagesExported,
                "extraction_effort_max_credits" => UsageMetricEventType.ExtractionEffortMaxCredits,
                "extraction_num_pages" => UsageMetricEventType.ExtractionNumPages,
                "extraction_num_pages_parsed" => UsageMetricEventType.ExtractionNumPagesParsed,
                "form_parsing_pages" => UsageMetricEventType.FormParsingPages,
                "image_classified" => UsageMetricEventType.ImageClassified,
                "index_retrieve_query" => UsageMetricEventType.IndexRetrieveQuery,
                "layout_aware_chart_extraction" => UsageMetricEventType.LayoutAwareChartExtraction,
                "layout_aware_parsing" => UsageMetricEventType.LayoutAwareParsing,
                "layout_extracted" => UsageMetricEventType.LayoutExtracted,
                "pages_classified" => UsageMetricEventType.PagesClassified,
                "pages_embedded" => UsageMetricEventType.PagesEmbedded,
                "pages_indexed" => UsageMetricEventType.PagesIndexed,
                "pages_parsed" => UsageMetricEventType.PagesParsed,
                "pages_split" => UsageMetricEventType.PagesSplit,
                "pages_verified" => UsageMetricEventType.PagesVerified,
                "precise_bbox_extraction" => UsageMetricEventType.PreciseBboxExtraction,
                "set_total_indexes" => UsageMetricEventType.SetTotalIndexes,
                "set_total_pages_indexed" => UsageMetricEventType.SetTotalPagesIndexed,
                "spreadsheet_regions_extracted" => UsageMetricEventType.SpreadsheetRegionsExtracted,
                "stored_file_count" => UsageMetricEventType.StoredFileCount,
                "stored_file_mb" => UsageMetricEventType.StoredFileMb,
                "synth_data_anchor_templates" => UsageMetricEventType.SynthDataAnchorTemplates,
                "synth_data_design_variants" => UsageMetricEventType.SynthDataDesignVariants,
                "synth_data_pages_generated" => UsageMetricEventType.SynthDataPagesGenerated,
                _ => null,
            };
        }
    }
}