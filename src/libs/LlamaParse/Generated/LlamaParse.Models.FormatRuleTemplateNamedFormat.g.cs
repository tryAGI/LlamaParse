
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum FormatRuleTemplateNamedFormat
    {
        /// <summary>
        ///
        /// </summary>
        AbaRouting,
        /// <summary>
        ///
        /// </summary>
        CardNumber,
        /// <summary>
        ///
        /// </summary>
        EanUpc,
        /// <summary>
        ///
        /// </summary>
        Iban,
        /// <summary>
        ///
        /// </summary>
        Isin,
        /// <summary>
        ///
        /// </summary>
        SwiftBic,
        /// <summary>
        ///
        /// </summary>
        UsSsn,
        /// <summary>
        ///
        /// </summary>
        VatId,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FormatRuleTemplateNamedFormatExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FormatRuleTemplateNamedFormat value)
        {
            return value switch
            {
                FormatRuleTemplateNamedFormat.AbaRouting => "aba_routing",
                FormatRuleTemplateNamedFormat.CardNumber => "card_number",
                FormatRuleTemplateNamedFormat.EanUpc => "ean_upc",
                FormatRuleTemplateNamedFormat.Iban => "iban",
                FormatRuleTemplateNamedFormat.Isin => "isin",
                FormatRuleTemplateNamedFormat.SwiftBic => "swift_bic",
                FormatRuleTemplateNamedFormat.UsSsn => "us_ssn",
                FormatRuleTemplateNamedFormat.VatId => "vat_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FormatRuleTemplateNamedFormat? ToEnum(string value)
        {
            return value switch
            {
                "aba_routing" => FormatRuleTemplateNamedFormat.AbaRouting,
                "card_number" => FormatRuleTemplateNamedFormat.CardNumber,
                "ean_upc" => FormatRuleTemplateNamedFormat.EanUpc,
                "iban" => FormatRuleTemplateNamedFormat.Iban,
                "isin" => FormatRuleTemplateNamedFormat.Isin,
                "swift_bic" => FormatRuleTemplateNamedFormat.SwiftBic,
                "us_ssn" => FormatRuleTemplateNamedFormat.UsSsn,
                "vat_id" => FormatRuleTemplateNamedFormat.VatId,
                _ => null,
            };
        }
    }
}