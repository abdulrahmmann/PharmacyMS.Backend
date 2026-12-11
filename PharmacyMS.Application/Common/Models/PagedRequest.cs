namespace PharmacyMS.Application.Common.Models
{
    public record PagedRequest
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchKeyword { get; init; }
        public bool? IsActive { get; init; }
    }
}
