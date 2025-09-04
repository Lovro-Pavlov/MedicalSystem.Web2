namespace MedicalSystem.Web.Models;

public class GeneExpressionDoc
{
    public string Id { get; set; } = default!;
    public string PatientId { get; set; } = "";
    public string CancerCohort { get; set; } = "";
    public Dictionary<string, double> Genes { get; set; } = new();

    public int? OS { get; set; }
    public int? DSS { get; set; }
    public string? ClinicalStage { get; set; }
}
