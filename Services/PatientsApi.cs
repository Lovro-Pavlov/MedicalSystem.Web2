using MedicalSystem.Web.Helpers;
using MedicalSystem.Web.Models;

namespace MedicalSystem.Web.Services;

public class PatientsApi
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public PatientsApi(HttpClient http, IConfiguration cfg)
    {
        _http = http;
        _baseUrl = cfg["Api:BaseUrl"] ?? throw new InvalidOperationException("Api:BaseUrl missing in configuration.");
    }

    public async Task<List<Patient>> GetAsync(string? prezime = null, string? oib = null)
    {
        var url = "api/patients";
        var qs = new List<string>();
        if (!string.IsNullOrWhiteSpace(prezime)) qs.Add($"prezime={Uri.EscapeDataString(prezime)}");
        if (!string.IsNullOrWhiteSpace(oib)) qs.Add($"oib={Uri.EscapeDataString(oib)}");
        if (qs.Any()) url += "?" + string.Join("&", qs);

        return await _http.GetFromJsonAsync<List<Patient>>(url) ?? new();
    }

    public Task<Patient?> GetByIdAsync(int id) => _http.GetFromJsonAsync<Patient>($"api/patients/{id}");
    public async Task<Patient?> CreateAsync(Patient p) { var r = await _http.PostAsJsonAsync("api/patients", p); await r.EnsureSuccessOrThrowValidationAsync(); return await r.Content.ReadFromJsonAsync<Patient>(); }
    public async Task UpdateAsync(Patient p) { var r = await _http.PutAsJsonAsync($"api/patients/{p.Id}", p); await r.EnsureSuccessOrThrowValidationAsync(); }
    public async Task DeleteAsync(int id) { var r = await _http.DeleteAsync($"api/patients/{id}"); await r.EnsureSuccessOrThrowValidationAsync(); }
    public string ExportCsvUrl => $"{_baseUrl}api/patients/export";
}
