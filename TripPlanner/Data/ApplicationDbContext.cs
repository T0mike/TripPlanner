using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Models;

namespace TripPlanner.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Trip> Trips { get; set; }
    public DbSet<TripParticipant> TripParticipants { get; set; }
    public DbSet<TripActivity> TripActivities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // cheie primară compusă pentru tabelul asociativ
        modelBuilder.Entity<TripParticipant>()
            .HasKey(tp => new { tp.TripId, tp.UserId });

        // la ștergerea unei călătorii se șterg și participările ei
        modelBuilder.Entity<TripParticipant>()
            .HasOne(tp => tp.Trip)
            .WithMany(t => t.Participants)
            .HasForeignKey(tp => tp.TripId)
            .OnDelete(DeleteBehavior.Cascade);

        // un utilizator nu poate fi șters cât timp participă la călătorii
        // (altfel SQL Server ar avea două drumuri de ștergere în cascadă)
        modelBuilder.Entity<TripParticipant>()
            .HasOne(tp => tp.User)
            .WithMany(u => u.Participations)
            .HasForeignKey(tp => tp.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Trip>()
            .HasOne(t => t.Organizer)
            .WithMany(u => u.OrganizedTrips)
            .HasForeignKey(t => t.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TripActivity>()
            .HasOne(a => a.Trip)
            .WithMany(t => t.Activities)
            .HasForeignKey(a => a.TripId)
            .OnDelete(DeleteBehavior.Cascade);

        // dacă utilizatorul responsabil dispare, activitatea rămâne neatribuită
        modelBuilder.Entity<TripActivity>()
            .HasOne(a => a.AssignedUser)
            .WithMany()
            .HasForeignKey(a => a.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
