using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.Web.Models;
public class Prescription : IValidatableObject
{
    public int Id { get; set; }


    [Required]
    [StringLength(200)]
    public string Lijek { get; set; } = null!;


    [Required]
    [StringLength(100)]
    public string Doziranje { get; set; } = null!;


    [Required]
    [DataType(DataType.Date)]
    public DateTime DatumIzdavanja { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = "PatientId mora biti veći od 0.")]
    public int PatientId { get; set; }


    [ValidateNever]
    public virtual Patient? Patient { get; set; }


    // Primjer: ne izdavati recept u dalekoj budućnosti
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DatumIzdavanja.Date > DateTime.UtcNow.Date.AddDays(7))
        {
            yield return new ValidationResult(
            "Datum izdavanja ne bi trebao biti previše u budućnosti.",
            new[] { nameof(DatumIzdavanja) }
            );
        }
    }
}