using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SukukCompliance.Models;

namespace SukukCompliance.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _http;
    private readonly ILogger<ApiService> _logger;

    public ApiService(HttpClient http, ILogger<ApiService> logger)
    {
        _http = http;
        _logger = logger;
    }

    // ── Helpers ────────────────────────────────────────────────────

    private static StringContent Json(object body) =>
        new(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

    private async Task<T?> GetAsync<T>(string url)
    {
        try
        {
            var resp = await _http.GetAsync(url);
            var raw = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("GET {Url} returned {Code}: {Body}", url, resp.StatusCode, raw);
                return default;
            }
            return JsonConvert.DeserializeObject<T>(raw);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET {Url} failed", url);
            return default;
        }
    }

    private async Task<T?> PostAsync<T>(string url, object body, Dictionary<string, string>? headers = null)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = Json(body) };
            if (headers != null)
                foreach (var h in headers)
                    req.Headers.TryAddWithoutValidation(h.Key, h.Value);

            var resp = await _http.SendAsync(req);
            var raw = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                _logger.LogWarning("POST {Url} returned {Code}: {Body}", url, resp.StatusCode, raw);
                return default;
            }
            return JsonConvert.DeserializeObject<T>(raw);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "POST {Url} failed", url);
            return default;
        }
    }

    private async Task<bool> DeleteAsync(string url)
    {
        try
        {
            var resp = await _http.DeleteAsync(url);
            return resp.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DELETE {Url} failed", url);
            return false;
        }
    }

    // ── Health ─────────────────────────────────────────────────────

    public async Task<Dictionary<string, object?>> GetHealthAsync()
    {
        return await GetAsync<Dictionary<string, object?>>("api/health")
               ?? new Dictionary<string, object?> { ["status"] = "unreachable" };
    }

    // ── Documents ──────────────────────────────────────────────────

    public async Task<UploadResult> UploadDocumentAsync(Stream fileStream, string fileName)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileContent, "file", fileName);

            var resp = await _http.PostAsync("api/documents", content);
            var raw = await resp.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<UploadResult>(raw)
                   ?? new UploadResult { Error = "Empty response" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload failed for {FileName}", fileName);
            return new UploadResult { Error = ex.Message };
        }
    }

    public async Task<List<DocumentSummary>> ListDocumentsAsync() =>
        await GetAsync<List<DocumentSummary>>("api/documents") ?? new();

    public async Task<DocumentDetail> GetDocumentAsync(int docId) =>
        await GetAsync<DocumentDetail>($"api/documents/{docId}") ?? new();

    public async Task<bool> DeleteDocumentAsync(int docId) =>
        await DeleteAsync($"api/documents/{docId}");

    // ── Chat ───────────────────────────────────────────────────────

    public async Task<ChatResponse> ChatAsync(ChatRequest request)
    {
        var payload = new
        {
            document_id = request.DocumentId,
            query = request.Query,
            history = request.History.Select(h => new { role = h.Role, content = h.Content })
        };

        return await PostAsync<ChatResponse>("api/chat", payload)
               ?? new ChatResponse { Error = "No response from API" };
    }

    // ── Compliance ─────────────────────────────────────────────────

    public async Task<ComplianceCheckResponse> RunComplianceSyncAsync(ComplianceCheckRequest request)
    {
        var payload = new
        {
            document_ids = request.DocumentIds,
            question_ids = request.QuestionIds
        };

        return await PostAsync<ComplianceCheckResponse>("api/compliance/check", payload)
               ?? new ComplianceCheckResponse { Error = "No response from API" };
    }

    public async Task<AsyncJobResponse> RunComplianceAsyncAsync(ComplianceCheckRequest request)
    {
        var payload = new
        {
            document_ids = request.DocumentIds,
            question_ids = request.QuestionIds
        };

        return await PostAsync<AsyncJobResponse>("api/compliance/check/async", payload)
               ?? new AsyncJobResponse { Status = "failed", Error = "No response from API" };
    }

    public async Task<AsyncJobResponse> GetJobStatusAsync(string jobId) =>
        await GetAsync<AsyncJobResponse>($"api/compliance/jobs/{jobId}")
        ?? new AsyncJobResponse { Status = "failed", Error = "Job not found" };

    public async Task<List<ComplianceHistoryItem>> GetComplianceHistoryAsync(int docId) =>
        await GetAsync<List<ComplianceHistoryItem>>($"api/compliance/history/{docId}") ?? new();

    public async Task<ComplianceCheckResponse?> GetCheckResultsAsync(int checkId) =>
        await GetAsync<ComplianceCheckResponse>($"api/compliance/results/{checkId}");

    public async Task<bool> DeleteCheckAsync(int checkId) =>
        await DeleteAsync($"api/compliance/checks/{checkId}");

    // ── Checklist ──────────────────────────────────────────────────

    public async Task<List<ChecklistQuestionModel>> GetQuestionsAsync(bool activeOnly = true) =>
        await GetAsync<List<ChecklistQuestionModel>>(
            $"api/checklist/questions?active_only={activeOnly.ToString().ToLower()}") ?? new();

    public async Task<ChecklistQuestionModel?> CreateQuestionAsync(ChecklistQuestionModel q)
    {
        var payload = new
        {
            id = q.Id, section = q.Section, subsection = q.Subsection,
            question = q.Question, status_type = q.StatusType,
            weight = q.Weight, reference = q.Reference
        };
        var result = await PostAsync<JObject>("api/checklist/questions", payload);
        return result?["question"]?.ToObject<ChecklistQuestionModel>();
    }

    public async Task<ChecklistQuestionModel?> UpdateQuestionAsync(ChecklistQuestionModel q)
    {
        try
        {
            var payload = new
            {
                section = q.Section, subsection = q.Subsection,
                question = q.Question, status_type = q.StatusType,
                weight = q.Weight, reference = q.Reference
            };
            var req = new HttpRequestMessage(HttpMethod.Put, $"api/checklist/questions/{q.Id}")
            {
                Content = Json(payload)
            };
            var resp = await _http.SendAsync(req);
            var raw = await resp.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<JObject>(raw);
            return result?["question"]?.ToObject<ChecklistQuestionModel>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "UpdateQuestion failed for {Id}", q.Id);
            return null;
        }
    }

    public async Task<bool> DeleteQuestionAsync(string qid) =>
        await DeleteAsync($"api/checklist/questions/{qid}");

    public async Task<bool> ToggleQuestionAsync(string qid, bool active)
    {
        var result = await PostAsync<JObject>(
            $"api/checklist/questions/{qid}/toggle", new { active });
        return result != null;
    }

    public async Task<ChecklistStats> GetChecklistStatsAsync() =>
        await GetAsync<ChecklistStats>("api/checklist/stats") ?? new();

    // ── Admin ──────────────────────────────────────────────────────

    public async Task<bool> WipeDatabaseAsync()
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "api/admin/wipe")
            {
                Content = Json(new { })
            };
            req.Headers.TryAddWithoutValidation("X-Confirm-Wipe", "true");
            var resp = await _http.SendAsync(req);
            return resp.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "WipeDatabase failed");
            return false;
        }
    }
}
