using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Models;

namespace TripPlanner.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            // dacă există deja roluri, înseamnă că seed-ul a rulat
            if (context.Roles.Any())
            {
                return;
            }

            context.Roles.AddRange(
                new IdentityRole { Id = "b6d2c1a4-5e3f-4a7b-9c8d-1e2f3a4b5c60", Name = "Admin", NormalizedName = "Admin".ToUpper() },
                new IdentityRole { Id = "b6d2c1a4-5e3f-4a7b-9c8d-1e2f3a4b5c61", Name = "User", NormalizedName = "User".ToUpper() }
            );

            var hasher = new PasswordHasher<ApplicationUser>();

            var admin = NewUser("7f1e9d2c-3b4a-4c5d-8e6f-0a1b2c3d4e50", "admin@test.com");
            var ana = NewUser("7f1e9d2c-3b4a-4c5d-8e6f-0a1b2c3d4e51", "ana@test.com");
            var bogdan = NewUser("7f1e9d2c-3b4a-4c5d-8e6f-0a1b2c3d4e52", "bogdan@test.com");
            var cristina = NewUser("7f1e9d2c-3b4a-4c5d-8e6f-0a1b2c3d4e53", "cristina@test.com");

            admin.PasswordHash = hasher.HashPassword(admin, "Admin1!");
            ana.PasswordHash = hasher.HashPassword(ana, "User1!");
            bogdan.PasswordHash = hasher.HashPassword(bogdan, "User1!");
            cristina.PasswordHash = hasher.HashPassword(cristina, "User1!");

            context.Users.AddRange(admin, ana, bogdan, cristina);

            context.UserRoles.AddRange(
                new IdentityUserRole<string> { RoleId = "b6d2c1a4-5e3f-4a7b-9c8d-1e2f3a4b5c60", UserId = admin.Id },
                new IdentityUserRole<string> { RoleId = "b6d2c1a4-5e3f-4a7b-9c8d-1e2f3a4b5c61", UserId = ana.Id },
                new IdentityUserRole<string> { RoleId = "b6d2c1a4-5e3f-4a7b-9c8d-1e2f3a4b5c61", UserId = bogdan.Id },
                new IdentityUserRole<string> { RoleId = "b6d2c1a4-5e3f-4a7b-9c8d-1e2f3a4b5c61", UserId = cristina.Id }
            );

            context.SaveChanges();
        }
    }

    private static ApplicationUser NewUser(string id, string email)
    {
        return new ApplicationUser
        {
            Id = id,
            UserName = email,
            NormalizedUserName = email.ToUpper(),
            Email = email,
            NormalizedEmail = email.ToUpper(),
            EmailConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString()
        };
    }
}
