namespace PharmacyMS.Domain.Common.Bases
{
    public interface IActivationEntity
    {
        public DateTimeOffset? ActivationOn { get; set; }
        public string? ActivationBy { get; set; }
    }
}