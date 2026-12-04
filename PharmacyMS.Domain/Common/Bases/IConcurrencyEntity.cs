namespace PharmacyMS.Domain.Common.Bases
{
    public interface IConcurrencyEntity
    {
        byte[]? RowVersion { get; set; }
    }
}