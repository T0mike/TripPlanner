using Microsoft.AspNetCore.Identity;

namespace TripPlanner.Models;

public class ApplicationUser : IdentityUser
{
    // călătoriile pe care utilizatorul le organizează
    public virtual ICollection<Trip> OrganizedTrips { get; set; } = new List<Trip>();

    // călătoriile la care participă
    public virtual ICollection<TripParticipant> Participations { get; set; } = new List<TripParticipant>();
}
