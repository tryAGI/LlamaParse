
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// Metadata for a single extracted image.
    /// </summary>
    public sealed partial class ImageMetadata
    {
        /// <summary>
        /// Index of the image in the extraction order
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Index { get; set; }

        /// <summary>
        /// Image filename (e.g., 'image_0.png')
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Filename { get; set; }

        /// <summary>
        /// MIME type of the image
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content_type")]
        public string? ContentType { get; set; }

        /// <summary>
        /// Deprecated: always returns None. Will be removed in a future release.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("size_bytes")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public long? SizeBytes { get; set; }

        /// <summary>
        /// Presigned URL to download the image
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("presigned_url")]
        public string? PresignedUrl { get; set; }

        /// <summary>
        /// Image category: 'screenshot' (full page), 'embedded' (images in document), or 'layout' (cropped from layout detection)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("category")]
        public global::LlamaParse.ImageMetadataCategory? Category { get; set; }

        /// <summary>
        /// Bounding box of the image on its page
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bbox")]
        public global::LlamaParse.ImageMetadataBBox? Bbox { get; set; }

        /// <summary>
        /// Layout class of the region a layout image was cut from: 'chart', 'table', 'image' or 'seal'. Null for other images.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Figure classes of the region a layout image was cut from, e.g. ['line_chart'] or ['logo']; empty when the region has no figure classification. Null for other images.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sublabels")]
        public global::System.Collections.Generic.IList<string>? Sublabels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageMetadata" /> class.
        /// </summary>
        /// <param name="index">
        /// Index of the image in the extraction order
        /// </param>
        /// <param name="filename">
        /// Image filename (e.g., 'image_0.png')
        /// </param>
        /// <param name="contentType">
        /// MIME type of the image
        /// </param>
        /// <param name="presignedUrl">
        /// Presigned URL to download the image
        /// </param>
        /// <param name="category">
        /// Image category: 'screenshot' (full page), 'embedded' (images in document), or 'layout' (cropped from layout detection)
        /// </param>
        /// <param name="bbox">
        /// Bounding box of the image on its page
        /// </param>
        /// <param name="label">
        /// Layout class of the region a layout image was cut from: 'chart', 'table', 'image' or 'seal'. Null for other images.
        /// </param>
        /// <param name="sublabels">
        /// Figure classes of the region a layout image was cut from, e.g. ['line_chart'] or ['logo']; empty when the region has no figure classification. Null for other images.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageMetadata(
            int index,
            string filename,
            string? contentType,
            string? presignedUrl,
            global::LlamaParse.ImageMetadataCategory? category,
            global::LlamaParse.ImageMetadataBBox? bbox,
            string? label,
            global::System.Collections.Generic.IList<string>? sublabels)
        {
            this.Index = index;
            this.Filename = filename ?? throw new global::System.ArgumentNullException(nameof(filename));
            this.ContentType = contentType;
            this.PresignedUrl = presignedUrl;
            this.Category = category;
            this.Bbox = bbox;
            this.Label = label;
            this.Sublabels = sublabels;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageMetadata" /> class.
        /// </summary>
        public ImageMetadata()
        {
        }

    }
}