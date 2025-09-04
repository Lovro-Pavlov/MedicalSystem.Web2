using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.Web.Models;
public class Examination
{
    public int Id { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DatumPregleda { get; set; }

    [EnumDataType(typeof(ExaminationType))]
    public ExaminationType Tip { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "PatiendId mora biti veći od 0.")]
    public int PatientId { get; set; }

    public virtual Patient? Patient { get; set; }

    public virtual ICollection<ExaminationFile> Datoteke { get; set; } = new List<ExaminationFile>();
}

public enum ExaminationType
{
    UNDEFINED,
    GP,
    KRV,
    XRAY,
    CT,
    MR,
    ULTRA,
    EKG,
    ECHO,
    EYE,
    DERM,
    DENTA,
    MAMMO,
    NEURO
}