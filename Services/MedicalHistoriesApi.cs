using MedicalSystem.Web.Helpers;
using MedicalSystem.Web.Models;

namespace MedicalSystem.Web.Services;

public class MedicalHistoriesApi
{
    private readonly HttpClient _http;
    public MedicalHistoriesApi(HttpClient http) => _http = http;

    public Task<List<MedicalHistory>?> GetAllAsync() => _http.GetFromJsonAsync<List<MedicalHistory>>("api/medicalhistories");
    public Task<MedicalHistory?> GetByIdAsync(int id) => _http.GetFromJsonAsync<MedicalHistory>($"api/medicalhistories/{id}");
    public async Task<MedicalHistory?> CreateAsync(MedicalHistory m) { var r = await _http.PostAsJsonAsync("api/medicalhistories", m); await r.EnsureSuccessOrThrowValidationAsync(); return await r.Content.ReadFromJsonAsync<MedicalHistory>(); }
    public async Task UpdateAsync(MedicalHistory m) { var r = await _http.PutAsJsonAsync($"api/medicalhistories/{m.Id}", m); await r.EnsureSuccessOrThrowValidationAsync(); }
    public async Task DeleteAsync(int id) { var r = await _http.DeleteAsync($"api/medicalhistories/{id}"); await r.EnsureSuccessOrThrowValidationAsync(); }
}
