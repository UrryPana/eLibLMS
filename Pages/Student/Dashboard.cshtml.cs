using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Student;

public class DashboardModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IQrCodeService _qrCodeService;
    private readonly ICirculationService _circulationService;

    public DashboardModel(LibraryDbContext context, IQrCodeService qrCodeService, ICirculationService circulationService)
    {
        _context = context;
        _qrCodeService = qrCodeService;
        _circulationService = circulationService;
    }

    public User CurrentUser { get; set; } = null!;
    public string QrCodeBase64 { get; set; } = string.Empty;
    public List<BorrowTransaction> ActiveLoans { get; set; } = new();
    public List<BorrowTransaction> PendingHolds { get; set; } = new();
    public List<BorrowTransaction> PastHistory { get; set; } = new();
    public decimal TotalUnpaidFines { get; set; }
    public int MaxBorrowLimit { get; set; } = 3;

    public async Task<IActionResult> OnGetAsync()
    {
        int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == studentId);
        if (user == null) return RedirectToPage("/Account/Login");
        CurrentUser = user;

        // Generate Scannable Digital Card QR code
        QrCodeBase64 = _qrCodeService.GenerateQrCodeBase64(user.UserUuid);

        // System Settings
        var maxLimitSetting = await _context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.SettingKey == SettingKeys.MaxBooksPerStudent);
        if (maxLimitSetting != null && int.TryParse(maxLimitSetting.SettingValue, out int limit))
        {
            MaxBorrowLimit = limit;
        }

        // Transactions
        var allTransactions = await _context.BorrowTransactions
            .AsNoTracking()
            .Include(t => t.Book)
            .Where(t => t.UserId == studentId)
            .OrderByDescending(t => t.RequestDate)
            .ToListAsync();

        PendingHolds = allTransactions.Where(t => t.Status == TransactionStatuses.Pending).ToList();
        ActiveLoans = allTransactions.Where(t => t.Status == TransactionStatuses.Borrowed || t.Status == TransactionStatuses.Overdue).ToList();
        PastHistory = allTransactions.Where(t => t.Status == TransactionStatuses.Returned || t.Status == TransactionStatuses.Cancelled).ToList();

        // Calculate dynamic overdue fines
        TotalUnpaidFines = 0;
        foreach (var loan in ActiveLoans)
        {
            if (loan.DueDate.HasValue && loan.DueDate.Value < DateTime.UtcNow)
            {
                loan.FineAmount = await _circulationService.CalculateOverdueFineAsync(loan);
                TotalUnpaidFines += loan.FineAmount;
            }
        }

        return Page();
    }

    public async Task<IActionResult> OnPostRenewAsync(int transactionId)
    {
        int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.RenewBookAsync(studentId, transactionId, isLibrarian: false);

        if (result.Success)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;

        return RedirectToPage("./Dashboard");
    }

    public async Task<IActionResult> OnPostCancelHoldAsync(int transactionId)
    {
        int studentId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _circulationService.CancelHoldAsync(studentId, transactionId, isLibrarian: false);

        if (result.Success)
            TempData["SuccessMessage"] = result.Message;
        else
            TempData["ErrorMessage"] = result.Message;

        return RedirectToPage("./Dashboard");
    }
}
