namespace TripPlanner.Models;

// tabelul asociativ dintre Trip și ApplicationUser (relație many-to-many)
public class TripParticipant
{
    public int TripId { get; set; }

    public virtual Trip Trip { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    public virtual ApplicationUser User { get; set; } = null!;

    public DateTime JoinedAt { get; set; }
}
