using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface IQuery<TResponse> : Mediator.IQuery<ServiceOperationResult<TResponse>>;
}
