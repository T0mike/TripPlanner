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

            var transalpina = new Trip
            {
                Title = "Road trip pe Transalpina",
                Destination = "Rânca, România",
                Description = "Patru zile cu mașina pe Transalpina, de la Novaci până la Sebeș, cu opriri la lacuri și la stâne.",
                StartDate = new DateTime(2027, 7, 8),
                EndDate = new DateTime(2027, 7, 11),
                CreatedAt = DateTime.Now,
                OrganizerId = ana.Id
            };
            transalpina.Participants.Add(new TripParticipant { UserId = bogdan.Id, JoinedAt = DateTime.Now });
            transalpina.Participants.Add(new TripParticipant { UserId = cristina.Id, JoinedAt = DateTime.Now });
            transalpina.Activities.Add(new TripActivity
            {
                Title = "Închirierea mașinii",
                Description = "Un SUV pentru trei persoane, ridicat din Craiova.",
                Status = ActivityStatus.Finalizata,
                StartDate = new DateTime(2027, 3, 1, 10, 0, 0),
                EndDate = new DateTime(2027, 3, 10, 18, 0, 0),
                AssignedUserId = bogdan.Id
            });
            transalpina.Activities.Add(new TripActivity
            {
                Title = "Rezervarea pensiunii din Rânca",
                Description = "Trei nopți, cameră triplă cu mic dejun.",
                Status = ActivityStatus.InDesfasurare,
                StartDate = new DateTime(2027, 3, 5, 9, 0, 0),
                EndDate = new DateTime(2027, 3, 25, 21, 0, 0),
                AssignedUserId = cristina.Id
            });
            transalpina.Activities.Add(new TripActivity
            {
                Title = "Popas la Lacul Vidra",
                Description = "Plecăm dimineața din Rânca, picnic pe mal.",
                Status = ActivityStatus.DeFacut,
                StartDate = new DateTime(2027, 7, 9, 9, 0, 0),
                EndDate = new DateTime(2027, 7, 9, 14, 0, 0)
            });

            var delta = new Trip
            {
                Title = "Caiac în Delta Dunării",
                Destination = "Crișan, Tulcea",
                Description = "Trei zile pe canalele din Deltă, cu ghid local și cazare la o pensiune pescărească.",
                StartDate = new DateTime(2027, 8, 20),
                EndDate = new DateTime(2027, 8, 22),
                CreatedAt = DateTime.Now,
                OrganizerId = bogdan.Id
            };
            delta.Participants.Add(new TripParticipant { UserId = ana.Id, JoinedAt = DateTime.Now });
            delta.Activities.Add(new TripActivity
            {
                Title = "Permisele de acces în rezervație",
                Description = "Se cumpără online, câte unul pentru fiecare dintre noi.",
                Status = ActivityStatus.DeFacut,
                StartDate = new DateTime(2027, 5, 1, 10, 0, 0),
                EndDate = new DateTime(2027, 5, 15, 18, 0, 0),
                AssignedUserId = ana.Id
            });
            delta.Activities.Add(new TripActivity
            {
                Title = "Traseul pe canal până la Mila 23",
                Description = "Pornim la 7 dimineața cu ghidul, cam 20 de kilometri.",
                Status = ActivityStatus.DeFacut,
                StartDate = new DateTime(2027, 8, 21, 7, 0, 0),
                EndDate = new DateTime(2027, 8, 21, 15, 0, 0)
            });

            var porto = new Trip
            {
                Title = "Weekend la Porto",
                Destination = "Porto, Portugalia",
                Description = "Trei zile pe malul fluviului Douro: cartierul Ribeira, cramele de vin și librăria Lello.",
                StartDate = new DateTime(2027, 10, 14),
                EndDate = new DateTime(2027, 10, 16),
                CreatedAt = DateTime.Now,
                OrganizerId = cristina.Id
            };
            porto.Participants.Add(new TripParticipant { UserId = ana.Id, JoinedAt = DateTime.Now });
            porto.Participants.Add(new TripParticipant { UserId = bogdan.Id, JoinedAt = DateTime.Now });

            context.Trips.AddRange(transalpina, delta, porto);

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
