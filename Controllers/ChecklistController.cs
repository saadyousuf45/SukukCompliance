using Microsoft.AspNetCore.Mvc;
using SukukCompliance.Models;
using SukukCompliance.Services;

namespace SukukCompliance.Controllers;

public class ChecklistController : Controller
{
    private readonly IApiService _api;

    public ChecklistController(IApiService api) => _api = api;

    // GET /Checklist
    public async Task<IActionResult> Index(bool activeOnly = false)
    {
        var questions = await _api.GetQuestionsAsync(activeOnly);
        var stats = await _api.GetChecklistStatsAsync();

        ViewBag.Stats = stats;
        ViewBag.ActiveOnly = activeOnly;
        return View(questions);
    }

    // GET /Checklist/Create
    public IActionResult Create() => View("Edit", new ChecklistQuestionModel());

    // POST /Checklist/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ChecklistQuestionModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _api.CreateQuestionAsync(model);
        if (result == null)
        {
            ModelState.AddModelError("", "Failed to create question. Check the ID format (e.g. A1, B12).");
            return View(model);
        }

        TempData["Success"] = $"Question '{result.Id}' created successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Checklist/Edit/A1
    public async Task<IActionResult> Edit(string id)
    {
        var questions = await _api.GetQuestionsAsync(activeOnly: false);
        var question = questions.FirstOrDefault(q => q.Id == id);
        if (question == null) return NotFound();
        return View(question);
    }

    // POST /Checklist/Edit/A1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, ChecklistQuestionModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return View(model);

        var result = await _api.UpdateQuestionAsync(model);
        if (result == null)
        {
            ModelState.AddModelError("", "Failed to update question.");
            return View(model);
        }

        TempData["Success"] = $"Question '{id}' updated.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Checklist/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var ok = await _api.DeleteQuestionAsync(id);
        TempData[ok ? "Success" : "Error"] = ok
            ? $"Question '{id}' deleted."
            : $"Failed to delete question '{id}'.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Checklist/Toggle
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(string id, bool active)
    {
        await _api.ToggleQuestionAsync(id, active);
        return RedirectToAction(nameof(Index));
    }
}
