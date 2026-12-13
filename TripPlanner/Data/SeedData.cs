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

            var roma = new Trip
            {
                Title = "City break la Roma",
                Destination = "Roma, Italia",
                Description = "Patru zile prin Roma: Colosseumul, Vaticanul, Trastevere și multă pizza.",
                StartDate = new DateTime(2027, 4, 15),
                EndDate = new DateTime(2027, 4, 18),
                CreatedAt = DateTime.Now,
                OrganizerId = ana.Id
            };
            roma.Participants.Add(new TripParticipant { UserId = bogdan.Id, JoinedAt = DateTime.Now });
            roma.Participants.Add(new TripParticipant { UserId = cristina.Id, JoinedAt = DateTime.Now });
            roma.Activities.Add(new TripActivity
            {
                Title = "Rezervarea cazării",
                Description = "Un apartament pentru 3 persoane, aproape de Termini.",
                Status = ActivityStatus.Finalizata,
                StartDate = new DateTime(2027, 1, 10, 10, 0, 0),
                EndDate = new DateTime(2027, 1, 20, 18, 0, 0),
                AssignedUserId = bogdan.Id
            });
            roma.Activities.Add(new TripActivity
            {
                Title = "Cumpărarea biletelor de avion",
                Description = "Zbor București - Roma dus-întors.",
                Status = ActivityStatus.InDesfasurare,
                StartDate = new DateTime(2027, 1, 15, 9, 0, 0),
                EndDate = new DateTime(2027, 2, 1, 21, 0, 0),
                AssignedUserId = cristina.Id
            });
            roma.Activities.Add(new TripActivity
            {
                Title = "Vizită la Muzeele Vaticanului",
                Description = "Bilete cumpărate online, intrarea la 9:00.",
                Status = ActivityStatus.DeFacut,
                StartDate = new DateTime(2027, 4, 16, 9, 0, 0),
                EndDate = new DateTime(2027, 4, 16, 13, 0, 0)
            });

            var bucegi = new Trip
            {
                Title = "Excursie în Munții Bucegi",
                Destination = "Bușteni, România",
                Description = "Weekend la munte, cu traseul spre Babele și Sfinx.",
                StartDate = new DateTime(2027, 6, 5),
                EndDate = new DateTime(2027, 6, 7),
                CreatedAt = DateTime.Now,
                OrganizerId = bogdan.Id
            };
            bucegi.Participants.Add(new TripParticipant { UserId = ana.Id, JoinedAt = DateTime.Now });
            bucegi.Activities.Add(new TripActivity
            {
                Title = "Rezervarea cabanei",
                Description = "Cabana Babele, două nopți.",
                Status = ActivityStatus.DeFacut,
                StartDate = new DateTime(2027, 3, 1, 10, 0, 0),
                EndDate = new DateTime(2027, 3, 15, 18, 0, 0),
                AssignedUserId = ana.Id
            });
            bucegi.Activities.Add(new TripActivity
            {
                Title = "Urcarea pe traseul Babele - Sfinx",
                Description = "Plecare din Bușteni cu telecabina.",
                Status = ActivityStatus.DeFacut,
                StartDate = new DateTime(2027, 6, 6, 8, 0, 0),
                EndDate = new DateTime(2027, 6, 6, 16, 0, 0)
            });

            var viena = new Trip
            {
                Title = "Târgul de Crăciun din Viena",
                Destination = "Viena, Austria",
                Description = "Trei zile la târgurile de Crăciun și la Palatul Schönbrunn.",
                StartDate = new DateTime(2027, 12, 10),
                EndDate = new DateTime(2027, 12, 12),
                CreatedAt = DateTime.Now,
                OrganizerId = cristina.Id
            };
            viena.Participants.Add(new TripParticipant { UserId = ana.Id, JoinedAt = DateTime.Now });
            viena.Participants.Add(new TripParticipant { UserId = bogdan.Id, JoinedAt = DateTime.Now });

            context.Trips.AddRange(roma, bucegi, viena);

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
