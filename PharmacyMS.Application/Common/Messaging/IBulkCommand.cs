using MediatR;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface IBulkCommand : IRequest<BulkServiceOperationResult>;
}
