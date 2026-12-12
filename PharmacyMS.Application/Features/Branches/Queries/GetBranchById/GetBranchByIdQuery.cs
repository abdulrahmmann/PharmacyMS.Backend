using PharmacyMS.Application.Common.Messaging;

namespace PharmacyMS.Application.Features.Branches.Queries.GetBranchById
{
    public sealed record GetBranchByIdQuery(int BranchId) : IQuery<GetBranchByIdResponse>;
}
