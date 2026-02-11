using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Infrastructure.Configuration
{
    public class RoleConfiguration : IEntityTypeConfiguration<AppRole>
    {
        public void Configure(EntityTypeBuilder<AppRole> builder)
        {
            builder.HasData(new AppRole
            {
                Id = Guid.Parse("F6B1CD3F-C6EA-42C6-8A05-729B655EE7D2"),
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "123456"
            });
        }
    }
}
