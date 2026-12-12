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
        IReadOnlyList<CreateBranchWorkingHourRequest> WorkingHours
    );

    public sealed record CreateBranchWorkingHourRequest(
        DayOfWeek DayOfWeek,
        bool IsClosed,
        bool Open24Hours,
        TimeOnly? OpeningTime,
        TimeOnly? ClosingTime
    );
}
