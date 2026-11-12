namespace eLibrary.Models;

public static class TransactionStatuses
{
    public const string Pending = "Pending";
    public const string Borrowed = "Borrowed";
    public const string Returned = "Returned";
    public const string Overdue = "Overdue";
    public const string Cancelled = "Cancelled";
}

public class BorrowTransaction
{
    public int TransactionId { get; set; }
    public int BookId { get; set; }
    public int UserId { get; set; }
    public int? ProcessedByLibrarianId { get; set; }
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    public DateTime? BorrowDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string Status { get; set; } = TransactionStatuses.Pending;
    public decimal FineAmount { get; set; } = 0.00m;
    public bool FineWaived { get; set; } = false;

    // Navigation
    public Book Book { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? ProcessedByLibrarian { get; set; }
}
