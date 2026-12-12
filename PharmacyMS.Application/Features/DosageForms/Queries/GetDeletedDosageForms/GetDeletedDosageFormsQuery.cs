using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.DosageForms.Queries.GetDeletedDosageForms
{
    public sealed record GetDeletedDosageFormsQuery : IQuery<IReadOnlyList<GetDeletedDosageFormsResponse>>;
}
