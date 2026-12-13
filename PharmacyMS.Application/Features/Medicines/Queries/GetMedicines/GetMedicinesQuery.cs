using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicines
{
    public sealed record GetMedicinesQuery(GetMedicinesRequest MedicinesRequest) : IQuery<PagedResult<GetMedicinesResponse>>;
}