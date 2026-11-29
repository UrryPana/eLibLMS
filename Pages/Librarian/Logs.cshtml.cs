using System.Text;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Librarian;

public class LogsModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IAuditService _auditService;

    public LogsModel(LibraryDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public List<AuditLog> Logs { get; set; } = new();
    public List<string> Actors { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Actor { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? StartDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? EndDate { get; set; }

    public async Task OnGetAsync()
    {
        var allLogs = await _auditService.GetLogsAsync(Category, 300);
        Actors = allLogs
            .Select(l => l.ActorUser?.Username ?? "System")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(a => a)
            .ToList();

        IEnumerable<AuditLog> filtered = allLogs;

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var q = Search.Trim();
            filtered = filtered.Where(l =>
                (l.Description?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (l.ActorUser?.Username?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                l.ActionCategory.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(Actor))
        {
            filtered = filtered.Where(l => string.Equals(l.ActorUser?.Username ?? "System", Actor, StringComparison.OrdinalIgnoreCase));
        }

        if (StartDate.HasValue)
        {
            var start = StartDate.Value.Date;
            filtered = filtered.Where(l => l.Timestamp.Date >= start);
        }

        if (EndDate.HasValue)
        {
            var end = EndDate.Value.Date;
            filtered = filtered.Where(l => l.Timestamp.Date <= end);
        }

        Logs = filtered.ToList();
    }

    public async Task<IActionResult> OnGetExportCsvAsync(string? category)
    {
        var logs = await _auditService.GetLogsAsync(category, 1000);

        var builder = new StringBuilder();
        builder.AppendLine("LogId,TimestampUtc,ActorUsername,ActionCategory,Description");

        foreach (var log in logs)
        {
            string actor = log.ActorUser?.Username ?? "System";
            string desc = log.Description.Replace("\"", "\"\"");
            builder.AppendLine($"{log.LogId},\"{log.Timestamp:yyyy-MM-dd HH:mm:ss}\",\"{actor}\",\"{log.ActionCategory}\",\"{desc}\"");
        }

        byte[] bytes = Encoding.UTF8.GetBytes(builder.ToString());
        return File(bytes, "text/csv", $"Circulation_Logs_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv");
    }
}
