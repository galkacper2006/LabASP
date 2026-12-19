using lab_app.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace lab_app.Areas.Gravity.Controllers;

[Area("Gravity")]
public class ReportsController : Controller
{
    private readonly PublisherReportRepository _repository;

    public ReportsController(PublisherReportRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search = null, int top = 20)
    {
        top = Math.Clamp(top, 1, 100);

        var stats = await _repository.GetStatsAsync(search, top);

        ViewBag.Search = search;
        ViewBag.Top = top;

        return View(stats);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Merge(int fromId, int toId)
    {
        try
        {
            int moved = await _repository.MergePublishersAsync(fromId, toId);

            TempData["Success"] =
                $"Scalono wydawców. Przeniesiono {moved} książek.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (SqliteException)
        {
            TempData["Error"] = "Błąd bazy danych podczas scalania.";
        }

        return RedirectToAction(nameof(Index));
    }
}