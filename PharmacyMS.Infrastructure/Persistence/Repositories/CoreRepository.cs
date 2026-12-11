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

        #region Private Methods
        private IQueryable<TEntity> BuildQuery(QueryOptions<TEntity>? options = null)
        {
            IQueryable<TEntity> query = _dbSet.AsQueryable();

            options ??= new QueryOptions<TEntity>();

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