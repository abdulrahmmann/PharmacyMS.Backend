using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface ICommand : Mediator.ICommand<ServiceOperationResult>;

    public interface ICommand<TResponse> : Mediator.ICommand<ServiceOperationResult<TResponse>>;
}
