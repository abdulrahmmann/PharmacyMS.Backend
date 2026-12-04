namespace PharmacyMS.Domain.Common.Bases
{
    public interface IModificationEntity
    {
        public DateTimeOffset? ModifiedOn { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
