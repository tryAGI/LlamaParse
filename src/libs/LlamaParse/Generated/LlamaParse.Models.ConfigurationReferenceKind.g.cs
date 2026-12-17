
#nullable enable

namespace LlamaParse
{
    /// <summary>
    /// A directory sync, an in-progress batch, or another saved configuration.
    /// </summary>
    public enum ConfigurationReferenceKind
    {
        /// <summary>
        ///
        /// </summary>
        Batch,
        /// <summary>
        ///
        /// </summary>
        Configuration,
        /// <summary>
        ///
        /// </summary>
        SyncConfig,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ConfigurationReferenceKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ConfigurationReferenceKind value)
        {
            return value switch
            {
                ConfigurationReferenceKind.Batch => "batch",
                ConfigurationReferenceKind.Configuration => "configuration",
                ConfigurationReferenceKind.SyncConfig => "sync_config",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ConfigurationReferenceKind? ToEnum(string value)
        {
            return value switch
            {
                "batch" => ConfigurationReferenceKind.Batch,
                "configuration" => ConfigurationReferenceKind.Configuration,
                "sync_config" => ConfigurationReferenceKind.SyncConfig,
                _ => null,
            };
        }
    }
}