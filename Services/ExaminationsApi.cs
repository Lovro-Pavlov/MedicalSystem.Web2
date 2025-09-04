using MedicalSystem.Web.Helpers;
using MedicalSystem.Web.Models;

namespace MedicalSystem.Web.Services;

public class ExaminationsApi
{
    private readonly HttpClient _http;
    public ExaminationsApi(HttpClient http) => _http = http;

    public Task<List<Examination>?> GetAllAsync() => _http.GetFromJsonAsync<List<Examination>>("api/examinations");
    public Task<Examination?> GetByIdAsync(int id) => _http.GetFromJsonAsync<Examination>($"api/examinations/{id}");
    public async Task<Examination?> CreateAsync(Examination e) { var r = await _http.PostAsJsonAsync("api/examinations", e); await r.EnsureSuccessOrThrowValidationAsync(); return await r.Content.ReadFromJsonAsync<Examination>(); }
    public async Task UpdateAsync(Examination e) { var r = await _http.PutAsJsonAsync($"api/examinations/{e.Id}", e); await r.EnsureSuccessOrThrowValidationAsync(); }
    public async Task DeleteAsync(int id) { var r = await _http.DeleteAsync($"api/examinations/{id}"); await r.EnsureSuccessOrThrowValidationAsync(); }
}
