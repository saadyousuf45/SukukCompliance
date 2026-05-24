using Microsoft.AspNetCore.Mvc;
using SukukCompliance.Services;

namespace SukukCompliance.Controllers;

public class HomeController : Controller
{
    private readonly IApiService _api;

    public HomeController(IApiService api) => _api = api;

    public async Task<IActionResult> Index()
    {
        var health = await _api.GetHealthAsync();
        var docs = await _api.ListDocumentsAsync();
        var stats = await _api.GetChecklistStatsAsync();

        ViewBag.Health = health;
        ViewBag.DocumentCount = docs.Count;
        ViewBag.ChecklistStats = stats;

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
