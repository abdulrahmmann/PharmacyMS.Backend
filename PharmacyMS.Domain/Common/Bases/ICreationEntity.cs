namespace PharmacyMS.Domain.Common.Bases
{
    public interface ICreationEntity
    {
        public DateTimeOffset? CreatedOn { get; set; }
        public string? CreatedBy { get; set; }
    }
}