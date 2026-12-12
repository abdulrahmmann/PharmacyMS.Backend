using PharmacyMS.Application.Features.Branches.Common;
using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Features.Branches.Commands.CreateBranch
{
    public sealed record CreateBranchRequest(
        string Code,
        string Name,
        string? Description,
        string LicenseNumber,
        Address Address,
        ContactInfo ContactInfo,
        IReadOnlyList<BranchWorkingHourRequest> WorkingHours
    );
}
