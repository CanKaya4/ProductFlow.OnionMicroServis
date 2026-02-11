using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Infrastructure.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            var adminUser = new AppUser
            {
                Id = Guid.Parse("32D0CE4F-BCEB-4BC0-A150-9EEC40948A6E"),
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@gmail.com",

                NormalizedEmail = "ADMIN@GMAIL.COM",
                EmailConfirmed = true,
                FullName = "admin admin",
                SecurityStamp = "2936A8AC-00C4-4133-B370-F2E04438D99B",
                ConcurrencyStamp = "8D42A5C1-00C4-4133-B370-F2E04438D99B"
            };
            var passwordHasher = new PasswordHasher<AppUser>();
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "admin123");

            builder.HasData(adminUser);
        }
       
    }

}
