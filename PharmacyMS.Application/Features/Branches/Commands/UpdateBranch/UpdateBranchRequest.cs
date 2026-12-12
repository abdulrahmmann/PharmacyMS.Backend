using PharmacyMS.Application.Features.Branches.Commands.CreateBranch;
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
        IReadOnlyList<CreateBranchWorkingHourRequest> WorkingHours,
        byte[] RowVersion
    );
}
