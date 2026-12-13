using System.ComponentModel.DataAnnotations;

namespace TripPlanner.Models;

// se numește TripActivity, nu Activity, ca să nu intre în conflict cu System.Diagnostics.Activity
public class TripActivity : IValidatableObject
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul activității este obligatoriu")]
    [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea activității este obligatorie")]
    public string Description { get; set; } = string.Empty;

    public ActivityStatus Status { get; set; } = ActivityStatus.DeFacut;

    [Required(ErrorMessage = "Data de început este obligatorie")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "Data de finalizare este obligatorie")]
    public DateTime? EndDate { get; set; }

    // calea imaginii încărcate, de forma /uploads/activities/<nume>.jpg
    public string? MediaPath { get; set; }

    // link YouTube sau Vimeo
    public string? VideoUrl { get; set; }

    public int TripId { get; set; }

    public virtual Trip? Trip { get; set; }

    // participantul căruia îi este atribuită activitatea (poate lipsi)
    public string? AssignedUserId { get; set; }

    public virtual ApplicationUser? AssignedUser { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate != null && EndDate != null && EndDate <= StartDate)
        {
            yield return new ValidationResult("Data de finalizare trebuie să fie după data de început", new[] { nameof(EndDate) });
        }
    }
}
