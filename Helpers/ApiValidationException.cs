using System.Text.Json.Serialization;
using System.Text.Json;

namespace MedicalSystem.Web.Helpers;

public class ApiValidationException : Exception
{
    public int StatusCode { get; }
    public Dictionary<string, string[]> Errors { get; } = new();

    public ApiValidationException(int statusCode, string message, Dictionary<string, string[]>? errors = null)
        : base(message)
    {
        StatusCode = statusCode;
        if (errors != null)
            Errors = errors;
    }

    public IEnumerable<string> ToMessages()
    {
        if (Errors.Count == 0) yield return Message;
        foreach (var kv in Errors)
            foreach (var msg in kv.Value)
                yield return (string.IsNullOrWhiteSpace(kv.Key) ? msg : $"{kv.Key}: {msg}");
    }

    public static async Task ThrowFromResponseAsync(HttpResponseMessage resp)
    {
        var status = (int)resp.StatusCode;
        var body = await resp.Content.ReadAsStringAsync();

        try
        {
            var vpd = JsonSerializer.Deserialize<ValidationProblem>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            });

            if (vpd?.Errors?.Count > 0)
                throw new ApiValidationException(status, vpd.Title ?? "Validation error", vpd.Errors);
        }
        catch { }

        try
        {
            var pd = JsonSerializer.Deserialize<Problem>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (pd is not null)
                throw new ApiValidationException(status, pd.Title ?? $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}");
        }
        catch {  }

        // Fallback
        throw new ApiValidationException(status, $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}");
    }

    private sealed class ValidationProblem
    {
        public string? Type { get; set; }
        public string? Title { get; set; }
        public int? Status { get; set; }
        public string? Detail { get; set; }
        public string? Instance { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }
    private sealed class Problem
    {
        public string? Type { get; set; }
        public string? Title { get; set; }
        public int? Status { get; set; }
        public string? Detail { get; set; }
        public string? Instance { get; set; }
    }
}

public static class HttpResponseMessageExtensions
{
    public static async Task EnsureSuccessOrThrowValidationAsync(this HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        await ApiValidationException.ThrowFromResponseAsync(response);
    }
}
