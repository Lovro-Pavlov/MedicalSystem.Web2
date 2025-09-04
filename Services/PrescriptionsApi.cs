using MedicalSystem.Web.Helpers;
using MedicalSystem.Web.Models;

namespace MedicalSystem.Web.Services;

public class PrescriptionsApi
{
    private readonly HttpClient _http;
    public PrescriptionsApi(HttpClient http) => _http = http;

    public Task<List<Prescription>?> GetAllAsync() => _http.GetFromJsonAsync<List<Prescription>>("api/prescriptions");
    public Task<Prescription?> GetByIdAsync(int id) => _http.GetFromJsonAsync<Prescription>($"api/prescriptions/{id}");
    public async Task<Prescription?> CreateAsync(Prescription p) { var r = await _http.PostAsJsonAsync("api/prescriptions", p); await r.EnsureSuccessOrThrowValidationAsync(); return await r.Content.ReadFromJsonAsync<Prescription>(); }
    public async Task UpdateAsync(Prescription p) { var r = await _http.PutAsJsonAsync($"api/prescriptions/{p.Id}", p); await r.EnsureSuccessOrThrowValidationAsync(); }
    public async Task DeleteAsync(int id) { var r = await _http.DeleteAsync($"api/prescriptions/{id}"); await r.EnsureSuccessOrThrowValidationAsync(); }
}
