using PharmacyMS.Domain.Common.Bases;
using System.Data;

namespace PharmacyMS.Application.Common.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICoreRepository<T> GetRepository<T>() where T : class, IEntity;
        IDbTransaction BeginTransaction();
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);
        Task CommitAsync(CancellationToken cancellationToken = default);
        Task RollbackAsync(CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}