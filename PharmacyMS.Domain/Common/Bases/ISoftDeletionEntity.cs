namespace PharmacyMS.Domain.Common.Bases
{
    public interface ISoftDeletionEntity
    {
        public DateTimeOffset? SoftDeletedOn { get; set; }
        public string? SoftDeletedBy { get; set; }
    }
}