using Microsoft.AspNetCore.Mvc;
using SukukCompliance.Models;
using SukukCompliance.Services;

namespace SukukCompliance.Controllers;

public class ComplianceController : Controller
{
    private readonly IApiService _api;

    public ComplianceController(IApiService api) => _api = api;

    // GET /Compliance
    public async Task<IActionResult> Index()
    {
        var docs = await _api.ListDocumentsAsync();
        var questions = await _api.GetQuestionsAsync(activeOnly: true);

        return View(new RunComplianceViewModel
        {
            Documents = docs,
            Questions = questions
        });
    }

    // POST /Compliance/RunAsync
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RunAsync(List<int> documentIds, List<string>? questionIds)
    {
        if (!documentIds.Any())
        {
            TempData["Error"] = "Please select at least one document.";
            return RedirectToAction(nameof(Index));
        }

        var request = new ComplianceCheckRequest
        {
            DocumentIds = documentIds,
            QuestionIds = questionIds?.Any() == true ? questionIds : null
        };

        var job = await _api.RunComplianceAsyncAsync(request);

        if (string.IsNullOrEmpty(job.JobId))
        {
            TempData["Error"] = "Failed to start compliance check.";
            return RedirectToAction(nameof(Index));
        }

        // Poll page will handle the rest
        return RedirectToAction(nameof(Poll), new { jobId = job.JobId });
    }

    // GET /Compliance/Poll?jobId=xxx
    public IActionResult Poll(string jobId)
    {
        ViewBag.JobId = jobId;
        return View();
    }

    // GET /Compliance/JobStatus?jobId=xxx  (AJAX endpoint)
    [HttpGet]
    public async Task<IActionResult> JobStatus(string jobId)
    {
        var status = await _api.GetJobStatusAsync(jobId);
        return Json(status);
    }

    // GET /Compliance/Results/5
    public async Task<IActionResult> Results(int id)
    {
        var result = await _api.GetCheckResultsAsync(id);
        if (result == null) return NotFound();
        return View(result);
    }

    // GET /Compliance/History/5
    public async Task<IActionResult> History(int docId)
    {
        var docs = await _api.ListDocumentsAsync();
        var selected = docs.FirstOrDefault(d => d.Id == docId);

        var history = await _api.GetComplianceHistoryAsync(docId);

        ViewBag.Document = selected;
        return View(history);
    }

    // POST /Compliance/DeleteCheck
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCheck(int checkId, int docId)
    {
        var ok = await _api.DeleteCheckAsync(checkId);
        TempData[ok ? "Success" : "Error"] = ok
            ? "Check deleted."
            : "Failed to delete check.";
        return RedirectToAction(nameof(History), new { docId });
    }
}
