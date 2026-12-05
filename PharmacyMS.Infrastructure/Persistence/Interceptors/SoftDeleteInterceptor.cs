using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Infrastructure.Persistence.Interceptors
{
    public sealed class SoftDeleteInterceptor(ICurrentUserService currentUserService) : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
                return base.SavingChangesAsync(eventData, result, cancellationToken);

            foreach (var entry in eventData.Context.ChangeTracker.Entries<ISoftDeletionEntity>())
            {
                if (entry.State != EntityState.Deleted) continue;


                entry.State = EntityState.Modified;
                entry.Entity.SoftDeletedOn = DateTimeOffset.UtcNow;
                entry.Entity.SoftDeletedBy = currentUserService.UserName;
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}