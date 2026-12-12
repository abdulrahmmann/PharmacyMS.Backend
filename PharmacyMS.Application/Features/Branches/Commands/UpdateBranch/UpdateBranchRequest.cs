using PharmacyMS.Application.Features.Branches.Common;
using PharmacyMS.Domain.Common.ValueObjects;

namespace PharmacyMS.Application.Features.Branches.Commands.UpdateBranch
{
    public sealed record UpdateBranchRequest(
        string Code,
        string Name,
        string? Description,
        string LicenseNumber,
        Address Address,
        ContactInfo ContactInfo,
        IReadOnlyList<BranchWorkingHourRequest> WorkingHours,
        byte[] RowVersion
    );
}
