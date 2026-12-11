using MessagePack;
using PharmacyMS.Domain.Users.Enums;

namespace PharmacyMS.Application.Features.Users.Common
{
    [MessagePackObject]
    public sealed record UserResponse(
        [property: Key(0)] int Id,
        [property: Key(1)] string FullName,
        [property: Key(2)] string? UserName,
        [property: Key(3)] string? Email,
        [property: Key(4)] string? PhoneNumber,
        [property: Key(5)] GenderEnum Gender,
        [property: Key(6)] DateOnly? DateOfBirth,
        [property: Key(7)] DateOnly HireDate,
        [property: Key(8)] string? ProfileImageUrl,
        [property: Key(9)] int UserTypeId,
        [property: Key(10)] string UserTypeName,
        [property: Key(11)] int BranchId,
        [property: Key(12)] string BranchName,
        [property: Key(13)] bool IsActive
    );
}
