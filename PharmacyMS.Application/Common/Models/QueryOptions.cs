using Microsoft.EntityFrameworkCore.Query;
using PharmacyMS.Domain.Common.Bases;
using System.Linq.Expressions;

namespace PharmacyMS.Application.Common.Models
{
    public sealed record QueryOptions<TEntity> where TEntity : class, IEntity
    {
        public Expression<Func<TEntity, bool>>? Predicate { get; init; }
        public Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? OrderBy { get; init; }
        public Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? Include { get; init; }
        public int? Skip { get; init; }
        public int? Take { get; init; }
        public bool IncludeSoftDeletion { get; init; }
        public bool AsTracking { get; init; } = false;
    }
}