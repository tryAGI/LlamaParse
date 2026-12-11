
#nullable enable

namespace LlamaParse
{
    /// <summary>
    ///
    /// </summary>
    public enum ParseJobResponseErrorCode
    {
        /// <summary>
        ///
        /// </summary>
        AutoModeAndCostOptimizerConflict,
        /// <summary>
        ///
        /// </summary>
        ContentPolicyRefusal,
        /// <summary>
        ///
        /// </summary>
        DocumentConversionError,
        /// <summary>
        ///
        /// </summary>
        DocumentConversionTimeout,
        /// <summary>
        ///
        /// </summary>
        DocumentTooLarge,
        /// <summary>
        ///
        /// </summary>
        FileIsCorrupt,
        /// <summary>
        ///
        /// </summary>
        FileIsEmpty,
        /// <summary>
        ///
        /// </summary>
        InputFileNotFound,
        /// <summary>
        ///
        /// </summary>
        InternalError,
        /// <summary>
        ///
        /// </summary>
        InvalidPageRange,
        /// <summary>
        ///
        /// </summary>
        InvalidTierVersionCombination,
        /// <summary>
        ///
        /// </summary>
        JobExpire,
        /// <summary>
        ///
        /// </summary>
        NoDataFoundInFile,
        /// <summary>
        ///
        /// </summary>
        OfficeFileIsBroken,
        /// <summary>
        ///
        /// </summary>
        PageFailureToleranceExceeded,
        /// <summary>
        ///
        /// </summary>
        PdfIsBroken,
        /// <summary>
        ///
        /// </summary>
        PdfIsProtected,
        /// <summary>
        ///
        /// </summary>
        ProcessingSizeLimitExceeded,
        /// <summary>
        ///
        /// </summary>
        SpreadsheetProcessingError,
        /// <summary>
        ///
        /// </summary>
        Timeout,
        /// <summary>
        ///
        /// </summary>
        UnsupportedFileType,
        /// <summary>
        ///
        /// </summary>
        UnsupportedImageFormat,
        /// <summary>
        ///
        /// </summary>
        UrlAccessForbidden,
        /// <summary>
        ///
        /// </summary>
        UrlBadRequest,
        /// <summary>
        ///
        /// </summary>
        UrlClientError,
        /// <summary>
        ///
        /// </summary>
        UrlConnectionError,
        /// <summary>
        ///
        /// </summary>
        UrlDnsError,
        /// <summary>
        ///
        /// </summary>
        UrlFetchTimeout,
        /// <summary>
        ///
        /// </summary>
        UrlGone,
        /// <summary>
        ///
        /// </summary>
        UrlNotFound,
        /// <summary>
        ///
        /// </summary>
        UrlRateLimited,
        /// <summary>
        ///
        /// </summary>
        UrlRequiresAuth,
        /// <summary>
        ///
        /// </summary>
        UrlServerError,
        /// <summary>
        ///
        /// </summary>
        UrlTlsError,
        /// <summary>
        ///
        /// </summary>
        WorkerCrash,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ParseJobResponseErrorCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ParseJobResponseErrorCode value)
        {
            return value switch
            {
                ParseJobResponseErrorCode.AutoModeAndCostOptimizerConflict => "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT",
                ParseJobResponseErrorCode.ContentPolicyRefusal => "CONTENT_POLICY_REFUSAL",
                ParseJobResponseErrorCode.DocumentConversionError => "DOCUMENT_CONVERSION_ERROR",
                ParseJobResponseErrorCode.DocumentConversionTimeout => "DOCUMENT_CONVERSION_TIMEOUT",
                ParseJobResponseErrorCode.DocumentTooLarge => "DOCUMENT_TOO_LARGE",
                ParseJobResponseErrorCode.FileIsCorrupt => "FILE_IS_CORRUPT",
                ParseJobResponseErrorCode.FileIsEmpty => "FILE_IS_EMPTY",
                ParseJobResponseErrorCode.InputFileNotFound => "INPUT_FILE_NOT_FOUND",
                ParseJobResponseErrorCode.InternalError => "INTERNAL_ERROR",
                ParseJobResponseErrorCode.InvalidPageRange => "INVALID_PAGE_RANGE",
                ParseJobResponseErrorCode.InvalidTierVersionCombination => "INVALID_TIER_VERSION_COMBINATION",
                ParseJobResponseErrorCode.JobExpire => "JOB_EXPIRE",
                ParseJobResponseErrorCode.NoDataFoundInFile => "NO_DATA_FOUND_IN_FILE",
                ParseJobResponseErrorCode.OfficeFileIsBroken => "OFFICE_FILE_IS_BROKEN",
                ParseJobResponseErrorCode.PageFailureToleranceExceeded => "PAGE_FAILURE_TOLERANCE_EXCEEDED",
                ParseJobResponseErrorCode.PdfIsBroken => "PDF_IS_BROKEN",
                ParseJobResponseErrorCode.PdfIsProtected => "PDF_IS_PROTECTED",
                ParseJobResponseErrorCode.ProcessingSizeLimitExceeded => "PROCESSING_SIZE_LIMIT_EXCEEDED",
                ParseJobResponseErrorCode.SpreadsheetProcessingError => "SPREADSHEET_PROCESSING_ERROR",
                ParseJobResponseErrorCode.Timeout => "TIMEOUT",
                ParseJobResponseErrorCode.UnsupportedFileType => "UNSUPPORTED_FILE_TYPE",
                ParseJobResponseErrorCode.UnsupportedImageFormat => "UNSUPPORTED_IMAGE_FORMAT",
                ParseJobResponseErrorCode.UrlAccessForbidden => "URL_ACCESS_FORBIDDEN",
                ParseJobResponseErrorCode.UrlBadRequest => "URL_BAD_REQUEST",
                ParseJobResponseErrorCode.UrlClientError => "URL_CLIENT_ERROR",
                ParseJobResponseErrorCode.UrlConnectionError => "URL_CONNECTION_ERROR",
                ParseJobResponseErrorCode.UrlDnsError => "URL_DNS_ERROR",
                ParseJobResponseErrorCode.UrlFetchTimeout => "URL_FETCH_TIMEOUT",
                ParseJobResponseErrorCode.UrlGone => "URL_GONE",
                ParseJobResponseErrorCode.UrlNotFound => "URL_NOT_FOUND",
                ParseJobResponseErrorCode.UrlRateLimited => "URL_RATE_LIMITED",
                ParseJobResponseErrorCode.UrlRequiresAuth => "URL_REQUIRES_AUTH",
                ParseJobResponseErrorCode.UrlServerError => "URL_SERVER_ERROR",
                ParseJobResponseErrorCode.UrlTlsError => "URL_TLS_ERROR",
                ParseJobResponseErrorCode.WorkerCrash => "WORKER_CRASH",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ParseJobResponseErrorCode? ToEnum(string value)
        {
            return value switch
            {
                "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT" => ParseJobResponseErrorCode.AutoModeAndCostOptimizerConflict,
                "CONTENT_POLICY_REFUSAL" => ParseJobResponseErrorCode.ContentPolicyRefusal,
                "DOCUMENT_CONVERSION_ERROR" => ParseJobResponseErrorCode.DocumentConversionError,
                "DOCUMENT_CONVERSION_TIMEOUT" => ParseJobResponseErrorCode.DocumentConversionTimeout,
                "DOCUMENT_TOO_LARGE" => ParseJobResponseErrorCode.DocumentTooLarge,
                "FILE_IS_CORRUPT" => ParseJobResponseErrorCode.FileIsCorrupt,
                "FILE_IS_EMPTY" => ParseJobResponseErrorCode.FileIsEmpty,
                "INPUT_FILE_NOT_FOUND" => ParseJobResponseErrorCode.InputFileNotFound,
                "INTERNAL_ERROR" => ParseJobResponseErrorCode.InternalError,
                "INVALID_PAGE_RANGE" => ParseJobResponseErrorCode.InvalidPageRange,
                "INVALID_TIER_VERSION_COMBINATION" => ParseJobResponseErrorCode.InvalidTierVersionCombination,
                "JOB_EXPIRE" => ParseJobResponseErrorCode.JobExpire,
                "NO_DATA_FOUND_IN_FILE" => ParseJobResponseErrorCode.NoDataFoundInFile,
                "OFFICE_FILE_IS_BROKEN" => ParseJobResponseErrorCode.OfficeFileIsBroken,
                "PAGE_FAILURE_TOLERANCE_EXCEEDED" => ParseJobResponseErrorCode.PageFailureToleranceExceeded,
                "PDF_IS_BROKEN" => ParseJobResponseErrorCode.PdfIsBroken,
                "PDF_IS_PROTECTED" => ParseJobResponseErrorCode.PdfIsProtected,
                "PROCESSING_SIZE_LIMIT_EXCEEDED" => ParseJobResponseErrorCode.ProcessingSizeLimitExceeded,
                "SPREADSHEET_PROCESSING_ERROR" => ParseJobResponseErrorCode.SpreadsheetProcessingError,
                "TIMEOUT" => ParseJobResponseErrorCode.Timeout,
                "UNSUPPORTED_FILE_TYPE" => ParseJobResponseErrorCode.UnsupportedFileType,
                "UNSUPPORTED_IMAGE_FORMAT" => ParseJobResponseErrorCode.UnsupportedImageFormat,
                "URL_ACCESS_FORBIDDEN" => ParseJobResponseErrorCode.UrlAccessForbidden,
                "URL_BAD_REQUEST" => ParseJobResponseErrorCode.UrlBadRequest,
                "URL_CLIENT_ERROR" => ParseJobResponseErrorCode.UrlClientError,
                "URL_CONNECTION_ERROR" => ParseJobResponseErrorCode.UrlConnectionError,
                "URL_DNS_ERROR" => ParseJobResponseErrorCode.UrlDnsError,
                "URL_FETCH_TIMEOUT" => ParseJobResponseErrorCode.UrlFetchTimeout,
                "URL_GONE" => ParseJobResponseErrorCode.UrlGone,
                "URL_NOT_FOUND" => ParseJobResponseErrorCode.UrlNotFound,
                "URL_RATE_LIMITED" => ParseJobResponseErrorCode.UrlRateLimited,
                "URL_REQUIRES_AUTH" => ParseJobResponseErrorCode.UrlRequiresAuth,
                "URL_SERVER_ERROR" => ParseJobResponseErrorCode.UrlServerError,
                "URL_TLS_ERROR" => ParseJobResponseErrorCode.UrlTlsError,
                "WORKER_CRASH" => ParseJobResponseErrorCode.WorkerCrash,
                _ => null,
            };
        }
    }
}