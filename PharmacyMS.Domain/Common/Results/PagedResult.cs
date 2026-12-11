namespace PharmacyMS.Domain.Common.Results
{
    public sealed class PagedResult<T>
    {
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InActiveCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => PageSize <= 0 ? 0 : (TotalCount + PageSize - 1) / PageSize;
        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;
        public IReadOnlyList<T> Data { get; set; } = [];
    }
}