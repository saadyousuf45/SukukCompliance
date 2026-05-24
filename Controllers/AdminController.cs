using Microsoft.AspNetCore.Mvc;
using SukukCompliance.Services;

namespace SukukCompliance.Controllers;

public class AdminController : Controller
{
    private readonly IApiService _api;

    public AdminController(IApiService api) => _api = api;

    // GET /Admin
    public async Task<IActionResult> Index()
    {
        var health = await _api.GetHealthAsync();
        ViewBag.Health = health;
        return View();
    }

    // GET /Admin/HealthJson (AJAX endpoint for sidebar health indicator)
    [HttpGet]
    public async Task<IActionResult> HealthJson()
    {
        var health = await _api.GetHealthAsync();
        return Json(health);
    }

    // POST /Admin/Wipe
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Wipe(string confirm)
    {
        if (confirm != "WIPE")
        {
            TempData["Error"] = "You must type WIPE to confirm this action.";
            return RedirectToAction(nameof(Index));
        }

        var ok = await _api.WipeDatabaseAsync();
        TempData[ok ? "Success" : "Error"] = ok
            ? "All data has been wiped successfully."
            : "Wipe failed. Check the API logs.";

        return RedirectToAction(nameof(Index));
    }
}
