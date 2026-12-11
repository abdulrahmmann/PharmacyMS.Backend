using MediatR;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface IBulkCommandHandler<in TCommand>
        : IRequestHandler<TCommand, BulkServiceOperationResult>
        where TCommand : IBulkCommand;
}
