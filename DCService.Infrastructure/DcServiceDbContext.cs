using DCService.Domain.Common;
using DCService.Domain.Entities;
using DCService.Domain.Interfaces;
using DCService.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Infrastructure
{
    /// <summary>
    /// Entitiy Framework core contect for handles data
    /// </summary>
    public class DcServiceDbContext : DbContext, IUnitOfWork
    {
        /// <summary>
        /// Creates a new intstance of the Dbcontext
        /// </summary>
        /// <param name="option"></param>
        public DcServiceDbContext(DbContextOptions<DcServiceDbContext> option) : base(option) { }

        /// <summary>
        /// Set study for db migration
        /// </summary>
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }

        /// <summary>
        /// Persists changes after dispatching domain events and stamping timestamps.
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }
        /// <summary>
        /// Sets CreatedAt and UpdatedAt properties when present to keep entities time-stamped.
        /// </summary>
        private void SetTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is Entity &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var entity = (Entity)entry.Entity;

                if (entry.State == EntityState.Added)
                {
                    // Use reflection to set CreatedAt if it exists
                    var createdAtProperty = entity.GetType().GetProperty("CreatedAt");
                    if (createdAtProperty != null && createdAtProperty.CanWrite)
                    {
                        var currentValue = (DateTime?)createdAtProperty.GetValue(entity);
                        if (currentValue == default)
                            createdAtProperty.SetValue(entity, DateTime.UtcNow);
                    }
                }

                if (entry.State == EntityState.Modified)
                {
                    // Use reflection to set UpdatedAt if it exists
                    var updatedAtProperty = entity.GetType().GetProperty("UpdatedAt");
                    if (updatedAtProperty != null && updatedAtProperty.CanWrite)
                    {
                        updatedAtProperty.SetValue(entity, DateTime.UtcNow);
                    }
                }
            }
        }



        /// <summary>
        /// Implements unit-of-work contract returning success when at least one change is saved.
        /// </summary>
        public async Task<bool> SaveEntitiesAsync(CancellationToken cancellationToken = default)
        {
            return await SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
