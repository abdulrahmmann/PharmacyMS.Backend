using PharmacyMS.Domain.Common.Enums;
using PharmacyMS.Domain.Common.Extensions;

namespace PharmacyMS.Domain.Common.Results
{
    public readonly record struct Error(string Code, string Message, ErrorTypeEnum Type)
    {
        public static readonly Error None = new(string.Empty, string.Empty, ErrorTypeEnum.Failure);

        public static Error Failure(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.Failure.GetEnumDescription(), ErrorTypeEnum.Failure);

        public static Error Validation(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.Validation.GetEnumDescription(), ErrorTypeEnum.Validation);

        public static Error Unauthorized(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.Unauthorized.GetEnumDescription(), ErrorTypeEnum.Unauthorized);

        public static Error Forbidden(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.Forbidden.GetEnumDescription(), ErrorTypeEnum.Forbidden);

        public static Error NotFound(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.NotFound.GetEnumDescription(), ErrorTypeEnum.NotFound);

        public static Error Conflict(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.Conflict.GetEnumDescription(), ErrorTypeEnum.Conflict);

        public static Error BusinessRule(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.BusinessRule.GetEnumDescription(), ErrorTypeEnum.BusinessRule);

        public static Error TooManyRequests(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.TooManyRequests.GetEnumDescription(), ErrorTypeEnum.TooManyRequests);

        public static Error Unexpected(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.Unexpected.GetEnumDescription(), ErrorTypeEnum.Unexpected);

        public static Error ServiceUnavailable(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.ServiceUnavailable.GetEnumDescription(), ErrorTypeEnum.ServiceUnavailable);

        public static Error NoContent(string code, string? message = null) =>
            new(code, message ?? ErrorTypeEnum.NoContent.GetEnumDescription(), ErrorTypeEnum.NoContent);
    }
}