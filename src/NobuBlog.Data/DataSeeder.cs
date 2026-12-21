using Microsoft.AspNetCore.Identity;
using NobuBlog.Core.Domain.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NobuBlog.Data
{
    public class DataSeeder
    {
        public async Task SeedAsync(NobuBlogContext context)
        {

            var passwordHasher = new PasswordHasher<AppUser>();
            var rootAdminGuidId = Guid.NewGuid();
            if (!context.Roles.Any()) {
                await context.Roles.AddAsync(new AppRole()
                {
                    Id = rootAdminGuidId,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    DisplayName = "Administrator",
                });
                await context.SaveChangesAsync();
            }
            if (!context.Users.Any())
            {
                var userId = Guid.NewGuid();
                var user = new AppUser()
                {
                    Id = userId,
                    FullName = "Seed User",
                    Email = "seed@example.com",
                    NormalizedEmail = "SEED@EXAMPLE.COM",
                    UserName = "seed",
                    NormalizedUserName = "SEED",
                    SecurityStamp = Guid.NewGuid().ToString(),
                    LockoutEnabled = false,
                    DateCreated = DateTime.UtcNow,
                };
                user.PasswordHash = passwordHasher.HashPassword(user, "Admin@123");
                await context.Users.AddAsync(user);

                await context.UserRoles.AddAsync(new IdentityUserRole<Guid>()
                {
                    RoleId = rootAdminGuidId,
                    UserId = userId,
                });
                await context.SaveChangesAsync();
            }
        }
    }
}

