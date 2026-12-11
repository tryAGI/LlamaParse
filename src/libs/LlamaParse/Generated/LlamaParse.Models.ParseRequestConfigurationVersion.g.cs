
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum ParseRequestConfigurationVersion
    {
        /// <summary>
        ///
        /// </summary>
        x20261130,
        /// <summary>
        ///
        /// </summary>
        x20261207,
        /// <summary>
        ///
        /// </summary>
        x20261212,
        /// <summary>
        ///
        /// </summary>
        Latest,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ParseRequestConfigurationVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ParseRequestConfigurationVersion value)
        {
            return value switch
            {
                ParseRequestConfigurationVersion.x20261130 => "2026-11-30",
                ParseRequestConfigurationVersion.x20261207 => "2026-12-07",
                ParseRequestConfigurationVersion.x20261212 => "2026-12-12",
                ParseRequestConfigurationVersion.Latest => "latest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ParseRequestConfigurationVersion? ToEnum(string value)
        {
            return value switch
            {
                "2026-11-30" => ParseRequestConfigurationVersion.x20261130,
                "2026-12-07" => ParseRequestConfigurationVersion.x20261207,
                "2026-12-12" => ParseRequestConfigurationVersion.x20261212,
                "latest" => ParseRequestConfigurationVersion.Latest,
                _ => null,
            };
        }
    }
}