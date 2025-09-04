using MedicalSystem.Web.Helpers;
using MedicalSystem.Web.Models;
using System.Net.Http.Headers;

namespace MedicalSystem.Web.Services;

public class GeneExpressionsApi
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public GeneExpressionsApi(IConfiguration cfg)
    {
        var apiBase = cfg["Api:GeneUrl"] ?? throw new InvalidOperationException("Api:GeneUrl missing in configuration.");
        _http = new HttpClient()
        {
            BaseAddress = new Uri(apiBase),
        };
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<List<string>> GetPatientIdsAsync(string cohort, CancellationToken ct = default)
    {
        var url = $"api/patients?cohort={Uri.EscapeDataString(cohort)}&limit=100";
        return await _http.GetFromJsonAsync<List<string>>(url, ct) ?? new();
    }

    public Task<GeneExpressionDoc?> GetGeneDocAsync(string patientId, string cohort, CancellationToken ct = default)
    {
        var url = $"api/patients/{Uri.EscapeDataString(patientId)}?cohort={Uri.EscapeDataString(cohort)}";
        return _http.GetFromJsonAsync<GeneExpressionDoc>(url, ct)!;
    }
}
