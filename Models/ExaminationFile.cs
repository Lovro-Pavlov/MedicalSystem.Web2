using MedicalSystem.Web.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.Web.Models;
public class ExaminationFile
{
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string NazivDatoteke { get; set; } = null!;

    [Required]
    [StringLength(2048)]
    public string FilePath { get; set; } = null!;

    [Required]
    [StringLength(2048)]
    public string PublicFilePath { get; set; } = null!;


    [Range(1, int.MaxValue, ErrorMessage = "ExaminationId mora biti veći od 0.")]
    public int ExaminationId { get; set; }

    public virtual Examination? Examination { get; set; }
}
