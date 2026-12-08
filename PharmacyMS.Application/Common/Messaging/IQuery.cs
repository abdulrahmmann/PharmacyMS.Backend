using MediatR;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface IQuery<TResponse> : IRequest<ServiceOperationResult<TResponse>>;
}
