using eLibrary.Data;
using eLibrary.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Admin;

public class DashboardModel : PageModel
{
    private readonly LibraryDbContext _context;

    public DashboardModel(LibraryDbContext context)
    {
        _context = context;
    }

    public int TotalBooks { get; set; }
    public int AvailableCopies { get; set; }
    public int ActiveLoansCount { get; set; }
    public int ReturnedCount { get; set; }
    public int OverdueCount { get; set; }
    public int PendingHoldsCount { get; set; }
    public int TotalUsers { get; set; }
    public int TotalStudents { get; set; }
    public int TotalLibrarians { get; set; }
    public long DatabaseSizeKb { get; set; }
    public int TotalLogsCount { get; set; }

    public async Task OnGetAsync()
    {
        // EF Core Read-Only queries with .AsNoTracking()
        TotalBooks = await _context.Books.AsNoTracking().Where(b => !b.IsDeleted).CountAsync();
        AvailableCopies = await _context.Books.AsNoTracking().Where(b => !b.IsDeleted).SumAsync(b => (int?)b.AvailableCopies) ?? 0;

        ActiveLoansCount = await _context.BorrowTransactions.AsNoTracking().CountAsync(t => t.Status == TransactionStatuses.Borrowed);
        ReturnedCount = await _context.BorrowTransactions.AsNoTracking().CountAsync(t => t.Status == TransactionStatuses.Returned);
        OverdueCount = await _context.BorrowTransactions.AsNoTracking().CountAsync(t => t.Status == TransactionStatuses.Overdue);
        PendingHoldsCount = await _context.BorrowTransactions.AsNoTracking().CountAsync(t => t.Status == TransactionStatuses.Pending);

        TotalUsers = await _context.Users.AsNoTracking().Where(u => !u.IsDeleted).CountAsync();
        TotalStudents = await _context.Users.AsNoTracking().Where(u => !u.IsDeleted && u.Role == Roles.Student).CountAsync();
        TotalLibrarians = await _context.Users.AsNoTracking().Where(u => !u.IsDeleted && u.Role == Roles.Librarian).CountAsync();

        TotalLogsCount = await _context.AuditLogs.AsNoTracking().CountAsync();

        // Calculate database file size
        try
        {
            var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "library.db");
            if (System.IO.File.Exists(dbPath))
            {
                var fileInfo = new FileInfo(dbPath);
                DatabaseSizeKb = fileInfo.Length / 1024;
            }
        }
        catch
        {
            DatabaseSizeKb = 0;
        }
    }
}
