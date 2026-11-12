using eLibrary.Data;
using eLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Services;

public interface ICirculationService
{
    Task<(bool Success, string Message, BorrowTransaction? Transaction)> RequestHoldAsync(int studentId, int bookId);
    Task<(bool Success, string Message, BorrowTransaction? Transaction)> CheckoutBookAsync(int librarianId, int studentId, int bookId, int? holdTransactionId = null, DateTime? manualDueDate = null);
    Task<(bool Success, string Message, decimal FineAmount)> ReturnBookAsync(int librarianId, int transactionId, bool waiveFine = false, string? reason = null);
    Task<(bool Success, string Message)> RenewBookAsync(int userId, int transactionId, bool isLibrarian = false);
    Task<(bool Success, string Message)> CancelHoldAsync(int userId, int transactionId, bool isLibrarian = false);
    Task<decimal> CalculateOverdueFineAsync(BorrowTransaction transaction);
    Task<int> RefreshOverdueStatusesAsync();
}

public class CirculationService : ICirculationService
{
    private readonly LibraryDbContext _context;
    private readonly IAuditService _auditService;

    public CirculationService(LibraryDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    private async Task<int> GetSettingIntAsync(string key, int defaultValue)
    {
        var setting = await _context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.SettingKey == key);
        return setting != null && int.TryParse(setting.SettingValue, out int val) ? val : defaultValue;
    }

    private async Task<decimal> GetSettingDecimalAsync(string key, decimal defaultValue)
    {
        var setting = await _context.SystemSettings.AsNoTracking().FirstOrDefaultAsync(s => s.SettingKey == key);
        return setting != null && decimal.TryParse(setting.SettingValue, out decimal val) ? val : defaultValue;
    }

    public async Task<(bool Success, string Message, BorrowTransaction? Transaction)> RequestHoldAsync(int studentId, int bookId)
    {
        var student = await _context.Users.FirstOrDefaultAsync(u => u.UserId == studentId && !u.IsDeleted);
        if (student == null || student.Status != UserStatuses.Active)
            return (false, "Student account is not active or not found.", null);

        var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == bookId && !b.IsDeleted);
        if (book == null)
            return (false, "Book not found.", null);

        if (book.AvailableCopies <= 0)
            return (false, "Book is currently out of stock.", null);

        // Check student limit
        int maxBooks = await GetSettingIntAsync(SettingKeys.MaxBooksPerStudent, 3);
        int currentActiveCount = await _context.BorrowTransactions
            .CountAsync(t => t.UserId == studentId && (t.Status == TransactionStatuses.Borrowed || t.Status == TransactionStatuses.Pending || t.Status == TransactionStatuses.Overdue));

        if (currentActiveCount >= maxBooks)
            return (false, $"Student has reached the maximum borrowing limit of {maxBooks} books.", null);

        // Check if student already has a pending or active borrow on this book
        bool alreadyHasBook = await _context.BorrowTransactions
            .AnyAsync(t => t.UserId == studentId && t.BookId == bookId && (t.Status == TransactionStatuses.Borrowed || t.Status == TransactionStatuses.Pending || t.Status == TransactionStatuses.Overdue));

        if (alreadyHasBook)
            return (false, "You already have an active hold or borrowed copy of this book.", null);

        var transaction = new BorrowTransaction
        {
            BookId = bookId,
            UserId = studentId,
            Status = TransactionStatuses.Pending,
            RequestDate = DateTime.UtcNow
        };

        _context.BorrowTransactions.Add(transaction);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(studentId, ActionCategories.Circulation, $"Hold requested for book '{book.Title}' (ID: {book.BookId}) by student {student.Username}");

        return (true, "Hold request placed successfully.", transaction);
    }

    public async Task<(bool Success, string Message, BorrowTransaction? Transaction)> CheckoutBookAsync(
        int librarianId, int studentId, int bookId, int? holdTransactionId = null, DateTime? manualDueDate = null)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var student = await _context.Users.FirstOrDefaultAsync(u => u.UserId == studentId && !u.IsDeleted);
            if (student == null || student.Status != UserStatuses.Active)
                return (false, "Student account is inactive or not found.", null);

            var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == bookId && !b.IsDeleted);
            if (book == null)
                return (false, "Book not found.", null);

            BorrowTransaction? transaction = null;

            if (holdTransactionId.HasValue)
            {
                transaction = await _context.BorrowTransactions
                    .FirstOrDefaultAsync(t => t.TransactionId == holdTransactionId.Value && t.UserId == studentId && t.BookId == bookId);

                if (transaction == null || transaction.Status != TransactionStatuses.Pending)
                    return (false, "Hold reservation not found or is no longer pending.", null);
            }
            else
            {
                // New direct checkout: verify limit
                int maxBooks = await GetSettingIntAsync(SettingKeys.MaxBooksPerStudent, 3);
                int activeCount = await _context.BorrowTransactions
                    .CountAsync(t => t.UserId == studentId && (t.Status == TransactionStatuses.Borrowed || t.Status == TransactionStatuses.Overdue));

                if (activeCount >= maxBooks)
                    return (false, $"Student has reached the maximum borrowing limit of {maxBooks} books.", null);

                transaction = new BorrowTransaction
                {
                    BookId = bookId,
                    UserId = studentId,
                    RequestDate = DateTime.UtcNow
                };
                _context.BorrowTransactions.Add(transaction);
            }

            if (book.AvailableCopies <= 0)
                return (false, "Book copies are not available for checkout.", null);

            book.AvailableCopies -= 1;

            int borrowDays = await GetSettingIntAsync(SettingKeys.MaxBorrowDays, 14);
            var now = DateTime.UtcNow;

            transaction.ProcessedByLibrarianId = librarianId;
            transaction.BorrowDate = now;
            transaction.DueDate = manualDueDate ?? now.AddDays(borrowDays);
            transaction.Status = TransactionStatuses.Borrowed;

            await _context.SaveChangesAsync();

            await _auditService.LogAsync(
                librarianId,
                ActionCategories.Circulation,
                $"Book '{book.Title}' (ID: {book.BookId}) checked out to {student.Username}. Due date: {transaction.DueDate:yyyy-MM-dd}");

            await tx.CommitAsync();
            return (true, "Book successfully checked out.", transaction);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Checkout failed: {ex.Message}", null);
        }
    }

    public async Task<(bool Success, string Message, decimal FineAmount)> ReturnBookAsync(
        int librarianId, int transactionId, bool waiveFine = false, string? reason = null)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var transaction = await _context.BorrowTransactions
                .Include(t => t.Book)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

            if (transaction == null)
                return (false, "Transaction not found.", 0);

            if (transaction.Status != TransactionStatuses.Borrowed && transaction.Status != TransactionStatuses.Overdue)
                return (false, $"Cannot return a transaction with status '{transaction.Status}'.", 0);

            var now = DateTime.UtcNow;
            transaction.ReturnDate = now;
            transaction.Status = TransactionStatuses.Returned;
            transaction.ProcessedByLibrarianId = librarianId;

            // Calculate overdue fine
            decimal fine = await CalculateOverdueFineAsync(transaction);
            transaction.FineAmount = fine;
            transaction.FineWaived = waiveFine;

            // Return book copy
            if (transaction.Book != null)
            {
                transaction.Book.AvailableCopies = Math.Min(transaction.Book.TotalCopies, transaction.Book.AvailableCopies + 1);
            }

            await _context.SaveChangesAsync();

            string auditDesc = $"Book '{transaction.Book?.Title}' returned by {transaction.User?.Username}. Fine: ${fine:F2}. Waived: {waiveFine}. Reason: {reason ?? "N/A"}";
            await _auditService.LogAsync(librarianId, ActionCategories.Circulation, auditDesc);

            await tx.CommitAsync();
            return (true, "Book returned successfully.", fine);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Return failed: {ex.Message}", 0);
        }
    }

    public async Task<(bool Success, string Message)> RenewBookAsync(int userId, int transactionId, bool isLibrarian = false)
    {
        var transaction = await _context.BorrowTransactions
            .Include(t => t.Book)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

        if (transaction == null)
            return (false, "Transaction not found.");

        if (!isLibrarian && transaction.UserId != userId)
            return (false, "Unauthorized action.");

        if (transaction.Status != TransactionStatuses.Borrowed)
            return (false, "Only active borrowed books can be renewed.");

        int borrowDays = await GetSettingIntAsync(SettingKeys.MaxBorrowDays, 14);
        DateTime baseDate = transaction.DueDate.HasValue && transaction.DueDate.Value > DateTime.UtcNow
            ? transaction.DueDate.Value
            : DateTime.UtcNow;

        transaction.DueDate = baseDate.AddDays(borrowDays);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            userId,
            ActionCategories.Circulation,
            $"Renewal approved for transaction #{transaction.TransactionId} ('{transaction.Book?.Title}'). New Due: {transaction.DueDate:yyyy-MM-dd}");

        return (true, $"Book renewed successfully until {transaction.DueDate:MMM dd, yyyy}.");
    }

    public async Task<(bool Success, string Message)> CancelHoldAsync(int userId, int transactionId, bool isLibrarian = false)
    {
        var transaction = await _context.BorrowTransactions
            .Include(t => t.Book)
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

        if (transaction == null)
            return (false, "Hold transaction not found.");

        if (!isLibrarian && transaction.UserId != userId)
            return (false, "Unauthorized action.");

        if (transaction.Status != TransactionStatuses.Pending)
            return (false, "Only pending holds can be cancelled.");

        transaction.Status = TransactionStatuses.Cancelled;
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(
            userId,
            ActionCategories.Circulation,
            $"Hold cancelled for transaction #{transaction.TransactionId} ('{transaction.Book?.Title}')");

        return (true, "Hold reservation cancelled.");
    }

    public async Task<decimal> CalculateOverdueFineAsync(BorrowTransaction transaction)
    {
        if (!transaction.DueDate.HasValue) return 0;

        DateTime compareDate = transaction.ReturnDate ?? DateTime.UtcNow;
        if (compareDate <= transaction.DueDate.Value) return 0;

        int daysOverdue = (int)Math.Ceiling((compareDate - transaction.DueDate.Value).TotalDays);
        if (daysOverdue <= 0) return 0;

        decimal rate = await GetSettingDecimalAsync(SettingKeys.DailyFineRate, 5.00m);
        return daysOverdue * rate;
    }

    public async Task<int> RefreshOverdueStatusesAsync()
    {
        var now = DateTime.UtcNow;
        var overdueItems = await _context.BorrowTransactions
            .Where(t => t.Status == TransactionStatuses.Borrowed && t.DueDate.HasValue && t.DueDate.Value < now)
            .ToListAsync();

        decimal rate = await GetSettingDecimalAsync(SettingKeys.DailyFineRate, 5.00m);
        foreach (var item in overdueItems)
        {
            item.Status = TransactionStatuses.Overdue;
            int daysOverdue = (int)Math.Ceiling((now - item.DueDate!.Value).TotalDays);
            item.FineAmount = daysOverdue * rate;
        }

        if (overdueItems.Count > 0)
        {
            await _context.SaveChangesAsync();
        }

        return overdueItems.Count;
    }
}
