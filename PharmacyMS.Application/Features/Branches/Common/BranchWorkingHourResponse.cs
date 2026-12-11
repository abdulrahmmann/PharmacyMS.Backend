using MessagePack;

namespace PharmacyMS.Application.Features.Branches.Common
{
    [MessagePackObject]
    public sealed record BranchWorkingHourResponse(
        [property: Key(0)] DayOfWeek DayOfWeek,
        [property: Key(1)] bool IsClosed,
        [property: Key(2)] bool Open24Hours,
        [property: Key(3)] TimeOnly? OpeningTime,
        [property: Key(4)] TimeOnly? ClosingTime
    );
}
