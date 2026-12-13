using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetDeletedMedicines
{
    public sealed record GetDeletedMedicinesQuery(GetDeletedMedicinesRequest GetDeletedMedicinesRequest) : IQuery<PagedResult<GetDeletedMedicinesResponse>>;
}
