
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum ParseV2ParametersVersion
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
    public static class ParseV2ParametersVersionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ParseV2ParametersVersion value)
        {
            return value switch
            {
                ParseV2ParametersVersion.x20261130 => "2026-11-30",
                ParseV2ParametersVersion.x20261207 => "2026-12-07",
                ParseV2ParametersVersion.x20261212 => "2026-12-12",
                ParseV2ParametersVersion.Latest => "latest",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ParseV2ParametersVersion? ToEnum(string value)
        {
            return value switch
            {
                "2026-11-30" => ParseV2ParametersVersion.x20261130,
                "2026-12-07" => ParseV2ParametersVersion.x20261207,
                "2026-12-12" => ParseV2ParametersVersion.x20261212,
                "latest" => ParseV2ParametersVersion.Latest,
                _ => null,
            };
        }
    }
}