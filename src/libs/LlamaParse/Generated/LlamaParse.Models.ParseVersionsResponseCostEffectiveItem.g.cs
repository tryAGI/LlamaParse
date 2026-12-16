
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum ParseVersionsResponseCostEffectiveItem
    {
        /// <summary>
        ///
        /// </summary>
        x20260325,
        /// <summary>
        ///
        /// </summary>
        x20260327,
        /// <summary>
        ///
        /// </summary>
        x20260331,
        /// <summary>
        ///
        /// </summary>
        x20260409,
        /// <summary>
        ///
        /// </summary>
        x20260528,
        /// <summary>
        ///
        /// </summary>
        x20260605,
        /// <summary>
        ///
        /// </summary>
        x20260608,
        /// <summary>
        ///
        /// </summary>
        x20260611,
        /// <summary>
        ///
        /// </summary>
        x20260617,
        /// <summary>
        ///
        /// </summary>
        x20260618,
        /// <summary>
        ///
        /// </summary>
        x20260626,
        /// <summary>
        ///
        /// </summary>
        x20260723,
        /// <summary>
        ///
        /// </summary>
        x20260808,
        /// <summary>
        ///
        /// </summary>
        x20260811,
        /// <summary>
        ///
        /// </summary>
        x20260819,
        /// <summary>
        ///
        /// </summary>
        x20260928,
        /// <summary>
        ///
        /// </summary>
        x20261030,
        /// <summary>
        ///
        /// </summary>
        x20261105,
        /// <summary>
        ///
        /// </summary>
        x20261109,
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
        x20261130,
        /// <summary>
        ///
        /// </summary>
        x20261201,
        /// <summary>
        ///
        /// </summary>
        x20261207,
        /// <summary>
        ///
        /// </summary>
        x20261210,
        /// <summary>
        ///
        /// </summary>
        x20261215,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ParseVersionsResponseCostEffectiveItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ParseVersionsResponseCostEffectiveItem value)
        {
            return value switch
            {
                ParseVersionsResponseCostEffectiveItem.x20260325 => "2026-03-25",
                ParseVersionsResponseCostEffectiveItem.x20260327 => "2026-03-27",
                ParseVersionsResponseCostEffectiveItem.x20260331 => "2026-03-31",
                ParseVersionsResponseCostEffectiveItem.x20260409 => "2026-04-09",
                ParseVersionsResponseCostEffectiveItem.x20260528 => "2026-05-28",
                ParseVersionsResponseCostEffectiveItem.x20260605 => "2026-06-05",
                ParseVersionsResponseCostEffectiveItem.x20260608 => "2026-06-08",
                ParseVersionsResponseCostEffectiveItem.x20260611 => "2026-06-11",
                ParseVersionsResponseCostEffectiveItem.x20260617 => "2026-06-17",
                ParseVersionsResponseCostEffectiveItem.x20260618 => "2026-06-18",
                ParseVersionsResponseCostEffectiveItem.x20260626 => "2026-06-26",
                ParseVersionsResponseCostEffectiveItem.x20260723 => "2026-07-23",
                ParseVersionsResponseCostEffectiveItem.x20260808 => "2026-08-08",
                ParseVersionsResponseCostEffectiveItem.x20260811 => "2026-08-11",
                ParseVersionsResponseCostEffectiveItem.x20260819 => "2026-08-19",
                ParseVersionsResponseCostEffectiveItem.x20260928 => "2026-09-28",
                ParseVersionsResponseCostEffectiveItem.x20261030 => "2026-10-30",
                ParseVersionsResponseCostEffectiveItem.x20261105 => "2026-11-05",
                ParseVersionsResponseCostEffectiveItem.x20261109 => "2026-11-09",
                ParseVersionsResponseCostEffectiveItem.x20261122 => "2026-11-22",
                ParseVersionsResponseCostEffectiveItem.x20261124 => "2026-11-24",
                ParseVersionsResponseCostEffectiveItem.x20261130 => "2026-11-30",
                ParseVersionsResponseCostEffectiveItem.x20261201 => "2026-12-01",
                ParseVersionsResponseCostEffectiveItem.x20261207 => "2026-12-07",
                ParseVersionsResponseCostEffectiveItem.x20261210 => "2026-12-10",
                ParseVersionsResponseCostEffectiveItem.x20261215 => "2026-12-15",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ParseVersionsResponseCostEffectiveItem? ToEnum(string value)
        {
            return value switch
            {
                "2026-03-25" => ParseVersionsResponseCostEffectiveItem.x20260325,
                "2026-03-27" => ParseVersionsResponseCostEffectiveItem.x20260327,
                "2026-03-31" => ParseVersionsResponseCostEffectiveItem.x20260331,
                "2026-04-09" => ParseVersionsResponseCostEffectiveItem.x20260409,
                "2026-05-28" => ParseVersionsResponseCostEffectiveItem.x20260528,
                "2026-06-05" => ParseVersionsResponseCostEffectiveItem.x20260605,
                "2026-06-08" => ParseVersionsResponseCostEffectiveItem.x20260608,
                "2026-06-11" => ParseVersionsResponseCostEffectiveItem.x20260611,
                "2026-06-17" => ParseVersionsResponseCostEffectiveItem.x20260617,
                "2026-06-18" => ParseVersionsResponseCostEffectiveItem.x20260618,
                "2026-06-26" => ParseVersionsResponseCostEffectiveItem.x20260626,
                "2026-07-23" => ParseVersionsResponseCostEffectiveItem.x20260723,
                "2026-08-08" => ParseVersionsResponseCostEffectiveItem.x20260808,
                "2026-08-11" => ParseVersionsResponseCostEffectiveItem.x20260811,
                "2026-08-19" => ParseVersionsResponseCostEffectiveItem.x20260819,
                "2026-09-28" => ParseVersionsResponseCostEffectiveItem.x20260928,
                "2026-10-30" => ParseVersionsResponseCostEffectiveItem.x20261030,
                "2026-11-05" => ParseVersionsResponseCostEffectiveItem.x20261105,
                "2026-11-09" => ParseVersionsResponseCostEffectiveItem.x20261109,
                "2026-11-22" => ParseVersionsResponseCostEffectiveItem.x20261122,
                "2026-11-24" => ParseVersionsResponseCostEffectiveItem.x20261124,
                "2026-11-30" => ParseVersionsResponseCostEffectiveItem.x20261130,
                "2026-12-01" => ParseVersionsResponseCostEffectiveItem.x20261201,
                "2026-12-07" => ParseVersionsResponseCostEffectiveItem.x20261207,
                "2026-12-10" => ParseVersionsResponseCostEffectiveItem.x20261210,
                "2026-12-15" => ParseVersionsResponseCostEffectiveItem.x20261215,
                _ => null,
            };
        }
    }
}