using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface ICommandHandler<in TCommand>
        : Mediator.ICommandHandler<TCommand, ServiceOperationResult>
        where TCommand : ICommand;

    public interface ICommandHandler<in TCommand, TResponse>
        : Mediator.ICommandHandler<TCommand, ServiceOperationResult<TResponse>>
        where TCommand : ICommand<TResponse>;
}
