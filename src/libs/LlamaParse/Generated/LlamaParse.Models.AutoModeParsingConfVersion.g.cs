
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum AutoModeParsingConfVersion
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
    public static class AutoModeParsingConfVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AutoModeParsingConfVersion value)
        {
            return value switch
            {
                AutoModeParsingConfVersion.x20261130 => "2026-11-30",
                AutoModeParsingConfVersion.x20261207 => "2026-12-07",
                AutoModeParsingConfVersion.x20261212 => "2026-12-12",
                AutoModeParsingConfVersion.Latest => "latest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AutoModeParsingConfVersion? ToEnum(string value)
        {
            return value switch
            {
                "2026-11-30" => AutoModeParsingConfVersion.x20261130,
                "2026-12-07" => AutoModeParsingConfVersion.x20261207,
                "2026-12-12" => AutoModeParsingConfVersion.x20261212,
                "latest" => AutoModeParsingConfVersion.Latest,
                _ => null,
            };
        }
    }
}