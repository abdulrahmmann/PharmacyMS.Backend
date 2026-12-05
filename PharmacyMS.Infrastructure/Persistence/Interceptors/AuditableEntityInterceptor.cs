using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PharmacyMS.Application.Common.Interfaces;
using PharmacyMS.Domain.Common.Bases;

namespace PharmacyMS.Infrastructure.Persistence.Interceptors
{
    public sealed class AuditableEntityInterceptor(ICurrentUserService currentUserService) : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            UpdateEntities(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            UpdateEntities(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void UpdateEntities(DbContext? context)
        {
            if (context is null) return;

            var now = DateTimeOffset.UtcNow;
            var user = currentUserService.UserName;

            foreach (var entry in context.ChangeTracker.Entries())
            {
                if (entry.State == EntityState.Added && entry.Entity is ICreationEntity created)
                {
                    created.CreatedOn = now;
                    created.CreatedBy = user;
                }

                if (entry.State == EntityState.Modified && entry.Entity is IModificationEntity modified)
                {
                    modified.ModifiedOn = now;
                    modified.ModifiedBy = user;
                }

                if (entry.State == EntityState.Modified && entry.Entity is ICreationEntity)
                {
                    entry.Property(nameof(ICreationEntity.CreatedOn)).IsModified = false;
                    entry.Property(nameof(ICreationEntity.CreatedBy)).IsModified = false;
                }
            }
        }
    }
}
