using PharmacyMS.Domain.Common.Attributes;
using System.ComponentModel;

namespace PharmacyMS.Domain.Common.Enums
{
    public enum ErrorTypeEnum
    {

        [ErrorCode(400)]
        [Description("A general client-side error.")]
        Failure = 0,

        [ErrorCode(400)]
        [Description("The request data failed validation.")]
        Validation = 1,

        [ErrorCode(401)]
        [Description("Authentication is required or has failed.")]
        Unauthorized = 2,

        [ErrorCode(403)]
        [Description("The user does not have permission to perform this action.")]
        Forbidden = 3,

        [ErrorCode(404)]
        [Description("The requested resource was not found.")]
        NotFound = 4,

        [ErrorCode(409)]
        [Description("The request conflicts with the current state of the resource.")]
        Conflict = 5,

        [ErrorCode(422)]
        [Description("The request is well-formed but violates a business rule.")]
        BusinessRule = 6,

        [ErrorCode(429)]
        [Description("Too many requests. Try again later.")]
        TooManyRequests = 7,

        [ErrorCode(500)]
        [Description("An unexpected server error occurred.")]
        Unexpected = 8,

        [ErrorCode(503)]
        [Description("The service is temporarily unavailable.")]
        ServiceUnavailable = 9,

        [ErrorCode(204)]
        [Description("The request succeeded but there is no content to return.")]
        NoContent = 10
    }
}
