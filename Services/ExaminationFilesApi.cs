using MedicalSystem.Web.Helpers;
using MedicalSystem.Web.Models;

namespace MedicalSystem.Web.Services;

public class ExaminationFilesApi
{
    private readonly HttpClient _http;
    public ExaminationFilesApi(HttpClient http) => _http = http;

    public async Task<ExaminationFile?> UploadAsync(int examinationId, Stream file, string fileName, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StreamContent(file), "file", fileName },
            { new StringContent(examinationId.ToString()), "examinationId" }
        };

        var resp = await _http.PostAsync("api/examinationfiles/upload", content, ct);
        await resp.EnsureSuccessOrThrowValidationAsync();
        var payload = await resp.Content.ReadFromJsonAsync<UploadResponse>(cancellationToken: ct);
        return payload?.File;

    }

    public async Task<List<ExaminationFile>?> UploadMultipleAsync(int examinationId, IEnumerable<(Stream Stream, string FileName)> files, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        foreach (var (stream, name) in files)
            content.Add(new StreamContent(stream), "files", name);
        content.Add(new StringContent(examinationId.ToString()), "examinationId");

        var resp = await _http.PostAsync("api/examinationfiles/upload-multiple", content, ct);
        await resp.EnsureSuccessOrThrowValidationAsync();
        var payload = await resp.Content.ReadFromJsonAsync<UploadManyResponse>(cancellationToken: ct);
        return payload?.Files;
    }

    public async Task<bool> DeleteAsync(int examinationFileId, CancellationToken ct = default)
    {
        var resp = await _http.DeleteAsync($"api/examinationfiles/{examinationFileId}", ct);
        await resp.EnsureSuccessOrThrowValidationAsync();
        return resp.IsSuccessStatusCode;
    }
}

public class UploadResponse { public string? Message { get; set; } public ExaminationFile? File { get; set; } };
public class UploadManyResponse { public string? Message { get; set; } public List<ExaminationFile>? Files { get; set; } };
