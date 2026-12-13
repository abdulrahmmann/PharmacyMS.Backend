namespace PharmacyMS.Application.Common.DTOs
{
    public sealed record AuditDto
    {
        public DateTimeOffset? CreatedOn { get; init; }
        public string? CreatedBy { get; init; }
        public DateTimeOffset? ModifiedOn { get; init; }
        public string? ModifiedBy { get; init; }
        public DateTimeOffset? ActivationOn { get; init; }
        public string? ActivationBy { get; init; }
    }
}