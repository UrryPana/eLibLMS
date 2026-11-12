namespace eLibrary.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Librarian = "Librarian";
    public const string Student = "Student";
}

public static class UserStatuses
{
    public const string Active = "Active";
    public const string Inactive = "Inactive";
}

public class User
{
    public int UserId { get; set; }
    public string UserUuid { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Student;
    public string Status { get; set; } = UserStatuses.Active;
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
    public ICollection<BorrowTransaction> ProcessedTransactions { get; set; } = new List<BorrowTransaction>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
