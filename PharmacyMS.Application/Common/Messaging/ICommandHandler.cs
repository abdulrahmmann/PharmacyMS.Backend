using MediatR;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface ICommandHandler<in TCommand>
        : IRequestHandler<TCommand, ServiceOperationResult>
        where TCommand : ICommand;

    public interface ICommandHandler<in TCommand, TResponse>
        : IRequestHandler<TCommand, ServiceOperationResult<TResponse>>
        where TCommand : ICommand<TResponse>;
}
