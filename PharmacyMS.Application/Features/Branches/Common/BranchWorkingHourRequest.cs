namespace PharmacyMS.Application.Features.Branches.Common
{
    public sealed record BranchWorkingHourRequest(
        DayOfWeek DayOfWeek,
        bool IsClosed,
        bool Open24Hours,
        TimeOnly? OpeningTime,
        TimeOnly? ClosingTime
    );
}
