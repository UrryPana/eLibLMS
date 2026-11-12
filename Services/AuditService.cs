using eLibrary.Data;
using eLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Services;

public interface IAuditService
{
    Task LogAsync(int? actorUserId, string actionCategory, string description);
    Task<List<AuditLog>> GetLogsAsync(string? category = null, int limit = 200);
}

public class AuditService : IAuditService
{
    private readonly LibraryDbContext _context;

    public AuditService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task LogAsync(int? actorUserId, string actionCategory, string description)
    {
        var log = new AuditLog
        {
            ActorUserId = actorUserId,
            ActionCategory = actionCategory,
            Description = description,
            Timestamp = DateTime.UtcNow
        };

        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditLog>> GetLogsAsync(string? category = null, int limit = 200)
    {
        var query = _context.AuditLogs
            .AsNoTracking()
            .Include(l => l.ActorUser)
            .OrderByDescending(l => l.Timestamp)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(l => l.ActionCategory == category);
        }

        return await query.Take(limit).ToListAsync();
    }
}
