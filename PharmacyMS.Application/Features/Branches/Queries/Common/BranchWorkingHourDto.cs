namespace PharmacyMS.Application.Features.Branches.Queries.Common
{
    public sealed record BranchWorkingHourDto(
        DayOfWeek DayOfWeek,
        bool IsClosed,
        bool Open24Hours,
        TimeOnly? OpeningTime,
        TimeOnly? ClosingTime
    );
}
