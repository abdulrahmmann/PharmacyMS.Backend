using MessagePack;
using PharmacyMS.Domain.Branches.Enums;

namespace PharmacyMS.Application.Features.Branches.Common
{
    [MessagePackObject]
    public sealed record BranchLookupResponse(
        [property: Key(0)] int Id,
        [property: Key(1)] string Code,
        [property: Key(2)] string Name,
        [property: Key(3)] BranchStatus Status
    );
}
