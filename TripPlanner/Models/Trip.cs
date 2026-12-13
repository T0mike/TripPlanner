using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

public class Trip : IValidatableObject
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu")]
    [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Destinația este obligatorie")]
    [StringLength(100, ErrorMessage = "Destinația nu poate avea mai mult de 100 de caractere")]
    public string Destination { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de început este obligatorie")]
    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "Data de sfârșit este obligatorie")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    public DateTime CreatedAt { get; set; }

    // organizatorul = utilizatorul care a creat călătoria (se setează în Controller, nu din formular)
    public string? OrganizerId { get; set; }

    public virtual ApplicationUser? Organizer { get; set; }

    public virtual ICollection<TripParticipant> Participants { get; set; } = new List<TripParticipant>();

    public virtual ICollection<TripActivity> Activities { get; set; } = new List<TripActivity>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate != null && EndDate != null && EndDate < StartDate)
        {
            yield return new ValidationResult("Data de sfârșit nu poate fi înaintea datei de început", new[] { nameof(EndDate) });
        }
    }
}
