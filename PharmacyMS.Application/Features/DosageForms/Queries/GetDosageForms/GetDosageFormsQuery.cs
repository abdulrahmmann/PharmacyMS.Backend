using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.DosageForms.Queries.GetDosageForms
{
    public sealed record GetDosageFormsQuery : IQuery<IReadOnlyList<GetDosageFormsResponse>>;
}
