using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Librarian;

public class CirculationModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly ICirculationService _circulationService;
    private readonly IAuditService _auditService;

    public CirculationModel(LibraryDbContext context, ICirculationService circulationService, IAuditService auditService)
    {
        _context = context;
        _circulationService = circulationService;
        _auditService = auditService;
    }

    [BindProperty(SupportsGet = true)]
    public string? PatronQuery { get; set; }

    public User? SelectedStudent { get; set; }
    public List<User> Patrons { get; set; } = new();
    public List<BorrowTransaction> ActiveLoans { get; set; } = new();
    public List<BorrowTransaction> PendingHolds { get; set; } = new();
    public List<Book> AvailableBooks { get; set; } = new();
    public decimal TotalFine { get; set; }
    public int MaxBorrowLimit { get; set; } = 3;

    public async Task OnGetAsync()
    {
        // System Settings
        var maxLimitSetting = await _context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.SettingKey == SettingKeys.MaxBooksPerStudent);
        if (maxLimitSetting != null && int.TryParse(maxLimitSetting.SettingValue, out int limit))
        {
            MaxBorrowLimit = limit;
        }

        AvailableBooks = await _context.Books
            .AsNoTracking()
            .Where(b => !b.IsDeleted && b.AvailableCopies > 0)
            .OrderBy(b => b.Title)
            .ToListAsync();

        Patrons = await _context.Users
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.Role == "Student")
            .OrderBy(u => u.FullName)
            .ToListAsync();

        if (string.IsNullOrWhiteSpace(PatronQuery)) return;

        string query = PatronQuery.Trim();
        bool isNumericId = int.TryParse(query, out int userId);

        SelectedStudent = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => !u.IsDeleted && (
                u.UserUuid == query ||
                u.Username.ToLower() == query.ToLower() ||
                (isNumericId && u.UserId == userId)
            ));

        if (SelectedStudent == null)
        {
            TempData["ErrorMessage"] = $"No patron found matching '{query}'.";
            return;
        }

        var allTransactions = await _context.BorrowTransactions
            .AsNoTracking()
            .Include(t => t.Book)
            .Where(t => t.UserId == SelectedStudent.UserId)
            .OrderByDescending(t => t.RequestDate)
            .ToListAsync();

        PendingHolds = allTransactions.Where(t => t.Status == TransactionStatuses.Pending).ToList();
        ActiveLoans = allTransactions.Where(t => t.Status == TransactionStatuses.Borrowed || t.Status == TransactionStatuses.Overdue).ToList();

        TotalFine = 0;
        foreach (var loan in ActiveLoans)
        {
            if (loan.DueDate.HasValue && loan.DueDate.Value < DateTime.UtcNow)
            {
                loan.FineAmount = await _circulationService.CalculateOverdueFineAsync(loan);
                TotalFine += loan.FineAmount;
            }
        }
    }

    public async Task<IActionResult> OnPostDirectCheckoutAsync(int studentId, int bookId, DateTime? customDueDate, string? patronQuery)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.CheckoutBookAsync(librarianId, studentId, bookId, null, customDueDate);

        if (result.Success)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;

        return RedirectToPage("./Circulation", new { PatronQuery = patronQuery });
    }

    public async Task<IActionResult> OnPostApproveHoldAsync(int holdTransactionId, int studentId, int bookId, string? patronQuery)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.CheckoutBookAsync(librarianId, studentId, bookId, holdTransactionId);

        if (result.Success)
            TempData["SuccessMessage"] = "Hold approved and book checked out to student!";
        else
            TempData["ErrorMessage"] = result.Message;

        return RedirectToPage("./Circulation", new { PatronQuery = patronQuery });
    }

    public async Task<IActionResult> OnPostCancelHoldAsync(int transactionId, string? patronQuery)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.CancelHoldAsync(librarianId, transactionId, isLibrarian: true);

        if (result.Success)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;

        return RedirectToPage("./Circulation", new { PatronQuery = patronQuery });
    }

    public async Task<IActionResult> OnPostReturnBookAsync(int transactionId, bool waiveFine, string? reason, string? patronQuery)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.ReturnBookAsync(librarianId, transactionId, waiveFine, reason);

        if (result.Success)
        {
            string msg = waiveFine ? $"Book returned. Overdue fine of ${result.FineAmount:F2} was waived." : $"Book returned successfully. Fine: ${result.FineAmount:F2}.";
            TempData["SuccessMessage"] = msg;
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        return RedirectToPage("./Circulation", new { PatronQuery = patronQuery });
    }

    public async Task<IActionResult> OnPostRenewAsync(int transactionId, string? patronQuery)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.RenewBookAsync(librarianId, transactionId, isLibrarian: true);

        if (result.Success)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;

        return RedirectToPage("./Circulation", new { PatronQuery = patronQuery });
    }
}
