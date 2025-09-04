using MedicalSystem.Web.Models;
using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.Web.Models;
public class Patient : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Ime { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string Prezime { get; set; } = null!;

    [Required]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "OIB mora imati točno 11 znamenki.")]
    public string Oib { get; set; } = null!;

    [Required]
    [DataType(DataType.Date)]
    public DateTime DatumRodenja { get; set; }

    [Required]
    [StringLength(1, ErrorMessage = "Spol mora biti jedan znak.")]
    public string Spol { get; set; } = null!;
    public string BrojPacijenta { get; set; } = null!;


    public virtual ICollection<MedicalHistory> PovijestiBolesti { get; set; } = new List<MedicalHistory>();
    public virtual ICollection<Examination> Pregledi { get; set; } = new List<Examination>();
    public virtual ICollection<Prescription> Recepti { get; set; } = new List<Prescription>();

    // Validiranje datuma rođenja i spola
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var today = DateTime.UtcNow.Date;

        if (DatumRodenja.Date > today)
        {
            yield return new ValidationResult(
                "Datum rođenja ne može biti u budućnosti.",
                new[] { nameof(DatumRodenja) }
            );
        }

        var age = today.Year - DatumRodenja.Year
                  - (today < DatumRodenja.AddYears(today.Year - DatumRodenja.Year) ? 1 : 0);
        if (age < 0 || age > 100)
        {
            yield return new ValidationResult(
                "Neispravna dob (očekivano 0–100).",
                new[] { nameof(DatumRodenja) }
            );
        }

        // Custom check for Spol
        if (!(Spol == "M" || Spol == "Z" || Spol == "O"))
        {
            yield return new ValidationResult(
                "Spol mora biti 'M', 'Z' ili 'O'.",
                new[] { nameof(Spol) }
            );
        }
    }
}
