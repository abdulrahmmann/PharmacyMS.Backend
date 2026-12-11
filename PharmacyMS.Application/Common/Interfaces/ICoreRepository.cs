using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Common.Results;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Common.Interfaces
{
    public interface ICoreRepository<TEntity> where TEntity : class, IEntity
    {
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
        void Update(TEntity entity);
        void UpdateRange(IEnumerable<TEntity> entities);
        void Remove(TEntity entity);
        void RemoveRange(IEnumerable<TEntity> entities);

        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            bool includeSoftDeletion = false,
            CancellationToken cancellationToken = default);

        Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            bool includeSoftDeletion = false,
            CancellationToken cancellationToken = default);

        Task<TEntity?> GetSingleAsync(
            QueryOptions<TEntity>? options = null,
            CancellationToken cancellationToken = default);

        Task<TResult?> GetSingleAsync<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            QueryOptions<TEntity>? options = null,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<TEntity>> GetListAsync(
            QueryOptions<TEntity>? options = null,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<TResult>> GetListAsync<TResult>(
            Expression<Func<TEntity, TResult>> selector,
            QueryOptions<TEntity>? options = null,
            CancellationToken cancellationToken = default);

        Task<PagedResult<TResult>> GetPagedAsync<TResult>(
            int pageNumber,
            int pageSize,
            Expression<Func<TEntity, TResult>> selector,
            QueryOptions<TEntity>? options = null,
            CancellationToken cancellationToken = default);

        Task<int> BulkChangeActivationAsync(
            IReadOnlyCollection<int> ids,
            bool activate,
            string? performedBy,
            CancellationToken cancellationToken = default);

        Task<int> BulkSoftDeleteAsync(
            IReadOnlyCollection<int> ids,
            string? performedBy,
            CancellationToken cancellationToken = default);

        Task<int> BulkRestoreAsync(
            IReadOnlyCollection<int> ids,
            string? performedBy,
            CancellationToken cancellationToken = default);

        Task<int> BulkChangeLockoutAsync(
            IReadOnlyCollection<int> ids,
            bool lockOut,
            string? performedBy,
            CancellationToken cancellationToken = default);
    }
}