using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Student;

public class CatalogModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly ICirculationService _circulationService;

    public CatalogModel(LibraryDbContext context, ICirculationService circulationService)
    {
        _context = context;
        _circulationService = circulationService;
    }

    public List<Book> Books { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public HashSet<int> UserBookHolds { get; set; } = new();
    public int ActiveBorrowCount { get; set; }
    public int MaxBorrowLimit { get; set; } = 3;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // System Settings
        var maxLimitSetting = await _context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.SettingKey == SettingKeys.MaxBooksPerStudent);
        if (maxLimitSetting != null && int.TryParse(maxLimitSetting.SettingValue, out int limit))
        {
            MaxBorrowLimit = limit;
        }

        // Student's active requests
        var activeLoans = await _context.BorrowTransactions
            .AsNoTracking()
            .Where(t => t.UserId == studentId && (t.Status == TransactionStatuses.Borrowed || t.Status == TransactionStatuses.Pending || t.Status == TransactionStatuses.Overdue))
            .ToListAsync();

        ActiveBorrowCount = activeLoans.Count;
        UserBookHolds = activeLoans.Select(t => t.BookId).ToHashSet();

        // Categories
        Categories = await _context.Books
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .Select(b => b.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        // Books Query with AsNoTracking
        var query = _context.Books
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            string term = Search.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(term)
                                  || b.Author.ToLower().Contains(term)
                                  || (b.ISBN != null && b.ISBN.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(Category))
        {
            query = query.Where(b => b.Category == Category);
        }

        Books = await query.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<IActionResult> OnPostRequestHoldAsync(int bookId)
    {
        int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.RequestHoldAsync(studentId, bookId);

        if (result.Success)
        {
            TempData["SuccessMessage"] = "Reservation confirmed! Please visit the circulation counter to pick up your book.";
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        return RedirectToPage("./Catalog", new { Search, Category });
    }
}
