using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Domain.Common.Bases;
using System.Data;

namespace PharmacyMS.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork(ApplicationDbContext dbContext, IServiceProvider serviceProvider) : IUnitOfWork
    {
        private Dictionary<Type, object> _repositories = new Dictionary<Type, object>();

        public ICoreRepository<T> GetRepository<T>() where T : class, IEntity
            => serviceProvider.GetRequiredService<ICoreRepository<T>>();

        public IDbTransaction BeginTransaction()
        {
            return dbContext.Database.BeginTransaction().GetDbTransaction();
        }
        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await dbContext.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitAsync(CancellationToken cancellationToken = default)
        {
            await dbContext.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            await dbContext.Database.RollbackTransactionAsync(cancellationToken);
        }

        public void Dispose()
        {
            dbContext.Dispose();
        }
    }
}