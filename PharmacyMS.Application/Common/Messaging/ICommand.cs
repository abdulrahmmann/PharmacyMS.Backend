using MediatR;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface ICommand : IRequest<ServiceOperationResult>;

    public interface ICommand<TResponse> : IRequest<ServiceOperationResult<TResponse>>;
}
