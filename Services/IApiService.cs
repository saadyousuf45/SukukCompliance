using SukukCompliance.Models;

namespace SukukCompliance.Services;

public interface IApiService
{
    // Health
    Task<Dictionary<string, object?>> GetHealthAsync();

    // Documents
    Task<UploadResult> UploadDocumentAsync(Stream fileStream, string fileName);
    Task<List<DocumentSummary>> ListDocumentsAsync();
    Task<DocumentDetail> GetDocumentAsync(int docId);
    Task<bool> DeleteDocumentAsync(int docId);

    // Chat
    Task<ChatResponse> ChatAsync(ChatRequest request);

    // Compliance
    Task<ComplianceCheckResponse> RunComplianceSyncAsync(ComplianceCheckRequest request);
    Task<AsyncJobResponse> RunComplianceAsyncAsync(ComplianceCheckRequest request);
    Task<AsyncJobResponse> GetJobStatusAsync(string jobId);
    Task<List<ComplianceHistoryItem>> GetComplianceHistoryAsync(int docId);
    Task<ComplianceCheckResponse?> GetCheckResultsAsync(int checkId);
    Task<bool> DeleteCheckAsync(int checkId);

    // Checklist
    Task<List<ChecklistQuestionModel>> GetQuestionsAsync(bool activeOnly = true);
    Task<ChecklistQuestionModel?> CreateQuestionAsync(ChecklistQuestionModel question);
    Task<ChecklistQuestionModel?> UpdateQuestionAsync(ChecklistQuestionModel question);
    Task<bool> DeleteQuestionAsync(string qid);
    Task<bool> ToggleQuestionAsync(string qid, bool active);
    Task<ChecklistStats> GetChecklistStatsAsync();

    // Admin
    Task<bool> WipeDatabaseAsync();
}
