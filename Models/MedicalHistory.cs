using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.Web.Models;
public class MedicalHistory : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string NazivBolesti { get; set; } = null!;

    [Required]
    [DataType(DataType.Date)]
    public DateTime DatumPocetka { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DatumZavrsetka { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "PatientId mora biti veći od 0.")]
    public int PatientId { get; set; }

    public virtual Patient? Patient { get; set; }

    // Validacijsko pravilo: DatumZavrsetka mora biti >= DatumPocetka (ako postoji)
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DatumZavrsetka.HasValue && DatumZavrsetka.Value.Date < DatumPocetka.Date)
        {
            yield return new ValidationResult(
            "Datum završetka ne može biti prije datuma početka.",
            new[] { nameof(DatumZavrsetka), nameof(DatumPocetka) }
            );
        }
    }
}