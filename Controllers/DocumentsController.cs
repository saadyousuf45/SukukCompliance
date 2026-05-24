using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SukukCompliance.Models;
using SukukCompliance.Services;

namespace SukukCompliance.Controllers;

public class DocumentsController : Controller
{
    private readonly IApiService _api;

    public DocumentsController(IApiService api) => _api = api;

    // GET /Documents
    public async Task<IActionResult> Index()
    {
        var docs = await _api.ListDocumentsAsync();
        return View(docs);
    }

    // GET /Documents/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var detail = await _api.GetDocumentAsync(id);
        return View(detail);
    }

    // POST /Documents/Upload
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(100 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Please select a file to upload.";
            return RedirectToAction(nameof(Index));
        }

        using var stream = file.OpenReadStream();
        var result = await _api.UploadDocumentAsync(stream, file.FileName);

        if (!string.IsNullOrEmpty(result.Error))
        {
            TempData["Error"] = $"Upload failed: {result.Error}";
        }
        else
        {
            TempData["Success"] = $"'{result.Filename}' uploaded successfully — {result.ChunkCount} chunks indexed.";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST /Documents/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _api.DeleteDocumentAsync(id);
        TempData[ok ? "Success" : "Error"] = ok
            ? "Document deleted successfully."
            : "Failed to delete document.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Documents/Chat/5
    public async Task<IActionResult> Chat(int id)
    {
        var doc = await _api.ListDocumentsAsync();
        var selected = doc.FirstOrDefault(d => d.Id == id);
        if (selected == null) return NotFound();

        // Load history from session
        var historyJson = HttpContext.Session.GetString($"chat_history_{id}");
        var history = string.IsNullOrEmpty(historyJson)
            ? new List<ChatHistoryItem>()
            : JsonConvert.DeserializeObject<List<ChatHistoryItem>>(historyJson)
              ?? new List<ChatHistoryItem>();

        return View(new ChatViewModel { Document = selected, History = history });
    }

    // POST /Documents/SendMessage
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendMessage(int documentId, string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return RedirectToAction(nameof(Chat), new { id = documentId });

        // Load session history
        var sessionKey = $"chat_history_{documentId}";
        var historyJson = HttpContext.Session.GetString(sessionKey);
        var history = string.IsNullOrEmpty(historyJson)
            ? new List<ChatHistoryItem>()
            : JsonConvert.DeserializeObject<List<ChatHistoryItem>>(historyJson)
              ?? new List<ChatHistoryItem>();

        var request = new ChatRequest
        {
            DocumentId = documentId,
            Query = query,
            History = history
        };

        var response = await _api.ChatAsync(request);

        // Append to history
        history.Add(new ChatHistoryItem { Role = "user", Content = query });
        history.Add(new ChatHistoryItem { Role = "assistant", Content = response.Answer });

        // Keep last 20 turns to avoid session bloat
        if (history.Count > 40) history = history.TakeLast(40).ToList();

        HttpContext.Session.SetString(sessionKey, JsonConvert.SerializeObject(history));

        return RedirectToAction(nameof(Chat), new { id = documentId });
    }

    // POST /Documents/ClearChat
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearChat(int documentId)
    {
        HttpContext.Session.Remove($"chat_history_{documentId}");
        return RedirectToAction(nameof(Chat), new { id = documentId });
    }
}
