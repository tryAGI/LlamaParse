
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
        x20261112,
        /// <summary>
        ///
        /// </summary>
        x20261122,
        /// <summary>
        ///
        /// </summary>
        x20261124,
        /// <summary>
        ///
        /// </summary>
        x20261127,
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
                ParseV2ParametersVersion.x20261112 => "2026-11-12",
                ParseV2ParametersVersion.x20261122 => "2026-11-22",
                ParseV2ParametersVersion.x20261124 => "2026-11-24",
                ParseV2ParametersVersion.x20261127 => "2026-11-27",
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
                "2026-11-12" => ParseV2ParametersVersion.x20261112,
                "2026-11-22" => ParseV2ParametersVersion.x20261122,
                "2026-11-24" => ParseV2ParametersVersion.x20261124,
                "2026-11-27" => ParseV2ParametersVersion.x20261127,
                "latest" => ParseV2ParametersVersion.Latest,
                _ => null,
            };
        }
    }
}