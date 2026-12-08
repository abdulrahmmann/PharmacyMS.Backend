using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Application.Common.Messaging
{
    public interface IQueryHandler<in TQuery, TResponse>
        : Mediator.IQueryHandler<TQuery, ServiceOperationResult<TResponse>>
        where TQuery : IQuery<TResponse>;
}
