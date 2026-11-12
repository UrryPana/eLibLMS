using System.Text;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Admin;

public class AuditLogsModel : PageModel
{
    private readonly IAuditService _auditService;

    public AuditLogsModel(IAuditService auditService)
    {
        _auditService = auditService;
    }

    public List<AuditLog> Logs { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        Logs = await _auditService.GetLogsAsync(Category, 500);
    }

    public async Task<IActionResult> OnGetExportCsvAsync(string? category)
    {
        var logs = await _auditService.GetLogsAsync(category, 5000);

        var builder = new StringBuilder();
        builder.AppendLine("LogId,TimestampUtc,ActorUsername,ActorRole,ActionCategory,Description");

        foreach (var log in logs)
        {
            string actor = log.ActorUser?.Username ?? "System";
            string role = log.ActorUser?.Role ?? "System";
            string desc = log.Description.Replace("\"", "\"\"");
            builder.AppendLine($"{log.LogId},\"{log.Timestamp:yyyy-MM-dd HH:mm:ss}\",\"{actor}\",\"{role}\",\"{log.ActionCategory}\",\"{desc}\"");
        }

        byte[] bytes = Encoding.UTF8.GetBytes(builder.ToString());
        return File(bytes, "text/csv", $"Master_AuditLogs_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv");
    }
}
