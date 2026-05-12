using DCService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Infrastructure.Configurations
{
    /// <summary>
    /// Configures EF mappings for User
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        /// <summary>
        /// Configuration on related entity
        /// </summary>
        /// <param name="builder"></param>
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(e=>e.Id);

            builder.Property(e => e.FirtName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e =>e.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");


            // Indexing
            builder.HasIndex(e => e.Email)
                .IsUnique();




        }
    }
}
