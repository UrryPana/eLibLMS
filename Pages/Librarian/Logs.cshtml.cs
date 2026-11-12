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

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        Logs = await _auditService.GetLogsAsync(Category, 300);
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
