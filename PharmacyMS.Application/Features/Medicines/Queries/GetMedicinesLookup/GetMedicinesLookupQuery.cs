using PharmacyMS.Application.Common.Messaging;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Features.Medicines.Queries.GetMedicinesLookup
{
    public sealed record GetMedicinesLookupQuery(GetMedicinesLookupRequest GetMedicinesLookupRequest) : IQuery<PagedResult<GetMedicinesLookupResponse>>;
}
