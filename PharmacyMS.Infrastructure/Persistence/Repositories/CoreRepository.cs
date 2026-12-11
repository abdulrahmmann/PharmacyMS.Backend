using Microsoft.EntityFrameworkCore;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Application.Common.Models;
using PharmacyMS.Domain.Common.Bases;
using PharmacyMS.Domain.Common.Results;
using System.Linq.Expressions;

namespace PharmacyMS.Infrastructure.Persistence.Repositories
{
    public class CoreRepository<TEntity>(ApplicationDbContext dbContext) : ICoreRepository<TEntity> where TEntity : class, IEntity
    {
        private readonly DbSet<TEntity> _dbSet = dbContext.Set<TEntity>();

        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(entities, cancellationToken);
        }

        public void Update(TEntity entity)
        {
            _dbSet.Update(entity);
        }

        public void UpdateRange(IEnumerable<TEntity> entities)
        {
            _dbSet.UpdateRange(entities);
        }

        public void Remove(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public void RemoveRange(IEnumerable<TEntity> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? predicate = null, bool includeSoftDeletion = false, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(new QueryOptions<TEntity>
            {
                Predicate = predicate,
                IncludeSoftDeletion = includeSoftDeletion
            });

            return await query.AnyAsync(cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, bool includeSoftDeletion = false, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(new QueryOptions<TEntity>
            {
                Predicate = predicate,
                IncludeSoftDeletion = includeSoftDeletion
            });

            return await query.CountAsync(cancellationToken);
        }

        public async Task<TEntity?> GetSingleAsync(QueryOptions<TEntity>? options = null, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(options);

            return await query.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<TResult?> GetSingleAsync<TResult>(Expression<Func<TEntity, TResult>> selector, QueryOptions<TEntity>? options = null, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(options).Select(selector);

            return await query.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<TEntity>> GetListAsync(QueryOptions<TEntity>? options = null, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(options);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<TResult>> GetListAsync<TResult>(Expression<Func<TEntity, TResult>> selector, QueryOptions<TEntity>? options = null, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(options).Select(selector);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<PagedResult<TResult>> GetPagedAsync<TResult>(int pageNumber, int pageSize, Expression<Func<TEntity, TResult>> selector, QueryOptions<TEntity>? options = null, CancellationToken cancellationToken = default)
        {
            options ??= new QueryOptions<TEntity>();

            var totalCount = await BuildQuery(options).CountAsync(cancellationToken);

            var data = await BuildQuery(options with
            {
                Skip = (pageNumber - 1) * pageSize,
                Take = pageSize
            })
                .Select(selector)
                .ToListAsync(cancellationToken);

            return new PagedResult<TResult>
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = data
            };
        }

        public async Task<int> BulkChangeActivationAsync(IReadOnlyCollection<int> ids, bool activate, string? performedBy, CancellationToken cancellationToken = default)
        {
            if (!typeof(IActivationEntity).IsAssignableFrom(typeof(TEntity)))
                throw new InvalidOperationException($"{typeof(TEntity).Name} does not implement {nameof(IActivationEntity)}.");

            if (ids.Count == 0) return 0;

            var now = DateTimeOffset.UtcNow;
            DateTimeOffset? activationOn = activate ? now : null;
            string? activationBy = activate ? performedBy : null;
            var isModificationEntity = typeof(IModificationEntity).IsAssignableFrom(typeof(TEntity));

            var query = _dbSet.Where(e => ids.Contains(e.Id));

            query = activate
                ? query.Where(e => EF.Property<DateTimeOffset?>(e, nameof(IActivationEntity.ActivationOn)) == null)
                : query.Where(e => EF.Property<DateTimeOffset?>(e, nameof(IActivationEntity.ActivationOn)) != null);

            return await query.ExecuteUpdateAsync(setters =>
            {
                setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(IActivationEntity.ActivationOn)), activationOn);
                setters.SetProperty(e => EF.Property<string?>(e, nameof(IActivationEntity.ActivationBy)), activationBy);

                if (isModificationEntity)
                {
                    setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(IModificationEntity.ModifiedOn)), now);
                    setters.SetProperty(e => EF.Property<string?>(e, nameof(IModificationEntity.ModifiedBy)), performedBy);
                }
            }, cancellationToken);
        }

        public async Task<int> BulkSoftDeleteAsync(IReadOnlyCollection<int> ids, string? performedBy, CancellationToken cancellationToken = default)
        {
            if (!typeof(ISoftDeletionEntity).IsAssignableFrom(typeof(IEntity)))
                throw new InvalidOperationException($"{typeof(TEntity).Name} does not implement {nameof(ISoftDeletionEntity)}.");

            if (ids.Count == 0) return 0;

            var now = DateTimeOffset.UtcNow;
            var isActivationEntity = typeof(IActivationEntity).IsAssignableFrom(typeof(IEntity));

            var query = _dbSet
                .Where(e => ids.Contains(e.Id))
                .Where(e => EF.Property<DateTimeOffset?>(e, nameof(ISoftDeletionEntity.SoftDeletedOn)) == null);

            return await query.ExecuteUpdateAsync(setters =>
            {
                setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(ISoftDeletionEntity.SoftDeletedOn)), now);
                setters.SetProperty(e => EF.Property<string?>(e, nameof(ISoftDeletionEntity.SoftDeletedBy)), performedBy);

                if (isActivationEntity)
                {
                    setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(IActivationEntity.ActivationOn)), (DateTimeOffset?)null);
                    setters.SetProperty(e => EF.Property<string?>(e, nameof(IActivationEntity.ActivationBy)), (string?)null);
                }
            }, cancellationToken);
        }

        public async Task<int> BulkRestoreAsync(IReadOnlyCollection<int> ids, string? performedBy, CancellationToken cancellationToken = default)
        {
            if (!typeof(ISoftDeletionEntity).IsAssignableFrom(typeof(TEntity)))
                throw new InvalidOperationException($"{typeof(TEntity).Name} does not implement {nameof(ISoftDeletionEntity)}.");

            if (ids.Count == 0)
                return 0;

            var now = DateTimeOffset.UtcNow;
            var isModificationEntity = typeof(IModificationEntity).IsAssignableFrom(typeof(TEntity));

            var query = _dbSet
                .IgnoreQueryFilters()
                .Where(e => ids.Contains(e.Id))
                .Where(e => EF.Property<DateTimeOffset?>(e, nameof(ISoftDeletionEntity.SoftDeletedOn)) != null);

            return await query.ExecuteUpdateAsync(setters =>
            {
                setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(ISoftDeletionEntity.SoftDeletedOn)), (DateTimeOffset?)null);
                setters.SetProperty(e => EF.Property<string?>(e, nameof(ISoftDeletionEntity.SoftDeletedBy)), (string?)null);

                if (isModificationEntity)
                {
                    setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(IModificationEntity.ModifiedOn)), now);
                    setters.SetProperty(e => EF.Property<string?>(e, nameof(IModificationEntity.ModifiedBy)), performedBy);
                }
            }, cancellationToken);
        }

        public async Task<int> BulkChangeLockoutAsync(IReadOnlyCollection<int> ids, bool lockOut, string? performedBy, CancellationToken cancellationToken = default)
        {
            if (!typeof(ILockoutEntity).IsAssignableFrom(typeof(TEntity)))
                throw new InvalidOperationException($"{typeof(TEntity).Name} does not implement {nameof(ILockoutEntity)}.");

            if (ids.Count == 0)
                return 0;

            var now = DateTimeOffset.UtcNow;
            var isModificationEntity = typeof(IModificationEntity).IsAssignableFrom(typeof(TEntity));

            var query = _dbSet.Where(e => ids.Contains(e.Id));

            query = lockOut
                ? query.Where(e =>
                    !EF.Property<bool>(e, nameof(ILockoutEntity.LockoutEnabled)) ||
                    EF.Property<DateTimeOffset?>(e, nameof(ILockoutEntity.LockoutEnd)) == null ||
                    EF.Property<DateTimeOffset?>(e, nameof(ILockoutEntity.LockoutEnd)) <= now)
                : query.Where(e =>
                    EF.Property<bool>(e, nameof(ILockoutEntity.LockoutEnabled)) &&
                    EF.Property<DateTimeOffset?>(e, nameof(ILockoutEntity.LockoutEnd)) > now);

            return await query.ExecuteUpdateAsync(setters =>
            {
                if (lockOut)
                {
                    setters.SetProperty(e => EF.Property<bool>(e, nameof(ILockoutEntity.LockoutEnabled)), true);
                    setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(ILockoutEntity.LockoutEnd)), (DateTimeOffset?)DateTimeOffset.MaxValue);
                }
                else
                {
                    setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(ILockoutEntity.LockoutEnd)), (DateTimeOffset?)null);
                    setters.SetProperty(e => EF.Property<int>(e, nameof(ILockoutEntity.AccessFailedCount)), 0);
                }

                if (isModificationEntity)
                {
                    setters.SetProperty(e => EF.Property<DateTimeOffset?>(e, nameof(IModificationEntity.ModifiedOn)), now);
                    setters.SetProperty(e => EF.Property<string?>(e, nameof(IModificationEntity.ModifiedBy)), performedBy);
                }
            }, cancellationToken);
        }

        #region Private Methods
        private IQueryable<TEntity> BuildQuery(QueryOptions<TEntity>? options = null)
        {
            IQueryable<TEntity> query = _dbSet.AsQueryable();

            options ??= new QueryOptions<TEntity>();

            if (options.AsTracking)
                query = query.AsTracking();
            else
                query = query.AsNoTracking();

            if (options.Predicate is not null)
                query = query.Where(options.Predicate);

            if (options.OrderBy is not null)
                query = options.OrderBy(query);

            if (options.Include is not null)
                query = options.Include(query);

            if (options.Skip.HasValue)
                query = query.Skip(options.Skip.Value);

            if (options.Take.HasValue)
                query = query.Take(options.Take.Value);

            if (options.IncludeSoftDeletion)
                query = query.IgnoreQueryFilters();

            return query;
        }
        #endregion
    }
}