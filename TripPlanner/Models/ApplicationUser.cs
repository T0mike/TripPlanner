using Microsoft.AspNetCore.Identity;

namespace TripPlanner.Models;

public class ApplicationUser : IdentityUser
{
    public virtual ICollection<Trip> OrganizedTrips { get; set; } = new List<Trip>();

    public virtual ICollection<TripParticipant> Participations { get; set; } = new List<TripParticipant>();
}
