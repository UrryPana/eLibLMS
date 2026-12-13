This file is a merged representation of the entire codebase, combined into a single document by Repomix.

# File Summary

## Purpose
This file contains a packed representation of the entire repository's contents.
It is designed to be easily consumable by AI systems for analysis, code review,
or other automated processes.

## File Format
The content is organized as follows:
1. This summary section
2. Repository information
3. Directory structure
4. Repository files (if enabled)
5. Multiple file entries, each consisting of:
  a. A header with the file path (## File: path/to/file)
  b. The full contents of the file in a code block

## Usage Guidelines
- This file should be treated as read-only. Any changes should be made to the
  original repository files, not this packed version.
- When processing this file, use the file path to distinguish
  between different files in the repository.
- Be aware that this file may contain sensitive information. Handle it with
  the same level of security as you would the original repository.

## Notes
- Some files may have been excluded based on .gitignore rules and Repomix's configuration
- Binary files are not included in this packed representation. Please refer to the Repository Structure section for a complete list of file paths, including binary files
- Files matching patterns in .gitignore are excluded
- Files matching default ignore patterns are excluded
- Files are sorted by Git change count (files with more changes are at the bottom)

# Directory Structure
```
Data/
  DbInitializer.cs
  LibraryDbContext.cs
Models/
  AuditLog.cs
  Book.cs
  BorrowTransaction.cs
  SystemSetting.cs
  User.cs
Pages/
  Account/
    AccessDenied.cshtml
    AccessDenied.cshtml.cs
    Login.cshtml
    Login.cshtml.cs
    Logout.cshtml
    Logout.cshtml.cs
    Register.cshtml
    Register.cshtml.cs
  Admin/
    AuditLogs.cshtml
    AuditLogs.cshtml.cs
    Dashboard.cshtml
    Dashboard.cshtml.cs
    Settings.cshtml
    Settings.cshtml.cs
    Users.cshtml
    Users.cshtml.cs
  Librarian/
    Books.cshtml
    Books.cshtml.cs
    Circulation.cshtml
    Circulation.cshtml.cs
    Logs.cshtml
    Logs.cshtml.cs
    Students.cshtml
    Students.cshtml.cs
  Shared/
    _Layout.cshtml
    _Layout.cshtml.css
    _ValidationScriptsPartial.cshtml
  Student/
    Catalog.cshtml
    Catalog.cshtml.cs
    Dashboard.cshtml
    Dashboard.cshtml.cs
  _ViewImports.cshtml
  _ViewStart.cshtml
  Error.cshtml
  Error.cshtml.cs
  Index.cshtml
  Index.cshtml.cs
  Privacy.cshtml
  Privacy.cshtml.cs
Properties/
  launchSettings.json
Services/
  AuditService.cs
  CirculationService.cs
  PasswordHasher.cs
  QrCodeService.cs
Styles/
  input.css
wwwroot/
  css/
    output.css
    site.css
  js/
    confirm-modal.js
    sidebar.js
    site.js
    theme.js
  favicon.ico
.gitignore
appsettings.json
eLibrary.csproj
library.db
package.json
Program.cs
README.md
```

# Files

## File: Data/DbInitializer.cs
```csharp
using eLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(LibraryDbContext context, Services.IPasswordHasher passwordHasher)
    {
        await context.Database.EnsureCreatedAsync();

        // 1. Seed System Settings
        if (!await context.SystemSettings.AnyAsync())
        {
            context.SystemSettings.AddRange(
                new SystemSetting { SettingKey = SettingKeys.MaxBorrowDays, SettingValue = "14", Description = "Maximum loan duration in days" },
                new SystemSetting { SettingKey = SettingKeys.MaxBooksPerStudent, SettingValue = "3", Description = "Maximum concurrent checked out/pending books per student" },
                new SystemSetting { SettingKey = SettingKeys.DailyFineRate, SettingValue = "5.00", Description = "Overdue fine amount in currency units per day" }
            );
            await context.SaveChangesAsync();
        }

        // 2. Seed Users
        if (!await context.Users.AnyAsync())
        {
            var adminUser = new User
            {
                UserUuid = "USR-ADM-0001",
                Username = "admin",
                PasswordHash = passwordHasher.HashPassword("Admin123!"),
                FullName = "System Administrator",
                Email = "admin@elibrary.local",
                Role = Roles.Admin,
                Status = UserStatuses.Active,
                CreatedAt = DateTime.UtcNow
            };

            var librarianUser = new User
            {
                UserUuid = "USR-LIB-0001",
                Username = "librarian",
                PasswordHash = passwordHasher.HashPassword("Lib123!"),
                FullName = "Alice Librarian",
                Email = "librarian@elibrary.local",
                Role = Roles.Librarian,
                Status = UserStatuses.Active,
                CreatedAt = DateTime.UtcNow
            };

            var studentUser = new User
            {
                UserUuid = "STU-88219-X9",
                Username = "student",
                PasswordHash = passwordHasher.HashPassword("Student123!"),
                FullName = "John Doe",
                Email = "johndoe@student.university.edu",
                Role = Roles.Student,
                Status = UserStatuses.Active,
                CreatedAt = DateTime.UtcNow
            };

            var studentUser2 = new User
            {
                UserUuid = "STU-77412-B3",
                Username = "emily",
                PasswordHash = passwordHasher.HashPassword("Student123!"),
                FullName = "Emily Clark",
                Email = "emily.clark@student.university.edu",
                Role = Roles.Student,
                Status = UserStatuses.Active,
                CreatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(adminUser, librarianUser, studentUser, studentUser2);
            await context.SaveChangesAsync();
        }

        // 3. Seed Books
        if (!await context.Books.AnyAsync())
        {
            var books = new List<Book>
            {
                new Book
                {
                    ISBN = "978-0132350884",
                    Title = "Clean Code: A Handbook of Agile Software Craftsmanship",
                    Author = "Robert C. Martin",
                    Category = "Computer Science",
                    Publisher = "Prentice Hall",
                    PublishYear = 2008,
                    TotalCopies = 5,
                    AvailableCopies = 4,
                    ShelfLocation = "Aisle 3, Rack B"
                },
                new Book
                {
                    ISBN = "978-0201633610",
                    Title = "Design Patterns: Elements of Reusable Object-Oriented Software",
                    Author = "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides",
                    Category = "Computer Science",
                    Publisher = "Addison-Wesley",
                    PublishYear = 1994,
                    TotalCopies = 3,
                    AvailableCopies = 2,
                    ShelfLocation = "Aisle 3, Rack A"
                },
                new Book
                {
                    ISBN = "978-0131103627",
                    Title = "The C Programming Language (2nd Edition)",
                    Author = "Brian W. Kernighan, Dennis M. Ritchie",
                    Category = "Computer Science",
                    Publisher = "Prentice Hall",
                    PublishYear = 1988,
                    TotalCopies = 4,
                    AvailableCopies = 4,
                    ShelfLocation = "Aisle 2, Rack C"
                },
                new Book
                {
                    ISBN = "978-0596007126",
                    Title = "Head First Design Patterns",
                    Author = "Eric Freeman, Elisabeth Robson",
                    Category = "Software Engineering",
                    Publisher = "O'Reilly Media",
                    PublishYear = 2004,
                    TotalCopies = 4,
                    AvailableCopies = 3,
                    ShelfLocation = "Aisle 4, Rack D"
                },
                new Book
                {
                    ISBN = "978-0321125217",
                    Title = "Domain-Driven Design: Tackling Complexity in the Heart of Software",
                    Author = "Eric Evans",
                    Category = "Software Engineering",
                    Publisher = "Addison-Wesley",
                    PublishYear = 2003,
                    TotalCopies = 2,
                    AvailableCopies = 2,
                    ShelfLocation = "Aisle 4, Rack B"
                },
                new Book
                {
                    ISBN = "978-0140449136",
                    Title = "The Odyssey",
                    Author = "Homer",
                    Category = "Literature & Classics",
                    Publisher = "Penguin Classics",
                    PublishYear = 2003,
                    TotalCopies = 6,
                    AvailableCopies = 6,
                    ShelfLocation = "Aisle 1, Rack A"
                },
                new Book
                {
                    ISBN = "978-0061120084",
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    Category = "Literature & Classics",
                    Publisher = "Harper Perennial",
                    PublishYear = 2006,
                    TotalCopies = 5,
                    AvailableCopies = 5,
                    ShelfLocation = "Aisle 1, Rack C"
                },
                new Book
                {
                    ISBN = "978-0307474278",
                    Title = "The Da Vinci Code",
                    Author = "Dan Brown",
                    Category = "Fiction & Mystery",
                    Publisher = "Anchor",
                    PublishYear = 2009,
                    TotalCopies = 3,
                    AvailableCopies = 0,
                    ShelfLocation = "Aisle 2, Rack A"
                }
            };

            context.Books.AddRange(books);
            await context.SaveChangesAsync();

            // 4. Seed Dummy Transactions
            var student = await context.Users.FirstAsync(u => u.Username == "student");
            var librarian = await context.Users.FirstAsync(u => u.Username == "librarian");
            var bookCleanCode = await context.Books.FirstAsync(b => b.ISBN == "978-0132350884");
            var bookPatterns = await context.Books.FirstAsync(b => b.ISBN == "978-0201633610");
            var bookDaVinci = await context.Books.FirstAsync(b => b.ISBN == "978-0307474278");

            var pastReturnedLoan = new BorrowTransaction
            {
                BookId = bookCleanCode.BookId,
                UserId = student.UserId,
                ProcessedByLibrarianId = librarian.UserId,
                RequestDate = DateTime.UtcNow.AddDays(-30),
                BorrowDate = DateTime.UtcNow.AddDays(-29),
                DueDate = DateTime.UtcNow.AddDays(-15),
                ReturnDate = DateTime.UtcNow.AddDays(-16),
                Status = TransactionStatuses.Returned,
                FineAmount = 0
            };

            var activeLoan = new BorrowTransaction
            {
                BookId = bookCleanCode.BookId,
                UserId = student.UserId,
                ProcessedByLibrarianId = librarian.UserId,
                RequestDate = DateTime.UtcNow.AddDays(-5),
                BorrowDate = DateTime.UtcNow.AddDays(-5),
                DueDate = DateTime.UtcNow.AddDays(9),
                Status = TransactionStatuses.Borrowed,
                FineAmount = 0
            };

            var pendingHold = new BorrowTransaction
            {
                BookId = bookPatterns.BookId,
                UserId = student.UserId,
                RequestDate = DateTime.UtcNow.AddHours(-3),
                Status = TransactionStatuses.Pending
            };

            var overdueLoan = new BorrowTransaction
            {
                BookId = bookDaVinci.BookId,
                UserId = student.UserId,
                ProcessedByLibrarianId = librarian.UserId,
                RequestDate = DateTime.UtcNow.AddDays(-20),
                BorrowDate = DateTime.UtcNow.AddDays(-20),
                DueDate = DateTime.UtcNow.AddDays(-6),
                Status = TransactionStatuses.Overdue,
                FineAmount = 30.00m // 6 days * $5
            };

            context.BorrowTransactions.AddRange(pastReturnedLoan, activeLoan, pendingHold, overdueLoan);

            // Seed initial audit log
            context.AuditLogs.AddRange(
                new AuditLog
                {
                    ActorUserId = librarian.UserId,
                    ActionCategory = ActionCategories.Circulation,
                    Description = "Issued 'Clean Code' to student (ID: 3)",
                    Timestamp = DateTime.UtcNow.AddDays(-5)
                },
                new AuditLog
                {
                    ActorUserId = student.UserId,
                    ActionCategory = ActionCategories.Circulation,
                    Description = "Hold requested for book 'Design Patterns' by student",
                    Timestamp = DateTime.UtcNow.AddHours(-3)
                }
            );

            await context.SaveChangesAsync();
        }
    }
}
```

## File: Data/LibraryDbContext.cs
```csharp
using Microsoft.EntityFrameworkCore;
using eLibrary.Models;

namespace eLibrary.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<BorrowTransaction> BorrowTransactions => Set<BorrowTransaction>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.HasIndex(e => e.UserUuid).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.Role).IsRequired();
            entity.Property(e => e.Status).HasDefaultValue("Active");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // Books
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.BookId);
            entity.HasIndex(e => e.Title).HasDatabaseName("idx_books_title");
            entity.HasIndex(e => e.ISBN).IsUnique().HasDatabaseName("idx_books_isbn");

            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.Author).IsRequired();
            entity.Property(e => e.Category).IsRequired();
            entity.Property(e => e.TotalCopies).HasDefaultValue(1);
            entity.Property(e => e.AvailableCopies).HasDefaultValue(1);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        // BorrowTransactions
        modelBuilder.Entity<BorrowTransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.Property(e => e.Status).HasDefaultValue("Pending");
            entity.Property(e => e.FineAmount).HasDefaultValue(0.00m);
            entity.Property(e => e.FineWaived).HasDefaultValue(false);
            entity.Property(e => e.RequestDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Book)
                .WithMany(b => b.BorrowTransactions)
                .HasForeignKey(e => e.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.User)
                .WithMany(u => u.BorrowTransactions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ProcessedByLibrarian)
                .WithMany(u => u.ProcessedTransactions)
                .HasForeignKey(e => e.ProcessedByLibrarianId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // SystemSettings
        modelBuilder.Entity<SystemSetting>(entity =>
        {
            entity.HasKey(e => e.SettingKey);
        });

        // AuditLogs
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.LogId);
            entity.Property(e => e.Timestamp).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.ActorUser)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(e => e.ActorUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
```

## File: Models/AuditLog.cs
```csharp
namespace eLibrary.Models;

public static class ActionCategories
{
    public const string Security = "SECURITY";
    public const string Catalog = "CATALOG";
    public const string Circulation = "CIRCULATION";
    public const string UserMgmt = "USER_MGMT";
    public const string Config = "CONFIG";
}

public class AuditLog
{
    public int LogId { get; set; }
    public int? ActorUserId { get; set; }
    public string ActionCategory { get; set; } = ActionCategories.Circulation;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Navigation
    public User? ActorUser { get; set; }
}
```

## File: Models/Book.cs
```csharp
namespace eLibrary.Models;

public class Book
{
    public int BookId { get; set; }
    public string? ISBN { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public int TotalCopies { get; set; } = 1;
    public int AvailableCopies { get; set; } = 1;
    public string? ShelfLocation { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
}
```

## File: Models/BorrowTransaction.cs
```csharp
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
```

## File: Models/SystemSetting.cs
```csharp
namespace eLibrary.Models;

public class SystemSetting
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public static class SettingKeys
{
    public const string MaxBorrowDays = "MaxBorrowDays";
    public const string MaxBooksPerStudent = "MaxBooksPerStudent";
    public const string DailyFineRate = "DailyFineRate";
}
```

## File: Models/User.cs
```csharp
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
```

## File: Pages/Account/AccessDenied.cshtml
```razor
@page
@model eLibrary.Pages.Account.AccessDeniedModel
@{
    ViewData["Title"] = "Access Denied";
}

<div class="max-w-md mx-auto my-12 text-center bg-white p-8 rounded-2xl shadow-sm border border-slate-200">
    <div class="w-16 h-16 bg-rose-100 text-rose-600 rounded-full flex items-center justify-center mx-auto mb-4">
        <svg class="w-8 h-8" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"></path>
        </svg>
    </div>
    <h1 class="text-2xl font-bold text-slate-900">Access Restricted</h1>
    <p class="text-slate-600 text-sm mt-2">You do not have the required role permissions to view this resource.</p>
    <div class="mt-6">
        <a asp-page="/Index" class="inline-block px-4 py-2 bg-indigo-600 text-white rounded-lg text-sm font-semibold hover:bg-indigo-700 transition">Return to Home</a>
    </div>
</div>
```

## File: Pages/Account/AccessDenied.cshtml.cs
```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eLibrary.Pages.Account;

public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
    }
}
```

## File: Pages/Account/Login.cshtml.cs
```csharp
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Account;

public class LoginModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _auditService;

    public LoginModel(LibraryDbContext context, IPasswordHasher passwordHasher, IAuditService auditService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _auditService = auditService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole(Roles.Admin)) return RedirectToPage("/Admin/Dashboard");
            if (User.IsInRole(Roles.Librarian)) return RedirectToPage("/Librarian/Circulation");
            return RedirectToPage("/Student/Dashboard");
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid) return Page();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == Input.Username && !u.IsDeleted);

        if (user == null || !_passwordHasher.VerifyPassword(Input.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return Page();
        }

        if (user.Status != UserStatuses.Active)
        {
            ModelState.AddModelError(string.Empty, "This account is inactive. Please contact the librarian.");
            return Page();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("FullName", user.FullName),
            new Claim("UserUuid", user.UserUuid)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        await _auditService.LogAsync(user.UserId, ActionCategories.Security, $"User '{user.Username}' signed in successfully.");

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return user.Role switch
        {
            Roles.Admin => RedirectToPage("/Admin/Dashboard"),
            Roles.Librarian => RedirectToPage("/Librarian/Circulation"),
            _ => RedirectToPage("/Student/Dashboard")
        };
    }
}
```

## File: Pages/Account/Logout.cshtml
```razor
@page
@model eLibrary.Pages.Account.LogoutModel
@{
    ViewData["Title"] = "Sign Out";
}

<div class="max-w-md mx-auto my-8 bg-white p-8 rounded-2xl shadow-sm border border-slate-200 text-center">
    <h2 class="text-2xl font-bold text-slate-900 mb-4">Signing out...</h2>
    <p class="text-slate-500">Please wait while we sign you out.</p>
</div>
```

## File: Pages/Account/Logout.cshtml.cs
```csharp
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eLibrary.Pages.Account;

public class LogoutModel : PageModel
{
    public async Task<IActionResult> OnPostAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnGetAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToPage("/Index");
    }
}
```

## File: Pages/Admin/Dashboard.cshtml.cs
```csharp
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
```

## File: Pages/Admin/Settings.cshtml
```razor
@page
@model eLibrary.Pages.Admin.SettingsModel
@{
    ViewData["Title"] = "Global System Settings";
}

<div class="max-w-4xl mx-auto space-y-6">
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Global System Configuration</h1>
            <p class="text-sm text-slate-500 mt-1">Configure library borrowing limits, loan durations, and daily overdue penalty rates.</p>
        </div>
    </div>

    <div class="bg-white p-6 sm:p-8 rounded-3xl border border-slate-200 shadow-sm">
        <form method="post" class="space-y-6">
            <div class="space-y-6">
                @for (int i = 0; i < Model.SettingsList.Count; i++)
                {
                    <input type="hidden" name="SettingsList[@i].SettingKey" value="@Model.SettingsList[i].SettingKey" />
                    <input type="hidden" name="SettingsList[@i].Description" value="@Model.SettingsList[i].Description" />

                    <div class="p-4 rounded-2xl bg-slate-50 border border-slate-200 flex flex-col sm:flex-row sm:items-center justify-between gap-4">
                        <div>
                            <div class="font-bold text-slate-900 text-sm font-mono">@Model.SettingsList[i].SettingKey</div>
                            <div class="text-xs text-slate-500 mt-0.5">@Model.SettingsList[i].Description</div>
                        </div>

                        <div class="sm:w-48">
                            <input type="text" name="SettingsList[@i].SettingValue" value="@Model.SettingsList[i].SettingValue" required 
                                   class="w-full px-3.5 py-2 rounded-xl border border-slate-300 text-sm font-semibold focus:outline-none focus:ring-2 focus:ring-indigo-500 text-right" />
                        </div>
                    </div>
                }
            </div>

            <div class="pt-4 border-t border-slate-100 flex justify-end">
                <button type="submit" class="px-6 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white font-semibold text-sm rounded-xl transition shadow-sm">
                    Save System Settings
                </button>
            </div>
        </form>
    </div>
</div>
```

## File: Pages/Admin/Settings.cshtml.cs
```csharp
using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Admin;

public class SettingsModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IAuditService _auditService;

    public SettingsModel(LibraryDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    [BindProperty]
    public List<SystemSetting> SettingsList { get; set; } = new();

    public async Task OnGetAsync()
    {
        SettingsList = await _context.SystemSettings
            .AsNoTracking()
            .OrderBy(s => s.SettingKey)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        foreach (var item in SettingsList)
        {
            var setting = await _context.SystemSettings.FirstOrDefaultAsync(s => s.SettingKey == item.SettingKey);
            if (setting != null)
            {
                setting.SettingValue = item.SettingValue.Trim();
            }
        }

        await _context.SaveChangesAsync();
        await _auditService.LogAsync(adminId, ActionCategories.Config, "Admin updated global system settings.");

        TempData["SuccessMessage"] = "System configuration settings updated successfully!";
        return RedirectToPage("./Settings");
    }
}
```

## File: Pages/Admin/Users.cshtml.cs
```csharp
using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Admin;

public class UsersModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _auditService;

    public UsersModel(LibraryDbContext context, IPasswordHasher passwordHasher, IAuditService auditService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _auditService = auditService;
    }

    public List<User> Users { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Role { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool ShowDeleted { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Users
            .AsNoTracking()
            .AsQueryable();

        if (!ShowDeleted)
        {
            query = query.Where(u => !u.IsDeleted);
        }

        if (!string.IsNullOrWhiteSpace(Role))
        {
            query = query.Where(u => u.Role == Role);
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            string term = Search.Trim().ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(term)
                                  || u.Username.ToLower().Contains(term)
                                  || u.Email.ToLower().Contains(term)
                                  || u.UserUuid.ToLower().Contains(term));
        }

        Users = await query.OrderBy(u => u.FullName).ToListAsync();
    }

    public async Task<IActionResult> OnPostSaveUserAsync(int userId, string fullName, string username, string email, string role, string status, string? password)
    {
        int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (userId == 0)
        {
            // Create user
            if (await _context.Users.AnyAsync(u => u.Username.ToLower() == username.Trim().ToLower()))
            {
                TempData["ErrorMessage"] = "Username already exists.";
                return RedirectToPage("./Users");
            }

            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == email.Trim().ToLower()))
            {
                TempData["ErrorMessage"] = "Email already exists.";
                return RedirectToPage("./Users");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                TempData["ErrorMessage"] = "Password is required for new accounts.";
                return RedirectToPage("./Users");
            }

            string prefix = role switch { Roles.Admin => "ADM", Roles.Librarian => "LIB", _ => "STU" };
            var newUser = new User
            {
                UserUuid = $"USR-{prefix}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                FullName = fullName.Trim(),
                Username = username.Trim(),
                Email = email.Trim(),
                Role = role,
                Status = status,
                PasswordHash = _passwordHasher.HashPassword(password),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(adminId, ActionCategories.UserMgmt, $"Admin created {role} account '{newUser.Username}' ({newUser.UserUuid})");
            TempData["SuccessMessage"] = $"User '{newUser.FullName}' created successfully.";
        }
        else
        {
            // Edit user
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToPage("./Users");
            }

            existing.FullName = fullName.Trim();
            existing.Username = username.Trim();
            existing.Email = email.Trim();
            existing.Role = role;
            existing.Status = status;

            if (!string.IsNullOrWhiteSpace(password))
            {
                existing.PasswordHash = _passwordHasher.HashPassword(password);
            }

            await _context.SaveChangesAsync();

            await _auditService.LogAsync(adminId, ActionCategories.UserMgmt, $"Admin updated user #{existing.UserId} '{existing.Username}'");
            TempData["SuccessMessage"] = $"User '{existing.FullName}' updated successfully.";
        }

        return RedirectToPage("./Users", new { Search, Role, ShowDeleted });
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(int userId)
    {
        int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

        if (user != null)
        {
            user.Status = user.Status == UserStatuses.Active ? UserStatuses.Inactive : UserStatuses.Active;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(adminId, ActionCategories.UserMgmt, $"Toggled status of user #{user.UserId} to '{user.Status}'");
            TempData["SuccessMessage"] = $"User '{user.Username}' status changed to {user.Status}.";
        }

        return RedirectToPage("./Users", new { Search, Role, ShowDeleted });
    }

    public async Task<IActionResult> OnPostSoftDeleteAsync(int userId)
    {
        int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (userId == adminId)
        {
            TempData["ErrorMessage"] = "You cannot delete your own active administrator account.";
            return RedirectToPage("./Users");
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user != null)
        {
            user.IsDeleted = true;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(adminId, ActionCategories.UserMgmt, $"Soft deleted user #{user.UserId} '{user.Username}'");
            TempData["SuccessMessage"] = $"User '{user.Username}' soft-deleted.";
        }

        return RedirectToPage("./Users", new { Search, Role, ShowDeleted });
    }

    public async Task<IActionResult> OnPostRestoreAsync(int userId)
    {
        int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

        if (user != null)
        {
            user.IsDeleted = false;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(adminId, ActionCategories.UserMgmt, $"Restored soft-deleted user #{user.UserId} '{user.Username}'");
            TempData["SuccessMessage"] = $"User '{user.Username}' restored successfully.";
        }

        return RedirectToPage("./Users", new { Search, Role, ShowDeleted });
    }
}
```

## File: Pages/Librarian/Books.cshtml.cs
```csharp
using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Librarian;

public class BooksModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IAuditService _auditService;

    public BooksModel(LibraryDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public List<Book> Books { get; set; } = new();
    public List<string> Categories { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    [BindProperty]
    public Book Book { get; set; } = new();

    public async Task OnGetAsync()
    {
        Categories = await _context.Books
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .Select(b => b.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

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

    public async Task<IActionResult> OnPostSaveBookAsync()
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (Book.BookId == 0)
        {
            // Add new
            Book.CreatedAt = DateTime.UtcNow;
            _context.Books.Add(Book);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(librarianId, ActionCategories.Catalog, $"Added new book '{Book.Title}' (ISBN: {Book.ISBN})");
            TempData["SuccessMessage"] = $"Book '{Book.Title}' successfully added!";
        }
        else
        {
            // Update
            var existing = await _context.Books.FirstOrDefaultAsync(b => b.BookId == Book.BookId);
            if (existing == null)
            {
                TempData["ErrorMessage"] = "Book not found.";
                return RedirectToPage("./Books");
            }

            existing.Title = Book.Title;
            existing.Author = Book.Author;
            existing.Category = Book.Category;
            existing.ISBN = Book.ISBN;
            existing.ShelfLocation = Book.ShelfLocation;
            existing.TotalCopies = Book.TotalCopies;
            existing.AvailableCopies = Book.AvailableCopies;
            existing.Publisher = Book.Publisher;
            existing.PublishYear = Book.PublishYear;

            await _context.SaveChangesAsync();

            await _auditService.LogAsync(librarianId, ActionCategories.Catalog, $"Updated book #{existing.BookId} '{existing.Title}'");
            TempData["SuccessMessage"] = $"Book '{existing.Title}' updated successfully!";
        }

        return RedirectToPage("./Books", new { Search, Category });
    }

    public async Task<IActionResult> OnPostDeleteBookAsync(int bookId)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var book = await _context.Books.FirstOrDefaultAsync(b => b.BookId == bookId);

        if (book != null)
        {
            book.IsDeleted = true;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(librarianId, ActionCategories.Catalog, $"Soft deleted book #{book.BookId} '{book.Title}'");
            TempData["SuccessMessage"] = $"Book '{book.Title}' soft-deleted from active catalog.";
        }

        return RedirectToPage("./Books", new { Search, Category });
    }
}
```

## File: Pages/Librarian/Students.cshtml.cs
```csharp
using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Librarian;

public class StudentsModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _auditService;

    public StudentsModel(LibraryDbContext context, IPasswordHasher passwordHasher, IAuditService auditService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _auditService = auditService;
    }

    public List<User> Students { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Users
            .AsNoTracking()
            .Include(u => u.BorrowTransactions)
            .Where(u => u.Role == Roles.Student && !u.IsDeleted)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            string term = Search.Trim().ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(term)
                                  || u.Username.ToLower().Contains(term)
                                  || u.Email.ToLower().Contains(term)
                                  || u.UserUuid.ToLower().Contains(term));
        }

        Students = await query.OrderBy(u => u.FullName).ToListAsync();
    }

    public async Task<IActionResult> OnPostCreateStudentAsync(string fullName, string username, string email, string password)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == username.Trim().ToLower()))
        {
            TempData["ErrorMessage"] = "Username already exists.";
            return RedirectToPage("./Students");
        }

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == email.Trim().ToLower()))
        {
            TempData["ErrorMessage"] = "Email already exists.";
            return RedirectToPage("./Students");
        }

        var student = new User
        {
            UserUuid = $"STU-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            Username = username.Trim(),
            PasswordHash = _passwordHasher.HashPassword(password),
            FullName = fullName.Trim(),
            Email = email.Trim(),
            Role = Roles.Student,
            Status = UserStatuses.Active,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(student);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(librarianId, ActionCategories.UserMgmt, $"Librarian registered walk-in patron '{student.Username}' ({student.UserUuid})");
        TempData["SuccessMessage"] = $"Patron '{student.FullName}' registered successfully with ID {student.UserUuid}.";

        return RedirectToPage("./Students");
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(int userId)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.Role == Roles.Student);

        if (user != null)
        {
            user.Status = user.Status == UserStatuses.Active ? UserStatuses.Inactive : UserStatuses.Active;
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(librarianId, ActionCategories.UserMgmt, $"Toggled patron status #{user.UserId} to '{user.Status}'");
            TempData["SuccessMessage"] = $"Patron '{user.FullName}' status changed to {user.Status}.";
        }

        return RedirectToPage("./Students", new { Search });
    }

    public async Task<IActionResult> OnPostResetPasswordAsync(int userId, string newPassword)
    {
        int librarianId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);

        if (user != null)
        {
            user.PasswordHash = _passwordHasher.HashPassword(newPassword);
            await _context.SaveChangesAsync();

            await _auditService.LogAsync(librarianId, ActionCategories.Security, $"Reset password for patron #{user.UserId} '{user.Username}'");
            TempData["SuccessMessage"] = $"Password for '{user.Username}' has been reset.";
        }

        return RedirectToPage("./Students", new { Search });
    }
}
```

## File: Pages/Shared/_Layout.cshtml.css
```css
/* Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
for details on configuring this project to bundle and minify static web assets. */

a.navbar-brand {
  white-space: normal;
  text-align: center;
  word-break: break-all;
}

a {
  color: #0077cc;
}

.btn-primary {
  color: #fff;
  background-color: #1b6ec2;
  border-color: #1861ac;
}

.nav-pills .nav-link.active, .nav-pills .show > .nav-link {
  color: #fff;
  background-color: #1b6ec2;
  border-color: #1861ac;
}

.border-top {
  border-top: 1px solid #e5e5e5;
}
.border-bottom {
  border-bottom: 1px solid #e5e5e5;
}

.box-shadow {
  box-shadow: 0 .25rem .75rem rgba(0, 0, 0, .05);
}

button.accept-policy {
  font-size: 1rem;
  line-height: inherit;
}

.footer {
  position: absolute;
  bottom: 0;
  width: 100%;
  white-space: nowrap;
  line-height: 60px;
}
```

## File: Pages/Shared/_ValidationScriptsPartial.cshtml
```razor
<script src="~/lib/jquery-validation/dist/jquery.validate.min.js"></script>
<script src="~/lib/jquery-validation-unobtrusive/dist/jquery.validate.unobtrusive.min.js"></script>
```

## File: Pages/Student/Catalog.cshtml.cs
```csharp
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
```

## File: Pages/Student/Dashboard.cshtml.cs
```csharp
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
```

## File: Pages/_ViewImports.cshtml
```razor
@using eLibrary
@using eLibrary.Models
@namespace eLibrary.Pages
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

## File: Pages/_ViewStart.cshtml
```razor
@{
    Layout = "_Layout";
}
```

## File: Pages/Error.cshtml
```razor
@page
@model ErrorModel
@{
    ViewData["Title"] = "Error";
}

<h1 class="text-danger">Error.</h1>
<h2 class="text-danger">An error occurred while processing your request.</h2>

@if (Model.ShowRequestId)
{
    <p>
        <strong>Request ID:</strong> <code>@Model.RequestId</code>
    </p>
}

<h3>Development Mode</h3>
<p>
    Swapping to the <strong>Development</strong> environment displays detailed information about the error that occurred.
</p>
<p>
    <strong>The Development environment shouldn't be enabled for deployed applications.</strong>
    It can result in displaying sensitive information from exceptions to end users.
    For local debugging, enable the <strong>Development</strong> environment by setting the <strong>ASPNETCORE_ENVIRONMENT</strong> environment variable to <strong>Development</strong>
    and restarting the app.
</p>
```

## File: Pages/Error.cshtml.cs
```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eLibrary.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public void OnGet()
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
    }
}
```

## File: Pages/Index.cshtml.cs
```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eLibrary.Pages;

public class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}
```

## File: Pages/Privacy.cshtml.cs
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace eLibrary.Pages;

public class PrivacyModel : PageModel
{
    public void OnGet()
    {
    }
}
```

## File: Properties/launchSettings.json
```json
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "http://localhost:5182",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "https://localhost:7154;http://localhost:5182",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## File: Services/AuditService.cs
```csharp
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
```

## File: Services/CirculationService.cs
```csharp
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
```

## File: Services/PasswordHasher.cs
```csharp
using System.Security.Cryptography;
using System.Text;

namespace eLibrary.Services;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}

public class PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            iterations: 100_000,
            hashAlgorithm: HashAlgorithmName.SHA256,
            outputLength: 32);

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash) || !passwordHash.Contains('.'))
            return false;

        string[] parts = passwordHash.Split('.');
        if (parts.Length != 2) return false;

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expectedHash = Convert.FromBase64String(parts[1]);

        byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            iterations: 100_000,
            hashAlgorithm: HashAlgorithmName.SHA256,
            outputLength: 32);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
```

## File: Services/QrCodeService.cs
```csharp
using QRCoder;

namespace eLibrary.Services;

public interface IQrCodeService
{
    string GenerateQrCodeBase64(string payload);
}

public class QrCodeService : IQrCodeService
{
    public string GenerateQrCodeBase64(string payload)
    {
        if (string.IsNullOrWhiteSpace(payload)) return string.Empty;

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrCodeData);
        byte[] qrCodeBytes = qrCode.GetGraphic(20);
        return Convert.ToBase64String(qrCodeBytes);
    }
}
```

## File: wwwroot/css/site.css
```css
html {
  font-size: 14px;
}

@media (min-width: 768px) {
  html {
    font-size: 16px;
  }
}

.btn:focus, .btn:active:focus, .btn-link.nav-link:focus, .form-control:focus, .form-check-input:focus {
  box-shadow: 0 0 0 0.1rem white, 0 0 0 0.25rem #258cfb;
}

html {
  position: relative;
  min-height: 100%;
}

body {
  margin-bottom: 60px;
}

.form-floating > .form-control-plaintext::placeholder, .form-floating > .form-control::placeholder {
  color: var(--bs-secondary-color);
  text-align: end;
}

.form-floating > .form-control-plaintext:focus::placeholder, .form-floating > .form-control:focus::placeholder {
  text-align: start;
}
```

## File: wwwroot/js/confirm-modal.js
```javascript
// Global reusable confirmation modal for critical actions (add, update, delete, logout)
(function () {
    let pendingForm = null;
    let pendingAction = null;

    function getElements() {
        return {
            modal: document.getElementById('globalConfirmModal'),
            title: document.getElementById('globalConfirmTitle'),
            message: document.getElementById('globalConfirmMessage'),
            confirmBtn: document.getElementById('globalConfirmBtn'),
            cancelBtn: document.getElementById('globalConfirmCancelBtn'),
            backdrop: document.getElementById('globalConfirmBackdrop')
        };
    }

    function openModal({ title, message, confirmText, variant, onConfirm }) {
        const els = getElements();
        if (!els.modal) {
            if (window.confirm(message || 'Are you sure?')) {
                onConfirm();
            }
            return;
        }

        els.title.textContent = title || 'Confirm Action';
        els.message.textContent = message || 'Are you sure you want to proceed?';
        els.confirmBtn.textContent = confirmText || 'Confirm';

        els.confirmBtn.className = variant === 'danger'
            ? 'px-4 py-2 rounded-lg text-sm font-medium text-white bg-rose-600 hover:bg-rose-700 focus:outline-none focus:ring-2 focus:ring-rose-500 transition cursor-pointer'
            : 'px-4 py-2 rounded-lg text-sm font-medium text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-indigo-500 transition cursor-pointer';

        pendingAction = onConfirm;
        els.modal.classList.remove('hidden');
        els.modal.setAttribute('aria-hidden', 'false');
        els.confirmBtn.focus();
    }

    function closeModal() {
        const els = getElements();
        if (!els.modal) return;
        els.modal.classList.add('hidden');
        els.modal.setAttribute('aria-hidden', 'true');
        pendingForm = null;
        pendingAction = null;
    }

    document.addEventListener('DOMContentLoaded', () => {
        const els = getElements();
        if (!els.modal) return;

        els.confirmBtn.addEventListener('click', () => {
            const action = pendingAction;
            closeModal();
            if (typeof action === 'function') {
                action();
            }
        });

        els.cancelBtn.addEventListener('click', closeModal);
        els.backdrop.addEventListener('click', closeModal);

        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && !els.modal.classList.contains('hidden')) {
                closeModal();
            }
        });

        // Intercept any form with data-confirm attribute
        document.addEventListener('submit', (e) => {
            const form = e.target;
            if (!(form instanceof HTMLFormElement)) return;
            if (form.dataset.confirmed === 'true') {
                form.dataset.confirmed = 'false';
                return;
            }

            const submitter = e.submitter;
            const confirmMsg = submitter?.dataset?.confirm || form.dataset.confirm;
            if (!confirmMsg) return;

            e.preventDefault();
            const title = submitter?.dataset?.confirmTitle || form.dataset.confirmTitle || 'Confirm Action';
            const confirmText = submitter?.dataset?.confirmText || form.dataset.confirmText || 'Confirm';
            const variant = submitter?.dataset?.confirmVariant || form.dataset.confirmVariant || 'primary';

            openModal({
                title,
                message: confirmMsg,
                confirmText,
                variant,
                onConfirm: () => {
                    form.dataset.confirmed = 'true';
                    if (submitter && typeof form.requestSubmit === 'function') {
                        form.requestSubmit(submitter);
                    } else {
                        form.submit();
                    }
                }
            });
        });
    });

    window.eLibraryConfirm = openModal;
})();
```

## File: wwwroot/js/sidebar.js
```javascript
// Responsive Sidepanel: mobile drawer, desktop/tablet collapse, and bottom user menu
(function () {
    const COLLAPSE_KEY = 'sidebarCollapsed';

    document.addEventListener('DOMContentLoaded', () => {
        const sidebar = document.getElementById('sidebar');
        const overlay = document.getElementById('sidebarOverlay');
        const openBtn = document.getElementById('openSidebar');
        const closeBtn = document.getElementById('closeSidebar');
        const collapseBtn = document.getElementById('collapseSidebarBtn');
        const userMenuBtn = document.getElementById('userMenuBtn');
        const userMenu = document.getElementById('userMenu');

        if (!sidebar) return;

        // Mobile drawer
        function openMobileSidebar() {
            sidebar.classList.remove('-translate-x-full');
            overlay?.classList.remove('hidden');
            document.body.classList.add('overflow-hidden');
            openBtn?.setAttribute('aria-expanded', 'true');
            overlay?.setAttribute('aria-hidden', 'false');
        }

        function closeMobileSidebar() {
            sidebar.classList.add('-translate-x-full');
            overlay?.classList.add('hidden');
            document.body.classList.remove('overflow-hidden');
            openBtn?.setAttribute('aria-expanded', 'false');
            overlay?.setAttribute('aria-hidden', 'true');
        }

        openBtn?.addEventListener('click', openMobileSidebar);
        closeBtn?.addEventListener('click', closeMobileSidebar);
        overlay?.addEventListener('click', closeMobileSidebar);

        sidebar.querySelectorAll('a').forEach(link => {
            link.addEventListener('click', () => {
                if (window.innerWidth < 768) {
                    closeMobileSidebar();
                }
            });
        });

        // Desktop & Tablet collapsible state
        function setCollapsed(collapsed) {
            sidebar.classList.toggle('md:w-20', collapsed);
            sidebar.classList.toggle('md:w-64', !collapsed);
            sidebar.dataset.collapsed = collapsed ? 'true' : 'false';

            sidebar.querySelectorAll('[data-sidebar-text]').forEach(el => {
                el.classList.toggle('md:hidden', collapsed);
            });
            sidebar.querySelectorAll('[data-sidebar-section-title]').forEach(el => {
                el.classList.toggle('md:hidden', collapsed);
            });
            sidebar.querySelectorAll('[data-sidebar-nav-item]').forEach(el => {
                el.classList.toggle('md:justify-center', collapsed);
            });

            const collapseIcon = collapseBtn?.querySelector('svg');
            if (collapseIcon) {
                collapseIcon.classList.toggle('rotate-180', collapsed);
            }
            collapseBtn?.setAttribute('aria-expanded', (!collapsed).toString());
            localStorage.setItem(COLLAPSE_KEY, collapsed ? 'true' : 'false');
        }

        const savedCollapsed = localStorage.getItem(COLLAPSE_KEY) === 'true';
        if (savedCollapsed) {
            setCollapsed(true);
        }

        collapseBtn?.addEventListener('click', () => {
            const currentlyCollapsed = sidebar.dataset.collapsed === 'true';
            setCollapsed(!currentlyCollapsed);
        });

        // Bottom user profile menu
        function closeUserMenu() {
            userMenu?.classList.add('hidden');
            userMenuBtn?.setAttribute('aria-expanded', 'false');
        }

        userMenuBtn?.addEventListener('click', (e) => {
            e.stopPropagation();
            const isHidden = userMenu?.classList.contains('hidden');
            userMenu?.classList.toggle('hidden', !isHidden);
            userMenuBtn.setAttribute('aria-expanded', isHidden ? 'true' : 'false');
        });

        document.addEventListener('click', (e) => {
            if (userMenu && !userMenu.classList.contains('hidden')) {
                if (!userMenu.contains(e.target) && !userMenuBtn?.contains(e.target)) {
                    closeUserMenu();
                }
            }
        });

        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') {
                if (!sidebar.classList.contains('-translate-x-full') && window.innerWidth < 768) {
                    closeMobileSidebar();
                }
                closeUserMenu();
            }
        });
    });
})();
```

## File: wwwroot/js/site.js
```javascript
// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
```

## File: wwwroot/js/theme.js
```javascript
// Theme management (Dark / Light mode persisted in localStorage)
(function () {
    const STORAGE_KEY = 'theme';
    const root = document.documentElement;

    function isDark() {
        return root.classList.contains('dark');
    }

    function applyTheme(theme) {
        if (theme === 'dark') {
            root.classList.add('dark');
        } else {
            root.classList.remove('dark');
        }
        localStorage.setItem(STORAGE_KEY, theme);
        updateThemeUI();
    }

    function updateThemeUI() {
        const dark = isDark();
        document.querySelectorAll('[data-theme-label]').forEach(el => {
            el.textContent = dark ? 'Light Mode' : 'Dark Mode';
        });
        document.querySelectorAll('[data-theme-icon="sun"]').forEach(el => {
            el.classList.toggle('hidden', !dark);
        });
        document.querySelectorAll('[data-theme-icon="moon"]').forEach(el => {
            el.classList.toggle('hidden', dark);
        });
    }

    document.addEventListener('DOMContentLoaded', () => {
        updateThemeUI();
        document.querySelectorAll('[data-theme-toggle]').forEach(btn => {
            btn.addEventListener('click', () => {
                applyTheme(isDark() ? 'light' : 'dark');
            });
        });
    });
})();
```

## File: .gitignore
```
# User-specific files
*.rsuser
*.suo
*.user
*.userosscache
*.sln.docstates
*.userprefs
mono_crash.*

# Build results & outputs
[Dd]ebug/
[Dd]ebugPublic/
[Rr]elease/
[Rr]eleases/
x64/
x86/
[Ww][Ii][Nn]32/
[Aa][Rr][Mm]/
[Aa][Rr][Mm]64/
bld/
[Bb]in/
[Oo]bj/
[Ll]og/
[Ll]ogs/
artifacts/
[Aa]rtifacts/

# Visual Studio cache, settings, and generated files
.vs/
Generated\ Files/
ipch/
*.aps
*.ncb
*.opendb
*.opensdf
*.sdf
*.cachefile
*.VC.db
*.VC.VC.opendb
*.psess
*.vsp
*.vspx
*.sap
*.e2e
$tf/
*.gpState
*.binlog
.localhistory/
.vshistory/
MigrationBackup/
FodyWeavers.xsd

# Add-ons & Tools (ReSharper, Rider, CodeCover, NCrunch, etc.)
_ReSharper*/
*.[Rr]e[Ss]harper
*.DotSettings.user
_TeamCity*
*.dotCover
.axoCover/*
!.axoCover/settings.json
coverage*.json
coverage*.xml
coverage*.info
*.coverage
*.coveragexml
_NCrunch_*
.*crunch*.local.xml
nCrunchTemp_*
.mfractor/
.ionide/
*.sln.iml
.idea/

# NuGet Packages & Publish
*.nupkg
*.snupkg
**/[Pp]ackages/*
!**/[Pp]ackages/build/
*.nuget.props
*.nuget.targets
publish/
*.[Pp]ublish.xml
*.azurePubxml
*.pubxml
*.pubxml.user
PublishScripts/

# Database, Logs, and Backups
*.mdf
*.ldf
*.ndf
FakesAssemblies/
_UpgradeReport_Files/
Backup*/
UpgradeLog*.XML
UpgradeLog*.htm
ServiceFabricBackup/
*.rptproj.bak
healthchecksdb

## ==========================
## Node.js & Web Tooling
## ==========================
node_modules/
npm-debug.log*
yarn-debug.log*
yarn-error.log*
.npm
.pnp.*
.yarn/*
.ntvs_analysis.dat
.sass-cache/
**/wwwroot/lib/
**/wwwroot/dist/

.env
.env.local
.env.*.local
appsettings.Development.json
appsettings.Local.json
*.pfx
*.snk

[Tt]est[Rr]esult*/
[Bb]uild[Ll]og.*
*.trx
TestResult.xml
nunit-*.xml
BenchmarkDotNet.Artifacts/
OpenCover/
ASALocalRun/

.vscode/*
!.vscode/settings.json
!.vscode/tasks.json
!.vscode/launch.json
!.vscode/extensions.json
!.vscode/*.code-snippets
*.code-workspace
.history/

# macOS
.DS_Store
.AppleDouble
.LSOverride
Icon
._*
.DocumentRevisions-V100
.fseventsd
.Spotlight-V100
.TemporaryItems
.Trashes
.VolumeIcon.icns
.com.apple.timemachine.donotpresent
.AppleDB
.AppleDesktop
Network Trash Folder
Temporary Items
.apdisk

# Windows
Thumbs.db
ehthumbs.db
ehthumbs_vista.db
*.stackdump
[Dd]esktop.ini
$RECYCLE.BIN/
*.cab
*.msi
*.msix
*.msm
*.msp
*.lnk
*.swp
```

## File: appsettings.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## File: package.json
```json
{
  "name": "elibrary",
  "version": "1.0.0",
  "description": "Library Management System",
  "scripts": {
    "css:build": "npx @tailwindcss/cli -i ./Styles/input.css -o ./wwwroot/css/output.css --minify",
    "css:watch": "npx @tailwindcss/cli -i ./Styles/input.css -o ./wwwroot/css/output.css --watch"
  },
  "dependencies": {
    "@tailwindcss/cli": "^4.3.5",
    "tailwindcss": "^4.3.5"
  }
}
```

## File: Program.cs
```csharp
using eLibrary.Data;
using eLibrary.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Pages
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Student", "StudentOnly");
    options.Conventions.AuthorizeFolder("/Librarian", "LibrarianOrAdmin");
    options.Conventions.AuthorizeFolder("/Admin", "AdminOnly");
});

// Configure SQLite DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? "Data Source=library.db";
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite(connectionString));

// Register Services
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IQrCodeService, QrCodeService>();
builder.Services.AddScoped<ICirculationService, CirculationService>();

// Cookie Authentication & Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "eLibrary.Auth";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("StudentOnly", policy => policy.RequireRole(eLibrary.Models.Roles.Student, eLibrary.Models.Roles.Admin));
    options.AddPolicy("LibrarianOrAdmin", policy => policy.RequireRole(eLibrary.Models.Roles.Librarian, eLibrary.Models.Roles.Admin));
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(eLibrary.Models.Roles.Admin));
});

var app = builder.Build();

// Seed Database automatically on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<LibraryDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher>();
        await DbInitializer.InitializeAsync(context, hasher);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
```

## File: README.md
```markdown
#This is eLibrary. It's named as eLibrary because I'm not great at naming things. 


How to test:
1. Make sure you have nodejs, and dotnet installed in your system. It's a razor pages asp.net anyways
2. Run 'npx @tailwindcss/cli -i ./Styles/input.css -o ./wwwroot/css/output.css --watch' for tailwind to sync the design on changes
3. Run 'dotnet run'

---
Created by: Paña, Urry
```

## File: Pages/Account/Login.cshtml
```razor
@page
@model eLibrary.Pages.Account.LoginModel
@{
    ViewData["Title"] = "Sign In";
}

<div class="max-w-md mx-auto my-8 bg-white p-8 rounded-2xl shadow-sm border border-slate-200">
    <div class="text-center mb-6">
        <h2 class="text-2xl font-bold text-slate-900">Sign in to eLibrary</h2>
        <p class="text-sm text-slate-500 mt-1">Access your books, holds, or circulation desk</p>
    </div>

    @if (!ModelState.IsValid)
    {
        <div class="mb-4 p-3 rounded-lg bg-rose-50 border border-rose-200 text-rose-700 text-sm">
            <div asp-validation-summary="All" class="list-disc pl-5"></div>
        </div>
    }

    <form method="post" class="space-y-4">
        <div>
            <label asp-for="Input.Username" class="block text-sm font-medium text-slate-700 mb-1">Username</label>
            <input asp-for="Input.Username" class="w-full px-3.5 py-2.5 rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 text-sm" placeholder="e.g. student or librarian" required autofocus />
            <span asp-validation-for="Input.Username" class="text-rose-600 text-xs"></span>
        </div>

        <div>
            <label asp-for="Input.Password" class="block text-sm font-medium text-slate-700 mb-1">Password</label>
            <div class="relative">
                <input asp-for="Input.Password" id="passwordInput" type="password" class="w-full pl-3.5 pr-16 py-2.5 rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 text-sm" required />
                <button type="button" id="togglePasswordBtn"
                        class="absolute right-3 top-1/2 -translate-y-1/2 text-xs font-semibold text-slate-500 hover:text-indigo-600 focus:outline-none transition-colors select-none">
                    SHOW
                </button>
            </div>
            <span asp-validation-for="Input.Password" class="text-rose-600 text-xs"></span>
        </div>

        <button type="submit" class="w-full py-2.5 px-4 rounded-lg bg-indigo-600 hover:bg-indigo-700 text-white font-semibold text-sm shadow-sm transition">
            Sign In
        </button>
    </form>

    <div class="mt-6 text-center text-xs text-slate-500">
        Don't have an account yet? 
        <a asp-page="/Account/Register" class="text-indigo-600 font-semibold hover:underline">Register as a Student</a>
    </div>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const passwordInput = document.getElementById('passwordInput');
            const toggleBtn = document.getElementById('togglePasswordBtn');

            if (toggleBtn && passwordInput) {
                toggleBtn.addEventListener('click', function () {
                    const isPassword = passwordInput.type === 'password';
                    passwordInput.type = isPassword ? 'text' : 'password';
                    toggleBtn.textContent = isPassword ? 'HIDE' : 'SHOW';
                });
            }
        });
    </script>
</div>
```

## File: Pages/Account/Register.cshtml
```razor
@page
@model eLibrary.Pages.Account.RegisterModel
@{
    ViewData["Title"] = "Student Registration";
}

<div class="max-w-md mx-auto my-8 bg-white p-8 rounded-2xl shadow-sm border border-slate-200">
    <div class="text-center mb-6">
        <h2 class="text-2xl font-bold text-slate-900">Student Sign Up</h2>
        <p class="text-sm text-slate-500 mt-1">Get instant access to digital library borrowing and your personal QR pass</p>
    </div>

    @if (!ModelState.IsValid)
    {
        <div class="mb-4 p-3 rounded-lg bg-rose-50 border border-rose-200 text-rose-700 text-sm">
            <div asp-validation-summary="All" class="list-disc pl-5"></div>
        </div>
    }

    <form method="post" class="space-y-4">
        <div>
            <label asp-for="Input.FullName" class="block text-sm font-medium text-slate-700 mb-1">Full Name</label>
            <input asp-for="Input.FullName" class="w-full px-3.5 py-2.5 rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 text-sm" placeholder="e.g. Jane Doe" required />
            <span asp-validation-for="Input.FullName" class="text-rose-600 text-xs"></span>
        </div>

        <div>
            <label asp-for="Input.Username" class="block text-sm font-medium text-slate-700 mb-1">Username</label>
            <input asp-for="Input.Username" class="w-full px-3.5 py-2.5 rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 text-sm" placeholder="e.g. janedoe" required />
            <span asp-validation-for="Input.Username" class="text-rose-600 text-xs"></span>
        </div>

        <div>
            <label asp-for="Input.Email" class="block text-sm font-medium text-slate-700 mb-1">Email Address</label>
            <input asp-for="Input.Email" type="email" class="w-full px-3.5 py-2.5 rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 text-sm" placeholder="student@university.edu" required />
            <span asp-validation-for="Input.Email" class="text-rose-600 text-xs"></span>
        </div>

        <div>
            <label asp-for="Input.Password" class="block text-sm font-medium text-slate-700 mb-1">Password</label>
            <div class="relative">
                <input asp-for="Input.Password" id="passwordInput" type="password" class="w-full pl-3.5 pr-16 py-2.5 rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 text-sm" required />
                <button type="button" id="togglePasswordBtn"
                        class="absolute right-3 top-1/2 -translate-y-1/2 text-xs font-semibold text-slate-500 hover:text-indigo-600 focus:outline-none transition-colors select-none">
                    SHOW
                </button>
            </div>
            <span asp-validation-for="Input.Password" class="text-rose-600 text-xs"></span>
        </div>

        <div>
            <label asp-for="Input.ConfirmPassword" class="block text-sm font-medium text-slate-700 mb-1">Confirm Password</label>
            <div class="relative">
                <input asp-for="Input.ConfirmPassword" id="confirmPasswordInput" type="password" class="w-full pl-3.5 pr-16 py-2.5 rounded-lg border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 text-sm" required />
                <button type="button" id="toggleConfirmPasswordBtn"
                        class="absolute right-3 top-1/2 -translate-y-1/2 text-xs font-semibold text-slate-500 hover:text-indigo-600 focus:outline-none transition-colors select-none">
                    SHOW
                </button>
            </div>
            <span asp-validation-for="Input.ConfirmPassword" class="text-rose-600 text-xs"></span>
        </div>

        <button type="submit" class="w-full py-2.5 px-4 rounded-lg bg-indigo-600 hover:bg-indigo-700 text-white font-semibold text-sm shadow-sm transition">
            Create Student Account
        </button>
    </form>

    <div class="mt-6 text-center text-xs text-slate-500">
        Already registered? 
        <a asp-page="/Account/Login" class="text-indigo-600 font-semibold hover:underline">Sign In here</a>
    </div>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            function setupToggle(inputId, toggleBtnId) {
                const input = document.getElementById(inputId);
                const btn = document.getElementById(toggleBtnId);
                if (btn && input) {
                    btn.addEventListener('click', function () {
                        const isPassword = input.type === 'password';
                        input.type = isPassword ? 'text' : 'password';
                        btn.textContent = isPassword ? 'HIDE' : 'SHOW';
                    });
                }
            }

            setupToggle('passwordInput', 'togglePasswordBtn');
            setupToggle('confirmPasswordInput', 'toggleConfirmPasswordBtn');
        });
    </script>
</div>
```

## File: Pages/Account/Register.cshtml.cs
```csharp
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using eLibrary.Data;
using eLibrary.Models;
using eLibrary.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace eLibrary.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly LibraryDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _auditService;

    public RegisterModel(LibraryDbContext context, IPasswordHasher passwordHasher, IAuditService auditService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _auditService = auditService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == Input.Username.ToLower()))
        {
            ModelState.AddModelError("Input.Username", "Username is already taken.");
            return Page();
        }

        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == Input.Email.ToLower()))
        {
            ModelState.AddModelError("Input.Email", "Email address is already registered.");
            return Page();
        }

        var student = new User
        {
            UserUuid = $"STU-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            Username = Input.Username.Trim(),
            PasswordHash = _passwordHasher.HashPassword(Input.Password),
            FullName = Input.FullName.Trim(),
            Email = Input.Email.Trim(),
            Role = Roles.Student,
            Status = UserStatuses.Active,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(student);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync(student.UserId, ActionCategories.UserMgmt, $"Student registered: '{student.Username}' ({student.Email})");

        // Automatically sign in
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, student.UserId.ToString()),
            new Claim(ClaimTypes.Name, student.Username),
            new Claim(ClaimTypes.Role, student.Role),
            new Claim(ClaimTypes.Email, student.Email),
            new Claim("FullName", student.FullName),
            new Claim("UserUuid", student.UserUuid)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        TempData["SuccessMessage"] = $"Welcome to eLibrary, {student.FullName}! Your digital library card is ready.";
        return RedirectToPage("/Student/Dashboard");
    }
}
```

## File: Pages/Admin/AuditLogs.cshtml.cs
```csharp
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
    public List<string> Actors { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Actor { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? StartDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? EndDate { get; set; }

    public async Task OnGetAsync()
    {
        var allLogs = await _auditService.GetLogsAsync(Category, 500);
        Actors = allLogs
            .Select(l => l.ActorUser?.Username ?? "System")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(a => a)
            .ToList();

        IEnumerable<AuditLog> filtered = allLogs;

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var q = Search.Trim();
            filtered = filtered.Where(l =>
                (l.Description?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (l.ActorUser?.Username?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                l.ActionCategory.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(Actor))
        {
            filtered = filtered.Where(l => string.Equals(l.ActorUser?.Username ?? "System", Actor, StringComparison.OrdinalIgnoreCase));
        }

        if (StartDate.HasValue)
        {
            var start = StartDate.Value.Date;
            filtered = filtered.Where(l => l.Timestamp.Date >= start);
        }

        if (EndDate.HasValue)
        {
            var end = EndDate.Value.Date;
            filtered = filtered.Where(l => l.Timestamp.Date <= end);
        }

        Logs = filtered.ToList();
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
```

## File: Pages/Librarian/Circulation.cshtml.cs
```csharp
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
```

## File: Pages/Librarian/Logs.cshtml
```razor
@page
@model eLibrary.Pages.Librarian.LogsModel
@{
    ViewData["Title"] = "Circulation Shift Logs";
}

<div class="space-y-6">
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Circulation Shift &amp; Audit Logs</h1>
            <p class="text-sm text-slate-500 mt-1">Review operational shift history and export records for auditing.</p>
        </div>
        <div class="mt-4 sm:mt-0">
            <a asp-page-handler="ExportCsv" asp-route-Category="@Model.Category" class="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-semibold rounded-xl shadow-sm transition inline-flex items-center gap-1.5">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
                </svg>
                Export CSV
            </a>
        </div>
    </div>

    <!-- Filter -->
    <form id="shiftLogsFilterForm" method="get" class="bg-white dark:bg-slate-900 p-4 rounded-2xl border border-slate-200 dark:border-slate-800 shadow-sm grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-3 items-end">
        <div class="lg:col-span-2">
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Search</label>
            <input type="text" id="logSearchInput" name="Search" value="@Model.Search" placeholder="Search description, actor, category..." class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Actor</label>
            <select id="logActorSelect" name="Actor" class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
                <option value="">All Actors</option>
                @foreach (var actor in Model.Actors)
                {
                    <option value="@actor" selected="@(Model.Actor == actor ? "selected" : null)">@actor</option>
                }
            </select>
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Category</label>
            <select id="logCategorySelect" name="Category" class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
                <option value="">All Categories</option>
                <option value="CIRCULATION" selected="@(Model.Category == "CIRCULATION" ? "selected" : null)">Circulation</option>
                <option value="CATALOG" selected="@(Model.Category == "CATALOG" ? "selected" : null)">Catalog</option>
                <option value="USER_MGMT" selected="@(Model.Category == "USER_MGMT" ? "selected" : null)">User Management</option>
                <option value="SECURITY" selected="@(Model.Category == "SECURITY" ? "selected" : null)">Security</option>
            </select>
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Start Date</label>
            <input type="date" id="logStartDate" name="StartDate" value="@Model.StartDate?.ToString("yyyy-MM-dd")" class="w-full px-3 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">End Date</label>
            <input type="date" id="logEndDate" name="EndDate" value="@Model.EndDate?.ToString("yyyy-MM-dd")" class="w-full px-3 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div class="sm:col-span-2 lg:col-span-6 flex items-center gap-2">
            <button type="submit" class="px-5 py-2 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl text-sm font-semibold transition cursor-pointer">
                Filter
            </button>
            @if (!string.IsNullOrEmpty(Model.Category) || !string.IsNullOrEmpty(Model.Search) || !string.IsNullOrEmpty(Model.Actor) || Model.StartDate.HasValue || Model.EndDate.HasValue)
            {
                <a asp-page="./Logs" class="px-3 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-xl text-sm font-semibold transition">Clear</a>
            }
        </div>
    </form>

    <!-- Logs Table -->
    <div class="bg-white dark:bg-slate-900 rounded-3xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
        <div class="max-h-[32rem] overflow-auto">
            <table class="w-full text-left border-collapse text-sm">
                <thead class="sticky top-0 z-10">
                    <tr class="bg-slate-50 dark:bg-slate-800 border-b border-slate-200 dark:border-slate-700 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        <th class="py-3 px-4 whitespace-nowrap">Timestamp (UTC)</th>
                        <th class="py-3 px-4 whitespace-nowrap">Actor</th>
                        <th class="py-3 px-4 whitespace-nowrap">Category</th>
                        <th class="py-3 px-4 whitespace-nowrap">Description</th>
                    </tr>
                </thead>
                <tbody id="shiftLogsBody" class="divide-y divide-slate-100 dark:divide-slate-800 font-mono text-xs">
                    @foreach (var log in Model.Logs)
                    {
                        var actorName = log.ActorUser?.Username ?? "System";
                        <tr data-log-row
                            data-search="@($"{actorName} {log.ActionCategory} {log.Description}".ToLowerInvariant())"
                            data-actor="@actorName.ToLowerInvariant()"
                            data-category="@log.ActionCategory.ToLowerInvariant()"
                            data-date="@log.Timestamp.ToString("yyyy-MM-dd")"
                            class="hover:bg-slate-50 dark:hover:bg-slate-800/60 transition">
                            <td class="py-3 px-4 text-slate-500 whitespace-nowrap">@log.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")</td>
                            <td class="py-3 px-4 font-sans font-semibold text-slate-800 dark:text-slate-200 whitespace-nowrap">@actorName</td>
                            <td class="py-3 px-4 font-sans whitespace-nowrap">
                                <span class="px-2 py-0.5 rounded text-xs font-semibold bg-slate-100 dark:bg-slate-800 text-slate-700 dark:text-slate-300">@log.ActionCategory</span>
                            </td>
                            <td class="py-3 px-4 font-sans text-slate-700 dark:text-slate-300 whitespace-nowrap">@log.Description</td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        (function () {
            const searchInput = document.getElementById('logSearchInput');
            const actorSelect = document.getElementById('logActorSelect');
            const categorySelect = document.getElementById('logCategorySelect');
            const startDate = document.getElementById('logStartDate');
            const endDate = document.getElementById('logEndDate');
            const rows = document.querySelectorAll('[data-log-row]');

            function applyFilters() {
                const q = (searchInput?.value || '').trim().toLowerCase();
                const actor = (actorSelect?.value || '').trim().toLowerCase();
                const cat = (categorySelect?.value || '').trim().toLowerCase();
                const start = startDate?.value || '';
                const end = endDate?.value || '';

                rows.forEach(row => {
                    const matchSearch = !q || (row.dataset.search || '').includes(q);
                    const matchActor = !actor || row.dataset.actor === actor;
                    const matchCat = !cat || row.dataset.category === cat;
                    const rowDate = row.dataset.date || '';
                    const matchStart = !start || rowDate >= start;
                    const matchEnd = !end || rowDate <= end;
                    row.classList.toggle('hidden', !(matchSearch && matchActor && matchCat && matchStart && matchEnd));
                });
            }

            [searchInput, actorSelect, categorySelect, startDate, endDate].forEach(el => {
                el?.addEventListener('input', applyFilters);
                el?.addEventListener('change', applyFilters);
            });
        })();
    </script>
}
```

## File: Pages/Librarian/Logs.cshtml.cs
```csharp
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
    public List<string> Actors { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Category { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Actor { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? StartDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? EndDate { get; set; }

    public async Task OnGetAsync()
    {
        var allLogs = await _auditService.GetLogsAsync(Category, 300);
        Actors = allLogs
            .Select(l => l.ActorUser?.Username ?? "System")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(a => a)
            .ToList();

        IEnumerable<AuditLog> filtered = allLogs;

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var q = Search.Trim();
            filtered = filtered.Where(l =>
                (l.Description?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (l.ActorUser?.Username?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                l.ActionCategory.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(Actor))
        {
            filtered = filtered.Where(l => string.Equals(l.ActorUser?.Username ?? "System", Actor, StringComparison.OrdinalIgnoreCase));
        }

        if (StartDate.HasValue)
        {
            var start = StartDate.Value.Date;
            filtered = filtered.Where(l => l.Timestamp.Date >= start);
        }

        if (EndDate.HasValue)
        {
            var end = EndDate.Value.Date;
            filtered = filtered.Where(l => l.Timestamp.Date <= end);
        }

        Logs = filtered.ToList();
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
```

## File: Pages/Librarian/Students.cshtml
```razor
@page
@model eLibrary.Pages.Librarian.StudentsModel
@{
    ViewData["Title"] = "Patron Management";
}

<div class="space-y-6">
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Patron &amp; Student Management</h1>
            <p class="text-sm text-slate-500 mt-1">Register walk-in patrons, monitor active borrowings, and reset passwords.</p>
        </div>
        <div class="mt-4 sm:mt-0">
            <button type="button" onclick="openStudentModal()" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-xl shadow-sm transition">
                + Register Walk-In Student
            </button>
        </div>
    </div>

    <!-- Search -->
    <form method="get" class="bg-white p-4 rounded-2xl border border-slate-200 shadow-sm flex gap-3">
        <div class="flex-grow">
            <input type="text" name="Search" value="@Model.Search" placeholder="Search by name, student username, email, or UUID..." 
                   class="w-full px-3.5 py-2 rounded-xl border border-slate-300 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <button type="submit" class="px-5 py-2 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl text-sm font-semibold transition">
            Search
        </button>
        @if (!string.IsNullOrEmpty(Model.Search))
        {
            <a asp-page="./Students" class="px-3 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-xl text-sm font-semibold transition">Clear</a>
        }
    </form>

    <!-- Students Table -->
    <div class="bg-white dark:bg-slate-900 rounded-3xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
        <div class="max-h-[34rem] overflow-auto">
            <table class="w-full text-left border-collapse text-sm">
                <thead>
                    <tr class="bg-slate-50 border-b border-slate-200 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        <th class="py-3 px-4">Patron</th>
                        <th class="py-3 px-4">Digital Pass UUID</th>
                        <th class="py-3 px-4">Active Loans / Holds</th>
                        <th class="py-3 px-4">Status</th>
                        <th class="py-3 px-4 text-right">Actions</th>
                    </tr>
                </thead>
                <tbody class="divide-y divide-slate-100">
                    @foreach (var s in Model.Students)
                    {
                        var activeLoansCount = s.BorrowTransactions.Count(t => t.Status == TransactionStatuses.Borrowed || t.Status == TransactionStatuses.Overdue);
                        var holdsCount = s.BorrowTransactions.Count(t => t.Status == TransactionStatuses.Pending);

                        <tr class="hover:bg-slate-50/70 transition">
                            <td class="py-3.5 px-4">
                                <div class="font-bold text-slate-900">@s.FullName</div>
                                <div class="text-xs text-slate-500">@@@s.Username | @s.Email</div>
                            </td>
                            <td class="py-3.5 px-4 font-mono text-xs text-slate-700">
                                @s.UserUuid
                            </td>
                            <td class="py-3.5 px-4 text-xs font-medium text-slate-700">
                                <span class="text-indigo-600 font-bold">@activeLoansCount</span> active loan(s), 
                                <span class="text-amber-600 font-bold">@holdsCount</span> hold(s)
                            </td>
                            <td class="py-3.5 px-4">
                                @if (s.Status == UserStatuses.Active)
                                {
                                    <span class="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-emerald-100 text-emerald-800">
                                        Active
                                    </span>
                                }
                                else
                                {
                                    <span class="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-rose-100 text-rose-800">
                                        Inactive
                                    </span>
                                }
                            </td>
                            <td class="py-3.5 px-4 text-right space-x-2">
                                <a asp-page="./Circulation" asp-route-PatronQuery="@s.UserUuid" class="px-3 py-1.5 bg-indigo-50 hover:bg-indigo-100 text-indigo-700 text-xs font-semibold rounded-lg transition">
                                    Open in Desk
                                </a>
                                <form method="post" asp-page-handler="ToggleStatus" class="inline">
                                    <input type="hidden" name="userId" value="@s.UserId" />
                                    <button type="submit" class="px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                                        @(s.Status == UserStatuses.Active ? "Deactivate" : "Activate")
                                    </button>
                                </form>
                                <button type="button" onclick="openResetPasswordModal(@s.UserId, '@s.Username')" class="px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                                    Reset Password
                                </button>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>

<!-- Register Walk-In Student Modal -->
<div id="studentModal" class="hidden fixed inset-0 bg-slate-900/50 backdrop-blur-sm z-50 flex items-center justify-center p-4">
    <div class="bg-white rounded-3xl max-w-md w-full p-6 shadow-2xl border border-slate-200">
        <h3 class="text-lg font-bold text-slate-900 mb-4">Register Walk-in Student Patron</h3>
        
        <form method="post" asp-page-handler="CreateStudent" class="space-y-3">
            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Full Name</label>
                <input type="text" name="FullName" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm focus:ring-2 focus:ring-indigo-500" placeholder="e.g. Alex Taylor" />
            </div>
            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Username</label>
                <input type="text" name="Username" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" placeholder="e.g. ataylor" />
            </div>
            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Email</label>
                <input type="email" name="Email" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" placeholder="ataylor@university.edu" />
            </div>
            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Initial Password</label>
                <input type="password" name="Password" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" placeholder="••••••••" />
            </div>

            <div class="flex justify-end gap-2 pt-4">
                <button type="button" onclick="closeStudentModal()" class="px-4 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                    Cancel
                </button>
                <button type="submit" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg transition shadow-sm">
                    Register Patron
                </button>
            </div>
        </form>
    </div>
</div>

<!-- Reset Password Modal -->
<div id="resetModal" class="hidden fixed inset-0 bg-slate-900/50 backdrop-blur-sm z-50 flex items-center justify-center p-4">
    <div class="bg-white rounded-2xl max-w-sm w-full p-6 shadow-2xl border border-slate-200">
        <h3 class="text-base font-bold text-slate-900 mb-2">Reset Patron Password</h3>
        <p id="resetUsernameText" class="text-xs text-slate-500 mb-4"></p>
        
        <form method="post" asp-page-handler="ResetPassword" class="space-y-3">
            <input type="hidden" id="resetUserId" name="userId" />
            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">New Password</label>
                <input type="password" name="newPassword" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
            </div>

            <div class="flex justify-end gap-2 pt-3">
                <button type="button" onclick="closeResetModal()" class="px-4 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                    Cancel
                </button>
                <button type="submit" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg transition">
                    Update Password
                </button>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <script>
        function openStudentModal() {
            document.getElementById('studentModal').classList.remove('hidden');
        }
        function closeStudentModal() {
            document.getElementById('studentModal').classList.add('hidden');
        }
        function openResetPasswordModal(userId, username) {
            document.getElementById('resetUserId').value = userId;
            document.getElementById('resetUsernameText').innerText = "Resetting password for user: " + username;
            document.getElementById('resetModal').classList.remove('hidden');
        }
        function closeResetModal() {
            document.getElementById('resetModal').classList.add('hidden');
        }
    </script>
}
```

## File: Pages/Index.cshtml
```razor
@page
@model IndexModel
@{
    ViewData["Title"] = "Home";
}

<div class="py-12 px-6 sm:px-12 text-center my-6">
    
    <h1 class="text-4xl font-extrabold text-slate-900 tracking-tight sm:text-5xl">
        This is the <span class="text-indigo-600">eLibrary System</span>
    </h1>
    <p class="mt-4 max-w-2xl mx-auto text-lg text-slate-600">
        Unified web-based management portal providing scannable digital library cards, real-time hold requests, automated circulation desk, and comprehensive administration.
    </p>

    <div class="mt-8 flex justify-center gap-4 flex-wrap">
        <a asp-page="/Account/Login" class="px-6 py-3 rounded-xl bg-indigo-600 text-white font-semibold hover:bg-indigo-700 shadow-md transition">Sign In to Account</a>
        <a asp-page="/Account/Register" class="px-6 py-3 rounded-xl bg-slate-100 text-slate-800 font-semibold hover:bg-slate-200 transition">Register as Student</a>
    </div>

    </div>
</div>
```

## File: Pages/Privacy.cshtml
```razor
@page
@model PrivacyModel
@{
    ViewData["Title"] = "Privacy Policy";
}
<h1>@ViewData["Title"]</h1>

<p>Privacy? Basta Private</p>
```

## File: Styles/input.css
```css
@import "tailwindcss";
@custom-variant dark (&:where(.dark, .dark *));
```

## File: eLibrary.csproj
```
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.12" />
    <PackageReference Include="QRCoder" Version="1.6.0" />
  </ItemGroup>

</Project>
```

## File: Pages/Admin/AuditLogs.cshtml
```razor
@page
@model eLibrary.Pages.Admin.AuditLogsModel
@{
    ViewData["Title"] = "Master Audit Trail";
}

<div class="space-y-6">
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Master Audit Trail &amp; Governance</h1>
            <p class="text-sm text-slate-500 mt-1">System-wide ledger tracking security, circulation, and catalog updates.</p>
        </div>  
        <div class="mt-4 sm:mt-0">
            <a asp-page-handler="ExportCsv" asp-route-Category="@Model.Category" class="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-semibold rounded-xl shadow-sm transition inline-flex items-center gap-1.5">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 10v6m0 0l-3-3m3 3l3-3m2 8H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
                </svg>
                Export Master CSV
            </a>
        </div>
    </div>

    <!-- Filter -->
    <form method="get" class="bg-white dark:bg-slate-900 p-4 rounded-2xl border border-slate-200 dark:border-slate-800 shadow-sm grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-3 items-end">
        <div class="lg:col-span-2">
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Search</label>
            <input type="text" id="auditSearchInput" name="Search" value="@Model.Search" placeholder="Search description, actor, category..." class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Actor</label>
            <select id="auditActorSelect" name="Actor" class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
                <option value="">All Actors</option>
                @foreach (var actor in Model.Actors)
                {
                    <option value="@actor" selected="@(Model.Actor == actor ? "selected" : null)">@actor</option>
                }
            </select>
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Category</label>
            <select id="auditCategorySelect" name="Category" class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
                <option value="">All Categories</option>
                <option value="SECURITY" selected="@(Model.Category == "SECURITY" ? "selected" : null)">Security</option>
                <option value="CIRCULATION" selected="@(Model.Category == "CIRCULATION" ? "selected" : null)">Circulation</option>
                <option value="CATALOG" selected="@(Model.Category == "CATALOG" ? "selected" : null)">Catalog</option>
                <option value="USER_MGMT" selected="@(Model.Category == "USER_MGMT" ? "selected" : null)">User Management</option>
                <option value="CONFIG" selected="@(Model.Category == "CONFIG" ? "selected" : null)">Configuration</option>
            </select>
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">Start Date</label>
            <input type="date" id="auditStartDate" name="StartDate" value="@Model.StartDate?.ToString("yyyy-MM-dd")" class="w-full px-3 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div>
            <label class="block text-xs font-semibold text-slate-500 uppercase mb-1">End Date</label>
            <input type="date" id="auditEndDate" name="EndDate" value="@Model.EndDate?.ToString("yyyy-MM-dd")" class="w-full px-3 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div class="sm:col-span-2 lg:col-span-6 flex items-center gap-2">
            <button type="submit" class="px-5 py-2 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl text-sm font-semibold transition cursor-pointer">
                Filter
            </button>
            @if (!string.IsNullOrEmpty(Model.Category) || !string.IsNullOrEmpty(Model.Search) || !string.IsNullOrEmpty(Model.Actor) || Model.StartDate.HasValue || Model.EndDate.HasValue)
            {
                <a asp-page="./AuditLogs" class="px-3 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-xl text-sm font-semibold transition">Clear</a>
            }
        </div>
    </form>

    <!-- Logs Table -->
    <div class="bg-white dark:bg-slate-900 rounded-3xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
        <div class="max-h-[34rem] overflow-auto">
            <table class="w-full text-left border-collapse text-sm">
                <thead class="sticky top-0 z-10">
                    <tr class="bg-slate-50 dark:bg-slate-800 border-b border-slate-200 dark:border-slate-700 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        <th class="py-3 px-4 whitespace-nowrap">Log #</th>
                        <th class="py-3 px-4 whitespace-nowrap">Timestamp (UTC)</th>
                        <th class="py-3 px-4 whitespace-nowrap">Actor</th>
                        <th class="py-3 px-4 whitespace-nowrap">Category</th>
                        <th class="py-3 px-4 whitespace-nowrap">Description</th>
                    </tr>
                </thead>
                <tbody class="divide-y divide-slate-100 dark:divide-slate-800 text-xs">
                    @foreach (var log in Model.Logs)
                    {
                        var actorName = log.ActorUser?.Username ?? "System";
                        <tr data-audit-row
                            data-search="@($"{actorName} {log.ActionCategory} {log.Description}".ToLowerInvariant())"
                            data-actor="@actorName.ToLowerInvariant()"
                            data-category="@log.ActionCategory.ToLowerInvariant()"
                            data-date="@log.Timestamp.ToString("yyyy-MM-dd")"
                            class="hover:bg-slate-50 dark:hover:bg-slate-800/60 transition">
                            <td class="py-3 px-4 font-mono text-slate-400 whitespace-nowrap">#@log.LogId</td>
                            <td class="py-3 px-4 font-mono text-slate-600 dark:text-slate-400 whitespace-nowrap">@log.Timestamp.ToString("yyyy-MM-dd HH:mm:ss")</td>
                            <td class="py-3 px-4 font-semibold text-slate-900 dark:text-slate-100 whitespace-nowrap">
                                @(log.ActorUser?.Username ?? "System / Anonymous")
                                @if (log.ActorUser != null)
                                {
                                    <span class="text-[11px] text-slate-400 font-normal">(@log.ActorUser.Role)</span>
                                }
                            </td>
                            <td class="py-3 px-4 whitespace-nowrap">
                                <span class="px-2 py-0.5 rounded text-xs font-semibold bg-slate-100 dark:bg-slate-800 text-slate-800 dark:text-slate-200">
                                    @log.ActionCategory
                                </span>
                            </td>
                            <td class="py-3 px-4 text-slate-700 dark:text-slate-300 whitespace-nowrap">@log.Description</td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        (function () {
            const searchInput = document.getElementById('auditSearchInput');
            const actorSelect = document.getElementById('auditActorSelect');
            const categorySelect = document.getElementById('auditCategorySelect');
            const startDate = document.getElementById('auditStartDate');
            const endDate = document.getElementById('auditEndDate');
            const rows = document.querySelectorAll('[data-audit-row]');

            function applyFilters() {
                const q = (searchInput?.value || '').trim().toLowerCase();
                const actor = (actorSelect?.value || '').trim().toLowerCase();
                const cat = (categorySelect?.value || '').trim().toLowerCase();
                const start = startDate?.value || '';
                const end = endDate?.value || '';

                rows.forEach(row => {
                    const matchSearch = !q || (row.dataset.search || '').includes(q);
                    const matchActor = !actor || row.dataset.actor === actor;
                    const matchCat = !cat || row.dataset.category === cat;
                    const rowDate = row.dataset.date || '';
                    const matchStart = !start || rowDate >= start;
                    const matchEnd = !end || rowDate <= end;
                    row.classList.toggle('hidden', !(matchSearch && matchActor && matchCat && matchStart && matchEnd));
                });
            }

            [searchInput, actorSelect, categorySelect, startDate, endDate].forEach(el => {
                el?.addEventListener('input', applyFilters);
                el?.addEventListener('change', applyFilters);
            });
        })();
    </script>
}
```

## File: Pages/Admin/Dashboard.cshtml
```razor
@page
@model eLibrary.Pages.Admin.DashboardModel
@{
    ViewData["Title"] = "Executive Analytics";
}

<div class="space-y-6">
    <!-- Header -->
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Executive Analytics &amp; System Health</h1>
            <p class="text-sm text-slate-500 mt-1">Library KPIs, circulation, and performance.</p>
        </div>
    </div>

    <!-- Analytics KPI Cards -->
    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
        <div class="bg-white p-5 rounded-2xl border border-slate-200 shadow-sm">
            <div class="text-xs font-semibold uppercase text-slate-400">Total Books</div>
            <div class="text-2xl font-black text-slate-900 mt-1">@Model.TotalBooks</div>
            <div class="text-xs text-slate-500 mt-1">@Model.AvailableCopies available</div>
        </div>
        <div class="bg-white p-5 rounded-2xl border border-slate-200 shadow-sm">
            <div class="text-xs font-semibold uppercase text-slate-400">Active Borrowings</div>
            <div class="text-2xl font-black text-indigo-600 mt-1">@Model.ActiveLoansCount</div>
            <div class="text-xs text-slate-500 mt-1">Checked out by patrons</div>
        </div>
        <div class="bg-white p-5 rounded-2xl border border-slate-200 shadow-sm">
            <div class="text-xs font-semibold uppercase text-slate-400">Overdue Items</div>
            <div class="text-2xl font-black @(Model.OverdueCount > 0 ? "text-rose-600" : "text-emerald-600") mt-1">@Model.OverdueCount</div>
            <div class="text-xs text-slate-500 mt-1">Requires librarian follow-up</div>
        </div>
        <div class="bg-white p-5 rounded-2xl border border-slate-200 shadow-sm">
            <div class="text-xs font-semibold uppercase text-slate-400">Registered Users</div>
            <div class="text-2xl font-black text-slate-900 mt-1">@Model.TotalUsers</div>
            <div class="text-xs text-slate-500 mt-1">@Model.TotalStudents students</div>
        </div>
        <div class="bg-white p-5 rounded-2xl border border-slate-200 shadow-sm">
            <div class="text-xs font-semibold uppercase text-slate-400">Staff Members</div>
            <div class="text-2xl font-black text-indigo-900 mt-1">@Model.TotalLibrarians</div>
            <div class="text-xs text-slate-500 mt-1">Active librarians</div>
        </div>
    </div>

    <!-- High-DPI Canvas Chart & System Metrics -->
    <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <!-- Borrowing vs Return Velocity Chart -->
        <div class="lg:col-span-2 bg-white p-6 rounded-3xl border border-slate-200 shadow-sm">
            <div class="flex items-center justify-between mb-4">
                <div>
                    <h2 class="text-base font-bold text-slate-900">Circulation Velocity &amp; Transaction Activity</h2>
                    <p class="text-xs text-slate-500">Distribution of active, returned, overdue, and pending requests.</p>
                </div>
            </div>
            
            <div class="h-64 flex items-center justify-center">
                <canvas id="circulationChart" class="w-full h-full max-h-60"></canvas>
            </div>
        </div>

        <!-- SQLite & Host Resource Metrics -->
        <div class="bg-white p-6 rounded-3xl border border-slate-200 shadow-sm flex flex-col justify-between">
            <div>
                <h2 class="text-base font-bold text-slate-900">Database &amp; Engine Health</h2>
                <p class="text-xs text-slate-500 mt-0.5">Database parameters and memory stats.</p>

                <div class="mt-6 space-y-3.5 text-xs">
                    <div class="flex justify-between pb-2 border-b border-slate-100">
                        <span class="text-slate-500">Database Engine:</span>
                        <span class="font-bold text-slate-800">SQLite (EF Core 9)</span>
                    </div>
                    <div class="flex justify-between pb-2 border-b border-slate-100">
                        <span class="text-slate-500">Database File Size:</span>
                        <span class="font-bold font-mono text-slate-800">@Model.DatabaseSizeKb KB</span>
                    </div>
                    <div class="flex justify-between pb-2 border-b border-slate-100">
                        <span class="text-slate-500">Total Audit Logs:</span>
                        <span class="font-bold font-mono text-slate-800">@Model.TotalLogsCount entries</span>
                    </div>
                    <div class="flex justify-between pb-2 border-b border-slate-100">
                        <span class="text-slate-500">Server Time (UTC):</span>
                        <span class="font-mono text-slate-800">@DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")</span>
                    </div>
                </div>
            </div>

            <div class="mt-6 pt-4 border-t border-slate-100">
                <a asp-page="./Settings" class="w-full block text-center py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-xl transition">
                    Configure System Rules &amp; Fines &rarr;
                </a>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        const ctx = document.getElementById('circulationChart').getContext('2d');
        new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Borrowed (Active)', 'Returned (Past)', 'Overdue', 'Pending Holds'],
                datasets: [{
                    label: 'Transaction Count',
                    data: [@Model.ActiveLoansCount, @Model.ReturnedCount, @Model.OverdueCount, @Model.PendingHoldsCount],
                    backgroundColor: [
                        'rgba(99, 102, 241, 0.8)',
                        'rgba(16, 185, 129, 0.8)',
                        'rgba(244, 63, 94, 0.8)',
                        'rgba(245, 158, 11, 0.8)'
                    ],
                    borderRadius: 8
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        ticks: { stepSize: 1 }
                    }
                }
            }
        });
    </script>
}
```

## File: Pages/Librarian/Books.cshtml
```razor
@page
@model eLibrary.Pages.Librarian.BooksModel
@{
    ViewData["Title"] = "Book Inventory Management";
}

<div class="space-y-6">
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Catalog &amp; Physical Inventory</h1>
            <p class="text-sm text-slate-500 mt-1">Manage library volumes, shelf locations, and stock numbers.</p>
        </div>
        <div class="mt-4 sm:mt-0">
            <button type="button" onclick="openBookModal()" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-xl shadow-sm transition">
                + Add New Book
            </button>
        </div>
    </div>

    <!-- Search & Filter -->
    <form method="get" class="bg-white p-4 rounded-2xl border border-slate-200 shadow-sm flex flex-col sm:flex-row gap-3">
        <div class="flex-grow">
            <input type="text" name="Search" value="@Model.Search" placeholder="Search by title, author, or ISBN..." 
                   class="w-full px-3.5 py-2 rounded-xl border border-slate-300 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div class="sm:w-60">
            <select name="Category" class="w-full px-3.5 py-2 rounded-xl border border-slate-300 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
                <option value="">All Categories</option>
                @foreach (var cat in Model.Categories)
                {
                    <option value="@cat" selected="@(Model.Category == cat ? "selected" : null)">@cat</option>
                }
            </select>
        </div>
        <div class="flex gap-2">
            <button type="submit" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl text-sm font-semibold transition">
                Filter
            </button>
            @if (!string.IsNullOrEmpty(Model.Search) || !string.IsNullOrEmpty(Model.Category))
            {
                <a asp-page="./Books" class="px-3 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-xl text-sm font-semibold transition">Clear</a>
            }
        </div>
    </form>

    <!-- Books Table -->
    <div class="bg-white dark:bg-slate-900 rounded-3xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
        <div class="max-h-[34rem] overflow-auto">
            <table class="w-full text-left border-collapse text-sm">
                <thead>
                    <tr class="bg-slate-50 border-b border-slate-200 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        <th class="py-3 px-4">Title &amp; Details</th>
                        <th class="py-3 px-4">Category</th>
                        <th class="py-3 px-4">Shelf Location</th>
                        <th class="py-3 px-4 text-center">Available / Total</th>
                        <th class="py-3 px-4 text-right">Actions</th>
                    </tr>
                </thead>
                <tbody class="divide-y divide-slate-100">
                    @foreach (var book in Model.Books)
                    {
                        <tr class="hover:bg-slate-50/70 transition">
                            <td class="py-3.5 px-4">
                                <div class="font-bold text-slate-900">@book.Title</div>
                                <div class="text-xs text-slate-500">by @book.Author | ISBN: @(book.ISBN ?? "—") | Pub: @book.Publisher (@(book.PublishYear?.ToString() ?? "—"))</div>
                            </td>
                            <td class="py-3.5 px-4 text-xs font-medium text-slate-700">
                                <span class="px-2.5 py-0.5 rounded-full bg-slate-100 border border-slate-200">@book.Category</span>
                            </td>
                            <td class="py-3.5 px-4 text-xs font-semibold text-indigo-700">
                                @(book.ShelfLocation ?? "General Stacks")
                            </td>
                            <td class="py-3.5 px-4 text-center">
                                @if (book.AvailableCopies > 0)
                                {
                                    <span class="inline-block px-2.5 py-0.5 rounded-full text-xs font-bold bg-emerald-100 text-emerald-800">
                                        @book.AvailableCopies / @book.TotalCopies
                                    </span>
                                }
                                else
                                {
                                    <span class="inline-block px-2.5 py-0.5 rounded-full text-xs font-bold bg-rose-100 text-rose-800">
                                        0 / @book.TotalCopies (Out of Stock)
                                    </span>
                                }
                            </td>
                            <td class="py-3.5 px-4 text-right space-x-2">
                                <button type="button" onclick="editBook(@book.BookId, '@book.Title.Replace("'", "\\'") ', '@book.Author.Replace("'", "\\'") ', '@book.Category.Replace("'", "\\'") ', '@(book.ISBN ?? "")', '@(book.ShelfLocation ?? "")', @book.TotalCopies, @book.AvailableCopies, '@(book.Publisher ?? "")', @(book.PublishYear ?? 0))" 
                                        class="px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition" title="Edit Book">
                                        <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                                  d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z">
                                            </path>
                                        </svg>
                                </button>
                                <form method="post" asp-page-handler="DeleteBook" class="inline" onsubmit="return confirm('Soft-delete this book?');">
                                    <input type="hidden" name="bookId" value="@book.BookId" />
                                    <button type="submit" class="px-3 py-1.5 bg-rose-50 hover:bg-rose-100 text-rose-700 text-xs font-semibold rounded-lg transition" title="Delete Book">
                                            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                                      d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16">
                                                </path>
                                            </svg>
                                    </button>
                                </form>
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>

<!-- Add/Edit Book Modal -->
<div id="bookModal" class="hidden fixed inset-0 bg-slate-900/50 backdrop-blur-sm z-50 flex items-center justify-center p-4">
    <div class="bg-white rounded-3xl max-w-lg w-full p-6 shadow-2xl border border-slate-200">
        <h3 id="bookModalTitle" class="text-lg font-bold text-slate-900 mb-4">Add New Book to Catalog</h3>
        
        <form method="post" asp-page-handler="SaveBook" class="space-y-3">
            <input type="hidden" id="modalBookId" name="Book.BookId" value="0" />

            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Title</label>
                <input type="text" id="modalTitle" name="Book.Title" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm focus:ring-2 focus:ring-indigo-500" />
            </div>

            <div class="grid grid-cols-2 gap-3">
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Author</label>
                    <input type="text" id="modalAuthor" name="Book.Author" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
                </div>
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Category</label>
                    <input type="text" id="modalCategory" name="Book.Category" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" placeholder="e.g. Science" />
                </div>
            </div>

            <div class="grid grid-cols-2 gap-3">
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">ISBN</label>
                    <input type="text" id="modalISBN" name="Book.ISBN" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
                </div>
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Shelf Location</label>
                    <input type="text" id="modalShelf" name="Book.ShelfLocation" placeholder="Aisle 1, Rack A" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
                </div>
            </div>

            <div class="grid grid-cols-2 gap-3">
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Total Copies</label>
                    <input type="number" id="modalTotalCopies" name="Book.TotalCopies" min="1" value="1" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
                </div>
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Available Copies</label>
                    <input type="number" id="modalAvailableCopies" name="Book.AvailableCopies" min="0" value="1" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
                </div>
            </div>

            <div class="grid grid-cols-2 gap-3">
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Publisher</label>
                    <input type="text" id="modalPublisher" name="Book.Publisher" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
                </div>
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Publish Year</label>
                    <input type="number" id="modalPublishYear" name="Book.PublishYear" placeholder="2024" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
                </div>
            </div>

            <div class="flex justify-end gap-2 pt-4">
                <button type="button" onclick="closeBookModal()" class="px-4 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                    Cancel
                </button>
                <button type="submit" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg transition shadow-sm">
                    Save Book
                </button>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <script>
        function openBookModal() {
            document.getElementById('bookModalTitle').innerText = "Add New Book to Catalog";
            document.getElementById('modalBookId').value = "0";
            document.getElementById('modalTitle').value = "";
            document.getElementById('modalAuthor').value = "";
            document.getElementById('modalCategory').value = "";
            document.getElementById('modalISBN').value = "";
            document.getElementById('modalShelf').value = "";
            document.getElementById('modalTotalCopies').value = "1";
            document.getElementById('modalAvailableCopies').value = "1";
            document.getElementById('modalPublisher').value = "";
            document.getElementById('modalPublishYear').value = "";
            document.getElementById('bookModal').classList.remove('hidden');
        }

        function editBook(id, title, author, cat, isbn, shelf, total, avail, pub, year) {
            document.getElementById('bookModalTitle').innerText = "Edit Book: " + title;
            document.getElementById('modalBookId').value = id;
            document.getElementById('modalTitle').value = title;
            document.getElementById('modalAuthor').value = author;
            document.getElementById('modalCategory').value = cat;
            document.getElementById('modalISBN').value = isbn;
            document.getElementById('modalShelf').value = shelf;
            document.getElementById('modalTotalCopies').value = total;
            document.getElementById('modalAvailableCopies').value = avail;
            document.getElementById('modalPublisher').value = pub;
            document.getElementById('modalPublishYear').value = year > 0 ? year : "";
            document.getElementById('bookModal').classList.remove('hidden');
        }

        function closeBookModal() {
            document.getElementById('bookModal').classList.add('hidden');
        }
    </script>
}
```

## File: Pages/Admin/Users.cshtml
```razor
@page
@model eLibrary.Pages.Admin.UsersModel
@{
    ViewData["Title"] = "User & Staff Governance";
}

<div class="space-y-6">
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Staff &amp; User Governance</h1>
            <p class="text-sm text-slate-500 mt-1">Staff and Student account update, account activation, and soft-delete recovery.</p>
        </div>
        <div class="mt-4 sm:mt-0 flex gap-2">
            <button type="button" onclick="openAddUserModal()" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-xl shadow-sm transition">
                + Add User / Staff Member
            </button>
        </div>
    </div>

    <!-- Filter Bar (Real-time filtering, no standalone filter button) -->
    <form id="userFilterForm" method="get" class="bg-white dark:bg-slate-900 p-4 rounded-2xl border border-slate-200 dark:border-slate-800 shadow-sm flex flex-col sm:flex-row gap-3">
        <div class="flex-grow">
            <input type="text" id="userSearchInput" name="Search" value="@Model.Search" placeholder="Search by name, username, email, or UUID..." 
                   class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500" />
        </div>
        <div class="sm:w-48">
            <select id="userRoleSelect" name="Role" class="w-full px-3.5 py-2 rounded-xl border border-slate-300 dark:border-slate-700 dark:bg-slate-800 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-500">
                <option value="">All Roles</option>
                <option value="Admin" selected="@(Model.Role == "Admin" ? "selected" : null)">Admin</option>
                <option value="Librarian" selected="@(Model.Role == "Librarian" ? "selected" : null)">Librarian</option>
                <option value="Student" selected="@(Model.Role == "Student" ? "selected" : null)">Student</option>
            </select>
        </div>
        <div class="flex items-center gap-2">
            <input type="checkbox" id="showDeletedCheck" name="ShowDeleted" value="true" checked="@(Model.ShowDeleted ? "checked" : null)" onchange="this.form.submit()" class="rounded text-indigo-600" />
            <label for="showDeletedCheck" class="text-xs font-medium text-slate-600 dark:text-slate-300">Show Soft-Deleted</label>
        </div>
        @if (!string.IsNullOrEmpty(Model.Search) || !string.IsNullOrEmpty(Model.Role) || Model.ShowDeleted)
        {
            <div class="flex gap-2">
                <a asp-page="./Users" class="px-3 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-xl text-sm font-semibold transition">Clear</a>
            </div>
        }
    </form>

    <!-- Users Table -->
    <div class="bg-white dark:bg-slate-900 rounded-3xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
        <div class="max-h-[34rem] overflow-auto">
            <table class="w-full text-left border-collapse text-sm">
                <thead class="sticky top-0 z-10">
                    <tr class="bg-slate-50 dark:bg-slate-800 border-b border-slate-200 dark:border-slate-700 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                        <th class="py-3 px-4 whitespace-nowrap">User</th>
                        <th class="py-3 px-4 whitespace-nowrap">Role</th>
                        <th class="py-3 px-4 whitespace-nowrap">UUID</th>
                        <th class="py-3 px-4 whitespace-nowrap">Status</th>
                        <th class="py-3 px-4 text-right whitespace-nowrap">Actions</th>
                    </tr>
                </thead>
                <tbody class="divide-y divide-slate-100 dark:divide-slate-800">
                    @foreach (var user in Model.Users)
                    {
                        <tr data-user-row
                            data-search="@($"{user.FullName} {user.Username} {user.Email} {user.UserUuid}".ToLowerInvariant())"
                            data-role="@user.Role.ToLowerInvariant()"
                            class="hover:bg-slate-50/70 dark:hover:bg-slate-800/60 transition @(user.IsDeleted ? "bg-rose-50/40 opacity-70" : "")">
                            <td class="py-3.5 px-4">
                                <div class="font-bold text-slate-900 flex items-center gap-2">
                                    <span>@user.FullName</span>
                                    @if (user.IsDeleted)
                                    {
                                        <span class="px-1.5 py-0.5 rounded text-[10px] bg-rose-200 text-rose-800 font-bold uppercase">Deleted</span>
                                    }
                                </div>
                                <div class="text-xs text-slate-500">@@@user.Username | @user.Email</div>
                            </td>
                            <td class="py-3.5 px-4">
                                @if (user.Role == "Admin")
                                {
                                    <span class="px-2.5 py-0.5 rounded-full text-xs font-bold bg-purple-100 text-purple-800">Admin</span>
                                }
                                else if (user.Role == "Librarian")
                                {
                                    <span class="px-2.5 py-0.5 rounded-full text-xs font-bold bg-indigo-100 text-indigo-800">Librarian</span>
                                }
                                else
                                {
                                    <span class="px-2.5 py-0.5 rounded-full text-xs font-medium bg-slate-100 text-slate-700">Student</span>
                                }
                            </td>
                            <td class="py-3.5 px-4 font-mono text-xs text-slate-600">@user.UserUuid</td>
                            <td class="py-3.5 px-4">
                                @if (user.Status == UserStatuses.Active)
                                {
                                    <span class="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-emerald-100 text-emerald-800">Active</span>
                                }
                                else
                                {
                                    <span class="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-rose-100 text-rose-800">Inactive</span>
                                }
                            </td>
                            <td class="py-3.5 px-4 text-right space-x-2">
                                @if (!user.IsDeleted)
                                {
                                    <button type="button" onclick="editUser(@user.UserId, '@user.FullName.Replace("'", "\\'") ', '@user.Username', '@user.Email', '@user.Role', '@user.Status')" 
                                            class="px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition" title="Edit User">
                                                <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                                          d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z">
                                                    </path>
                                                </svg>

                                    </button>
                                    <form method="post" asp-page-handler="ToggleStatus" class="inline">
                                        <input type="hidden" name="userId" value="@user.UserId" />
                                        <button type="submit" class="px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                                            @(user.Status == UserStatuses.Active ? "Disable" : "Enable")
                                        </button>
                                    </form>
                                    <form method="post" asp-page-handler="SoftDelete" class="inline" onsubmit="return confirm('Soft-delete this user?');">
                                        <input type="hidden" name="userId" value="@user.UserId" />
                                        <button type="submit" class="px-3 py-1.5 bg-rose-50 hover:bg-rose-100 text-rose-700 text-xs font-semibold rounded-lg transition" title="Delete User">
                                                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                                              d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16">
                                                        </path>
                                                    </svg>

                                        </button>
                                    </form>
                                }
                                else
                                {
                                    <form method="post" asp-page-handler="Restore" class="inline">
                                        <input type="hidden" name="userId" value="@user.UserId" />
                                        <button type="submit" class="px-3 py-1.5 bg-emerald-50 hover:bg-emerald-100 text-emerald-700 text-xs font-semibold rounded-lg transition">
                                            Restore
                                        </button>
                                    </form>
                                }
                            </td>
                        </tr>
                    }
                </tbody>
            </table>
        </div>
    </div>
</div>

<!-- Add/Edit User Modal -->
<div id="userModal" class="hidden fixed inset-0 bg-slate-900/50 backdrop-blur-sm z-50 flex items-center justify-center p-4">
    <div class="bg-white rounded-3xl max-w-md w-full p-6 shadow-2xl border border-slate-200">
        <h3 id="userModalTitle" class="text-lg font-bold text-slate-900 mb-4">Add User / Staff</h3>
        
        <form method="post" asp-page-handler="SaveUser" class="space-y-3">
            <input type="hidden" id="modalUserId" name="UserId" value="0" />

            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Full Name</label>
                <input type="text" id="modalFullName" name="FullName" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm focus:ring-2 focus:ring-indigo-500" />
            </div>

            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Username</label>
                <input type="text" id="modalUsername" name="Username" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
            </div>

            <div>
                <label class="block text-xs font-semibold text-slate-700 mb-1">Email</label>
                <input type="email" id="modalEmail" name="Email" required class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
            </div>

            <div class="grid grid-cols-2 gap-3">
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Role</label>
                    <select id="modalRole" name="Role" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm">
                        <option value="Student">Student</option>
                        <option value="Librarian">Librarian</option>
                        <option value="Admin">Admin</option>
                    </select>
                </div>
                <div>
                    <label class="block text-xs font-semibold text-slate-700 mb-1">Status</label>
                    <select id="modalStatus" name="Status" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm">
                        <option value="Active">Active</option>
                        <option value="Inactive">Inactive</option>
                    </select>
                </div>
            </div>

            <div id="passwordFieldContainer">
                <label class="block text-xs font-semibold text-slate-700 mb-1">Password <span id="passwordOptionalNote" class="font-normal text-slate-400 hidden">(leave blank to keep current)</span></label>
                <input type="password" id="modalPassword" name="Password" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
            </div>

            <div class="flex justify-end gap-2 pt-4">
                <button type="button" onclick="closeUserModal()" class="px-4 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                    Cancel
                </button>
                <button type="submit" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg transition shadow-sm">
                    Save User
                </button>
            </div>
        </form>
    </div>
</div>

@section Scripts {
    <script>
        function openAddUserModal() {
            document.getElementById('userModalTitle').innerText = "Add User / Staff";
            document.getElementById('modalUserId').value = "0";
            document.getElementById('modalFullName').value = "";
            document.getElementById('modalUsername').value = "";
            document.getElementById('modalEmail').value = "";
            document.getElementById('modalRole').value = "Librarian";
            document.getElementById('modalStatus').value = "Active";
            document.getElementById('modalPassword').required = true;
            document.getElementById('passwordOptionalNote').classList.add('hidden');
            document.getElementById('userModal').classList.remove('hidden');
        }

        function editUser(id, fullName, username, email, role, status) {
            document.getElementById('userModalTitle').innerText = "Edit User: " + username;
            document.getElementById('modalUserId').value = id;
            document.getElementById('modalFullName').value = fullName;
            document.getElementById('modalUsername').value = username;
            document.getElementById('modalEmail').value = email;
            document.getElementById('modalRole').value = role;
            document.getElementById('modalStatus').value = status;
            document.getElementById('modalPassword').required = false;
            document.getElementById('passwordOptionalNote').classList.remove('hidden');
            document.getElementById('userModal').classList.remove('hidden');
        }

        function closeUserModal() {
            document.getElementById('userModal').classList.add('hidden');
        }

        // Real-time user filtering
        (function () {
            const searchInput = document.getElementById('userSearchInput');
            const roleSelect = document.getElementById('userRoleSelect');
            const rows = document.querySelectorAll('[data-user-row]');

            function applyFilters() {
                const q = (searchInput?.value || '').trim().toLowerCase();
                const role = (roleSelect?.value || '').trim().toLowerCase();
                rows.forEach(row => {
                    const matchSearch = !q || (row.dataset.search || '').includes(q);
                    const matchRole = !role || row.dataset.role === role;
                    row.classList.toggle('hidden', !(matchSearch && matchRole));
                });
            }

            searchInput?.addEventListener('input', applyFilters);
            roleSelect?.addEventListener('change', applyFilters);
        })();
    </script>
}
```

## File: Pages/Librarian/Circulation.cshtml
```razor
@page
@model eLibrary.Pages.Librarian.CirculationModel
@{
    ViewData["Title"] = "Circulation Desk";
}

<div class="space-y-6">
    <!-- Header -->
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Circulation &amp; Lending Desk</h1>
            <p class="text-sm text-slate-500 mt-1">Instant student barcode/QR scanner, hold approvals, checkout fulfillment, and returns.</p>
        </div>
        <div class="mt-4 sm:mt-0 flex gap-2">
            <button type="button" onclick="openScannerModal()" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-xl flex items-center gap-2 shadow-sm transition">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4v1m6 11h2m-6 0h-2v4m0-11v3m0 0h.01M12 12h4.01M16 20h4M4 12h4m12 0h.01M5 8h2a1 1 0 001-1V5a1 1 0 00-1-1H5a1 1 0 00-1 1v2a1 1 0 001 1zm12 0h2a1 1 0 001-1V5a1 1 0 00-1-1h-2a1 1 0 00-1 1v2a1 1 0 001 1zM5 20h2a1 1 0 001-1v-2a1 1 0 00-1-1H5a1 1 0 00-1 1v2a1 1 0 001 1z"></path>
                </svg>
                Scan Student QR Code
            </button>
        </div>
    </div>

    <!-- Student Lookup Form -->
    <div class="bg-white p-6 rounded-3xl border border-slate-200 shadow-sm">
        <form method="get" class="flex flex-col sm:flex-row gap-3">
            <div class="flex-grow">
                <label class="block text-xs font-semibold uppercase text-slate-500 mb-1">Lookup Patron (Scan UUID, User ID, or Username)</label>
                <div class="relative">
                    <input type="text" id="patronQueryInput" name="PatronQuery" value="@Model.PatronQuery" placeholder="Enter student UUID (e.g. STU-88219-X9), ID, or username..." 
                           class="w-full pl-10 pr-4 py-2.5 rounded-xl border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 text-sm font-mono" />
                    <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
                        <svg class="h-5 w-5 text-slate-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"></path>
                        </svg>
                    </div>
                </div>
            </div>
            <div class="self-end flex gap-2">
                <button type="submit" class="px-6 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white rounded-xl text-sm font-semibold transition shadow-sm cursor-pointer">
                    Load Patron
                </button>
                @if (Model.SelectedStudent != null)
                {
                    <a asp-page="./Circulation" class="px-4 py-2.5 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-xl text-sm font-semibold transition">
                        Clear
                    </a>
                }
            </div>
        </form>

        <!-- Patron List View (Default full list with real-time filtering & overflow-auto) -->
        <div class="mt-5">
            <div class="flex items-center justify-between mb-2">
                <h2 class="text-xs font-semibold uppercase tracking-wider text-slate-500">Patrons (@Model.Patrons.Count)</h2>
                <span id="patronFilterCount" class="text-xs text-slate-400"></span>
            </div>
            <div class="max-h-72 overflow-auto border border-slate-200 dark:border-slate-700 rounded-2xl">
                <table class="min-w-full divide-y divide-slate-200 dark:divide-slate-700 text-sm">
                    <thead class="bg-slate-50 dark:bg-slate-800 sticky top-0">
                        <tr>
                            <th class="px-4 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase whitespace-nowrap">Name</th>
                            <th class="px-4 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase whitespace-nowrap">Username</th>
                            <th class="px-4 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase whitespace-nowrap">UUID</th>
                            <th class="px-4 py-2.5 text-left text-xs font-semibold text-slate-500 uppercase whitespace-nowrap">Status</th>
                        </tr>
                    </thead>
                    <tbody id="patronListBody" class="divide-y divide-slate-100 dark:divide-slate-800 bg-white dark:bg-slate-900">
                        @foreach (var patron in Model.Patrons)
                        {
                            var isSelected = Model.SelectedStudent?.UserId == patron.UserId;
                            <tr data-patron-row
                                data-search="@($"{patron.FullName} {patron.Username} {patron.UserUuid} {patron.Email} {patron.UserId}".ToLowerInvariant())"
                                onclick="window.location.href='@Url.Page("./Circulation", new { PatronQuery = patron.UserUuid })'"
                                class="cursor-pointer transition @(isSelected ? "bg-indigo-50 dark:bg-indigo-950/40" : "hover:bg-slate-50 dark:hover:bg-slate-800/60")">
                                <td class="px-4 py-2.5 font-medium text-slate-900 dark:text-slate-100 whitespace-nowrap">@patron.FullName</td>
                                <td class="px-4 py-2.5 text-slate-600 dark:text-slate-300 font-mono text-xs whitespace-nowrap">@patron.Username</td>
                                <td class="px-4 py-2.5 text-slate-500 dark:text-slate-400 font-mono text-xs whitespace-nowrap">@patron.UserUuid</td>
                                <td class="px-4 py-2.5 whitespace-nowrap">
                                    <span class="px-2 py-0.5 rounded-full text-xs font-semibold bg-emerald-50 text-emerald-700 border border-emerald-200">@patron.Status</span>
                                </td>
                            </tr>
                        }
                    </tbody>
                </table>
            </div>
        </div>
    </div>

    @if (Model.SelectedStudent != null)
    {
        <!-- Loaded Student Profile Card -->
        <div class="bg-white p-6 rounded-3xl border border-indigo-200 shadow-sm">
            <div class="flex flex-col sm:flex-row sm:items-center justify-between pb-4 border-b border-slate-100 gap-4">
                <div class="flex items-center gap-4">
                    <div class="w-14 h-14 bg-indigo-100 text-indigo-700 font-bold text-xl rounded-2xl flex items-center justify-center">
                        @Model.SelectedStudent.FullName.Substring(0, 1)
                    </div>
                    <div>
                        <div class="flex items-center gap-2">
                            <h2 class="text-xl font-bold text-slate-900">@Model.SelectedStudent.FullName</h2>
                            <span class="px-2.5 py-0.5 rounded-full text-xs font-semibold bg-emerald-50 text-emerald-700 border border-emerald-200">
                                @Model.SelectedStudent.Status
                            </span>
                        </div>
                        <p class="text-xs text-slate-500 font-mono mt-0.5">UUID: @Model.SelectedStudent.UserUuid | Email: @Model.SelectedStudent.Email | ID: #@Model.SelectedStudent.UserId</p>
                    </div>
                </div>

                <div class="flex items-center gap-6 text-right">
                    <div>
                        <div class="text-xs text-slate-400 uppercase font-semibold">Active Loans</div>
                        <div class="text-xl font-bold text-slate-800">@Model.ActiveLoans.Count <span class="text-xs text-slate-400">/ @Model.MaxBorrowLimit</span></div>
                    </div>
                    <div>
                        <div class="text-xs text-slate-400 uppercase font-semibold">Outstanding Fine</div>
                        <div class="text-xl font-bold @(Model.TotalFine > 0 ? "text-rose-600" : "text-emerald-600")">
                            ₱@Model.TotalFine.ToString("F2")
                        </div>
                    </div>
                </div>
            </div>

            <!-- New Checkout & Hold Fulfillment Section -->
            <div class="mt-6 pt-2">
                <h3 class="text-sm font-bold text-slate-800 uppercase tracking-wider mb-3">Issue New Book / Direct Checkout</h3>
                <form method="post" asp-page-handler="DirectCheckout" class="flex flex-col sm:flex-row gap-3" data-confirm="Issue this book to @Model.SelectedStudent.FullName?" data-confirm-title="Confirm Checkout" data-confirm-text="Issue Book">
                    <input type="hidden" name="studentId" value="@Model.SelectedStudent.UserId" />
                    <input type="hidden" name="patronQuery" value="@Model.PatronQuery" />
                    
                    <div class="flex-grow">
                        <select name="bookId" required class="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 text-sm">
                            <option value="">Select an available book from catalog...</option>
                            @foreach (var book in Model.AvailableBooks)
                            {
                                <option value="@book.BookId">@book.Title (by @book.Author) — ISBN: @book.ISBN [Avail: @book.AvailableCopies, Shelf: @book.ShelfLocation]</option>
                            }
                        </select>
                    </div>

                    <div class="sm:w-48">
                        <input type="date" name="customDueDate" class="w-full px-3.5 py-2.5 rounded-xl border border-slate-300 focus:outline-none focus:ring-2 focus:ring-indigo-500 text-sm" title="Optional custom due date" />
                    </div>

                    <button type="submit" class="px-6 py-2.5 bg-emerald-600 hover:bg-emerald-700 text-white rounded-xl text-sm font-semibold transition shadow-sm whitespace-nowrap">
                        Issue Book
                    </button>
                </form>
            </div>

            <!-- Pending Holds for Approval -->
            @if (Model.PendingHolds.Any())
            {
                <div class="mt-8 pt-6 border-t border-slate-100">
                    <h3 class="text-sm font-bold text-amber-800 uppercase tracking-wider mb-3 flex items-center gap-2">
                       Pending Hold Requests Waiting For Pickup (@Model.PendingHolds.Count)
                    </h3>
                    <div class="space-y-3">
                        @foreach (var hold in Model.PendingHolds)
                        {
                            <div class="p-4 rounded-2xl bg-amber-50/70 border border-amber-200 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
                                <div>
                                    <div class="font-bold text-slate-900 text-sm">@hold.Book.Title</div>
                                    <div class="text-xs text-slate-600">Reserved on @hold.RequestDate.ToString("MMM dd, yyyy HH:mm") | Shelf: @(hold.Book.ShelfLocation ?? "General") | Stock: @hold.Book.AvailableCopies</div>
                                </div>
                                <div class="flex items-center gap-2">
                                    <form method="post" asp-page-handler="ApproveHold" class="inline">
                                        <input type="hidden" name="holdTransactionId" value="@hold.TransactionId" />
                                        <input type="hidden" name="studentId" value="@Model.SelectedStudent.UserId" />
                                        <input type="hidden" name="bookId" value="@hold.BookId" />
                                        <input type="hidden" name="patronQuery" value="@Model.PatronQuery" />
                                        <button type="submit" class="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-semibold rounded-lg shadow-sm transition">
                                            Approve &amp; Checkout
                                        </button>
                                    </form>
                                    <form method="post" asp-page-handler="CancelHold" class="inline">
                                        <input type="hidden" name="transactionId" value="@hold.TransactionId" />
                                        <input type="hidden" name="patronQuery" value="@Model.PatronQuery" />
                                        <button type="submit" class="px-3 py-2 bg-white border border-rose-300 text-rose-700 hover:bg-rose-50 text-xs font-semibold rounded-lg transition">
                                            Cancel Hold
                                        </button>
                                    </form>
                                </div>
                            </div>
                        }
                    </div>
                </div>
            }

            <!-- Active Borrowings Table with Return & Fine Handling -->
            <div class="mt-8 pt-6 border-t border-slate-100">
                <h3 class="text-sm font-bold text-slate-800 uppercase tracking-wider mb-3">Active Borrowings &amp; Returns</h3>
                @if (!Model.ActiveLoans.Any())
                {
                    <p class="text-xs text-slate-500 py-3">No current active loans for this student.</p>
                }
                else
                {
                    <div class="overflow-x-auto">
                        <table class="w-full text-left border-collapse text-sm">
                            <thead>
                                <tr class="border-b border-slate-200 text-xs font-semibold text-slate-400 uppercase">
                                    <th class="py-2.5 px-3">Book</th>
                                    <th class="py-2.5 px-3">Borrowed</th>
                                    <th class="py-2.5 px-3">Due Date</th>
                                    <th class="py-2.5 px-3">Status / Penalty</th>
                                    <th class="py-2.5 px-3 text-right">Circulation Actions</th>
                                </tr>
                            </thead>
                            <tbody class="divide-y divide-slate-100">
                                @foreach (var loan in Model.ActiveLoans)
                                {
                                    bool isOverdue = loan.DueDate.HasValue && loan.DueDate.Value < DateTime.UtcNow;
                                    <tr class="hover:bg-slate-50 transition">
                                        <td class="py-3 px-3">
                                            <div class="font-bold text-slate-900">@loan.Book.Title</div>
                                            <div class="text-xs text-slate-500">ISBN: @loan.Book.ISBN</div>
                                        </td>
                                        <td class="py-3 px-3 text-xs text-slate-600">@(loan.BorrowDate?.ToString("yyyy-MM-dd") ?? "—")</td>
                                        <td class="py-3 px-3 text-xs font-semibold @(isOverdue ? "text-rose-600" : "text-slate-800")">
                                            @(loan.DueDate?.ToString("yyyy-MM-dd") ?? "—")
                                        </td>
                                        <td class="py-3 px-3">
                                            @if (isOverdue)
                                            {
                                                <span class="px-2.5 py-1 rounded-full text-xs font-bold bg-rose-100 text-rose-700">
                                                    Overdue (₱@loan.FineAmount.ToString("F2") fine)
                                                </span>
                                            }
                                            else
                                            {
                                                <span class="px-2.5 py-1 rounded-full text-xs font-medium bg-emerald-100 text-emerald-800">
                                                    On Schedule
                                                </span>
                                            }
                                        </td>
                                        <td class="py-3 px-3 text-right space-x-2">
                                            <!-- Standard Return / Return with waiver modal -->
                                            <button type="button" onclick="openReturnModal(@loan.TransactionId, '@loan.Book.Title.Replace("'", "\\'") ', @loan.FineAmount)" 
                                                    class="px-3 py-1.5 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg shadow-sm transition">
                                                Process Return
                                            </button>
                                            <form method="post" asp-page-handler="Renew" class="inline">
                                                <input type="hidden" name="transactionId" value="@loan.TransactionId" />
                                                <input type="hidden" name="patronQuery" value="@Model.PatronQuery" />
                                                <button type="submit" class="px-3 py-1.5 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                                                    Extend Due
                                                </button>
                                            </form>
                                        </td>
                                    </tr>
                                }
                            </tbody>
                        </table>
                    </div>
                }
            </div>
        </div>
    }
</div>

<!-- Return & Fine Modal -->
<div id="returnModal" class="hidden fixed inset-0 bg-slate-900/50 backdrop-blur-sm z-50 flex items-center justify-center p-4">
    <div class="bg-white rounded-2xl max-w-md w-full p-6 shadow-xl border border-slate-200">
        <h3 class="text-lg font-bold text-slate-900">Process Book Return</h3>
        <p id="modalBookTitle" class="text-sm text-slate-600 mt-1 font-medium"></p>
        
        <form method="post" asp-page-handler="ReturnBook" class="mt-4 space-y-4">
            <input type="hidden" id="modalTransactionId" name="transactionId" />
            <input type="hidden" name="patronQuery" value="@Model.PatronQuery" />

            <div id="fineWarningBox" class="p-3 rounded-xl bg-rose-50 border border-rose-200 text-rose-800 text-sm hidden">
                <div class="font-bold">Calculated Overdue Fine: <span id="modalFineDisplay">₱0.00</span></div>
                <p class="text-xs mt-1">Collect cash payment or check the box below to waive.</p>
            </div>

            <div class="flex items-center gap-2">
                <input type="checkbox" id="waiveFineCheck" name="waiveFine" value="true" class="h-4 w-4 text-indigo-600 rounded border-slate-300" />
                <label for="waiveFineCheck" class="text-sm font-medium text-slate-700">Waive Fine (Administrative override)</label>
            </div>

            <div>
                <label class="block text-xs font-semibold text-slate-600 mb-1">Reason / Note (Logged in Audit Trail)</label>
                <input type="text" name="reason" placeholder="e.g. Paid in full / Medical exemption" class="w-full px-3 py-2 rounded-lg border border-slate-300 text-sm" />
            </div>

            <div class="flex justify-end gap-2 pt-2">
                <button type="button" onclick="closeReturnModal()" class="px-4 py-2 bg-slate-100 hover:bg-slate-200 text-slate-700 text-xs font-semibold rounded-lg transition">
                    Cancel
                </button>
                <button type="submit" class="px-4 py-2 bg-emerald-600 hover:bg-emerald-700 text-white text-xs font-semibold rounded-lg transition shadow-sm">
                    Confirm Return
                </button>
            </div>
        </form>
    </div>
</div>

<!-- Webcam QR Scanner Modal (html5-qrcode) -->
<div id="scannerModal" class="hidden fixed inset-0 bg-slate-900/60 backdrop-blur-sm z-50 flex items-center justify-center p-4">
    <div class="bg-white rounded-3xl max-w-lg w-full p-6 shadow-2xl border border-slate-200">
        <div class="flex items-center justify-between pb-3 border-b border-slate-100">
            <div>
                <h3 class="text-base font-bold text-slate-900">Scan Student Library Pass</h3>
                <p class="text-xs text-slate-500">Hold QR code in front of camera or test scan below</p>
            </div>
            <button type="button" onclick="closeScannerModal()" class="text-slate-400 hover:text-slate-700 text-xl font-bold">&times;</button>
        </div>

        <div class="my-4">
            <div id="qr-reader" class="w-full rounded-2xl overflow-hidden bg-slate-100 min-h-[260px] flex items-center justify-center">
                <span class="text-xs text-slate-400">Webcam viewfinder initializing...</span>
            </div>
            <div id="qr-reader-file" class="hidden"></div>
        </div>

        <!-- Upload QR Code Image -->
        <div class="mb-4 p-3 rounded-2xl border border-dashed border-slate-300 dark:border-slate-700 bg-slate-50 dark:bg-slate-800/60 text-center">
            <label for="qrImageUpload" class="inline-flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-xl cursor-pointer transition shadow-sm">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-8l-4-4m0 0L8 8m4-4v12"></path>
                </svg>
                Upload QR Code Image
            </label>
            <input type="file" id="qrImageUpload" accept="image/*" class="hidden" onchange="scanQrFromFile(this)" />
            <p class="text-[11px] text-slate-500 mt-1.5">Or upload a PNG/JPG QR code image to scan</p>
            <p id="qrUploadStatus" class="text-xs mt-1.5 hidden"></p>
        </div>

        <!-- Simulated quick scanner test buttons (for testing only)
        <div class="pt-3 border-t border-slate-100 text-center">
            <span class="text-xs text-slate-400 font-medium block mb-2">Simulate Hardware Barcode/QR Scan:</span>
            <div class="flex justify-center gap-2 flex-wrap">
                <button type="button" onclick="simulateScan('STU-88219-X9')" class="px-3 py-1 bg-indigo-50 text-indigo-700 text-xs font-mono rounded-lg hover:bg-indigo-100 border border-indigo-200">
                    STU-88219-X9 (John)
                </button>
                <button type="button" onclick="simulateScan('STU-77412-B3')" class="px-3 py-1 bg-indigo-50 text-indigo-700 text-xs font-mono rounded-lg hover:bg-indigo-100 border border-indigo-200">
                    STU-77412-B3 (Emily)
                </button>
            </div>
        </div> 
        -->
    </div>
</div>

@section Scripts {
    <!-- html5-qrcode script -->
    <script src="https://unpkg.com/html5-qrcode"></script>
    <script>
        let html5QrCodeScanner = null;

        function openScannerModal() {
            document.getElementById('scannerModal').classList.remove('hidden');
            if (typeof Html5Qrcode !== 'undefined') {
                html5QrCodeScanner = new Html5Qrcode("qr-reader");
                html5QrCodeScanner.start(
                    { facingMode: "environment" },
                    { fps: 10, qrbox: { width: 250, height: 250 } },
                    (decodedText) => {
                        html5QrCodeScanner.stop();
                        simulateScan(decodedText);
                    },
                    (errorMessage) => {}
                ).catch(err => {
                    document.getElementById('qr-reader').innerHTML = `
                        <div class="p-4 text-center text-xs text-slate-500">
                            Camera permission unavailable or running without webcam.<br/>
                            Use the instant test buttons below or enter the UUID directly!
                        </div>`;
                });
            }
        }

        function closeScannerModal() {
            document.getElementById('scannerModal').classList.add('hidden');
            const statusEl = document.getElementById('qrUploadStatus');
            if (statusEl) {
                statusEl.classList.add('hidden');
                statusEl.textContent = '';
            }
            if (html5QrCodeScanner) {
                try {
                    const stopResult = html5QrCodeScanner.stop();
                    if (stopResult && typeof stopResult.catch === 'function') {
                        stopResult.catch(() => {});
                    }
                } catch (e) {}
            }
        }

        function simulateScan(uuid) {
            closeScannerModal();
            document.getElementById('patronQueryInput').value = uuid;
            document.getElementById('patronQueryInput').form.submit();
        }

        async function scanQrFromFile(input) {
            const file = input?.files?.[0];
            const statusEl = document.getElementById('qrUploadStatus');
            if (!file) return;

            if (typeof Html5Qrcode === 'undefined') {
                if (statusEl) {
                    statusEl.textContent = 'QR scanner library is still loading. Please try again.';
                    statusEl.className = 'text-xs mt-1.5 text-rose-600';
                    statusEl.classList.remove('hidden');
                }
                return;
            }

            if (statusEl) {
                statusEl.textContent = 'Scanning uploaded QR image...';
                statusEl.className = 'text-xs mt-1.5 text-indigo-600';
                statusEl.classList.remove('hidden');
            }

            try {
                if (html5QrCodeScanner) {
                    try {
                        await html5QrCodeScanner.stop();
                    } catch (e) {}
                }

                const fileScanner = new Html5Qrcode("qr-reader-file");
                const decodedText = await fileScanner.scanFile(file, false);
                simulateScan(decodedText);
            } catch (err) {
                if (statusEl) {
                    statusEl.textContent = 'Could not detect a valid QR code in that image. Please try another image.';
                    statusEl.className = 'text-xs mt-1.5 text-rose-600';
                    statusEl.classList.remove('hidden');
                }
            } finally {
                input.value = '';
            }
        }

        function openReturnModal(txId, title, fine) {
            document.getElementById('modalTransactionId').value = txId;
            document.getElementById('modalBookTitle').innerText = title;
            const fineBox = document.getElementById('fineWarningBox');
            if (fine > 0) {
                fineBox.classList.remove('hidden');
                document.getElementById('modalFineDisplay').innerText = '₱' + fine.toFixed(2);
            } else {
                fineBox.classList.add('hidden');
            }
            document.getElementById('returnModal').classList.remove('hidden');
        }

        function closeReturnModal() {
            document.getElementById('returnModal').classList.add('hidden');
        }

        // Real-time patron list filtering
        (function () {
            const input = document.getElementById('patronQueryInput');
            const rows = document.querySelectorAll('[data-patron-row]');
            const countEl = document.getElementById('patronFilterCount');
            if (!input || !rows.length) return;

            function filterPatrons() {
                const q = input.value.trim().toLowerCase();
                let visible = 0;
                rows.forEach(row => {
                    const match = !q || (row.dataset.search || '').includes(q);
                    row.classList.toggle('hidden', !match);
                    if (match) visible++;
                });
                if (countEl) {
                    countEl.textContent = q ? `Showing ${visible} of ${rows.length}` : '';
                }
            }

            input.addEventListener('input', filterPatrons);
            filterPatrons();
        })();
    </script>
}
```

## File: Pages/Student/Catalog.cshtml
```razor
@page
@model eLibrary.Pages.Student.CatalogModel
@{
    ViewData["Title"] = "Book Catalog";
}

<div class="space-y-6">
    <!-- Header -->
    <div class="sm:flex sm:items-center sm:justify-between">
        <div>
            <h1 class="text-2xl font-bold text-slate-900 tracking-tight">Library Catalog</h1>
            <p class="text-sm text-slate-500 mt-1">Search our collection, verify real-time shelf locations, and request book reservations.</p>
        </div>
        <div class="mt-4 sm:mt-0">
            <span class="inline-flex items-center gap-1.5 px-3 py-1 text-xs font-medium text-indigo-700">
               
                Hold Limit: @Model.ActiveBorrowCount / @Model.MaxBorrowLimit Books
            </span>
        </div>
    </div>

    <!-- Search & Filter Bar -->
    <form method="get" class="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm flex flex-col sm:flex-row gap-3">
        <div class="flex-grow">
            <input type="text" id="catalogSearchInput" name="Search" value="@Model.Search" placeholder="Search by title, author, or ISBN..." 
                   class="w-full px-3.5 py-2.5 rounded-lg border border-slate-300 dark:border-slate-700 dark:bg-slate-800 focus:outline-none focus:ring-2 focus:ring-indigo-500 text-sm" />
        </div>
        <div class="sm:w-64">
            <select id="catalogCategorySelect" name="Category" class="w-full px-3.5 py-2.5 rounded-lg border border-slate-300 dark:border-slate-700 dark:bg-slate-800 focus:outline-none focus:ring-2 focus:ring-indigo-500 text-sm">
                <option value="">All Categories</option>
                @foreach (var cat in Model.Categories)
                {
                    <option value="@cat" selected="@(Model.Category == cat ? "selected" : null)">@cat</option>
                }
            </select>
        </div>
        <div class="flex gap-2">
            <button type="submit" class="px-5 py-2.5 bg-indigo-600 hover:bg-indigo-700 text-white rounded-lg text-sm font-medium transition shadow-sm cursor-pointer">
                Search
            </button>
            @if (!string.IsNullOrEmpty(Model.Search) || !string.IsNullOrEmpty(Model.Category))
            {
                <a asp-page="./Catalog" class="px-4 py-2.5 bg-slate-100 hover:bg-slate-200 text-slate-700 rounded-lg text-sm font-medium transition">
                    Clear
                </a>
            }
        </div>
    </form>

    <!-- Catalog Grid (Vertical Scroll) -->
    <div class="max-h-[42rem] overflow-y-auto pr-1">
        <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        @if (!Model.Books.Any())
        {
            <div class="col-span-full bg-white p-12 text-center rounded-2xl border border-slate-200">
                <svg class="w-12 h-12 text-slate-400 mx-auto mb-3" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                </svg>
                <h3 class="text-base font-semibold text-slate-800">No books found</h3>
                <p class="text-sm text-slate-500 mt-1">Try searching with different keywords or clearing your category filter.</p>
            </div>
        }

        @foreach (var book in Model.Books)
        {
            bool isAvailable = book.AvailableCopies > 0;
            bool alreadyRequested = Model.UserBookHolds.Contains(book.BookId);

            <div data-book-card
                 data-search="@($"{book.Title} {book.Author} {book.ISBN} {book.Category}".ToLowerInvariant())"
                 data-category="@book.Category.ToLowerInvariant()"
                 class="bg-white dark:bg-slate-900 rounded-2xl border border-slate-200 dark:border-slate-800 shadow-sm flex flex-col justify-between overflow-hidden hover:border-indigo-300 transition">
                <div class="p-6">
                    <div class="flex items-start justify-between gap-2 mb-2">
                        <span class="inline-block px-2.5 py-0.5 rounded-full text-xs font-medium bg-slate-100 text-slate-700">
                            @book.Category
                        </span>
                        @if (isAvailable)
                        {
                            <span class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium bg-emerald-50 text-emerald-700 border border-emerald-200">
                                Available :@book.AvailableCopies
                            </span>
                        }
                        else
                        {
                            <span class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium bg-rose-50 text-rose-700 border border-rose-200">
                                <span class="w-1.5 h-1.5 rounded-full bg-rose-500"></span> Out of Stock
                            </span>
                        }
                    </div>

                    <h3 class="text-lg font-bold text-slate-900 line-clamp-2" title="@book.Title">@book.Title</h3>
                    <p class="text-sm font-medium text-slate-600 mt-1">by @book.Author</p>

                    <div class="mt-4 pt-4 border-t border-slate-100 space-y-1.5 text-xs text-slate-500">
                        <div class="flex justify-between">
                            <span>ISBN:</span>
                            <span class="font-mono text-slate-700">@(book.ISBN ?? "N/A")</span>
                        </div>
                        <div class="flex justify-between">
                            <span>Shelf Location:</span>
                            <span class="font-medium text-indigo-700">@(book.ShelfLocation ?? "General Stacks")</span>
                        </div>
                        <div class="flex justify-between">
                            <span>Publisher &amp; Year:</span>
                            <span>@(book.Publisher ?? "Unknown") (@(book.PublishYear?.ToString() ?? "—"))</span>
                        </div>
                    </div>
                </div>

                <div class="px-6 py-4 bg-slate-50 border-t border-slate-100 flex items-center justify-between">
                    <span class="text-xs text-slate-500">Total: @book.TotalCopies copies</span>

                    @if (alreadyRequested)
                    {
                        <span class="px-3 py-1.5 rounded-lg text-xs font-semibold bg-amber-50 text-amber-700 border border-amber-200">
                            Hold Active
                        </span>
                    }
                    else if (isAvailable)
                    {
                        <form method="post" asp-page-handler="RequestHold">
                            <input type="hidden" name="bookId" value="@book.BookId" />
                            <button type="submit" class="px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-lg shadow-sm transition">
                                Request Hold
                            </button>
                        </form>
                    }
                    else
                    {
                        <button disabled class="px-4 py-2 bg-slate-200 text-slate-400 text-xs font-semibold rounded-lg cursor-not-allowed">
                            Unavailable
                        </button>
                    }
                </div>
            </div>
        }
        </div>
    </div>
</div>

@section Scripts {
    <script>
        (function () {
            const searchInput = document.getElementById('catalogSearchInput');
            const categorySelect = document.getElementById('catalogCategorySelect');
            const cards = document.querySelectorAll('[data-book-card]');

            function applyFilters() {
                const q = (searchInput?.value || '').trim().toLowerCase();
                const cat = (categorySelect?.value || '').trim().toLowerCase();
                cards.forEach(card => {
                    const matchSearch = !q || (card.dataset.search || '').includes(q);
                    const matchCat = !cat || card.dataset.category === cat;
                    card.classList.toggle('hidden', !(matchSearch && matchCat));
                });
            }

            searchInput?.addEventListener('input', applyFilters);
            categorySelect?.addEventListener('change', applyFilters);
        })();
    </script>
}
```

## File: Pages/Shared/_Layout.cshtml
```razor
@using System.Security.Claims
@{
    var isAuthenticated = User.Identity?.IsAuthenticated == true;
    var userName = User.Identity?.Name ?? "User";
    var fullName = User.FindFirst("FullName")?.Value ?? User.Identity?.Name ?? "User";
    var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "Member";
    var userInitial = !string.IsNullOrWhiteSpace(fullName) ? fullName.Trim()[0].ToString().ToUpperInvariant() : "U";
}
<!DOCTYPE html>
<html lang="en" class="h-full bg-slate-50 text-slate-800 dark:bg-slate-950 dark:text-slate-100">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - eLibrary Portal</title>
    <script>
        (function () {
            try {
                if (localStorage.getItem('theme') === 'dark') {
                    document.documentElement.classList.add('dark');
                }
            } catch (e) {}
        })();
    </script>
    <link rel="stylesheet" href="~/css/output.css" asp-append-version="true" />
    <script src="~/lib/jquery/dist/jquery.min.js"></script>
</head>
<body class="min-h-full flex flex-col font-sans antialiased bg-slate-50 text-slate-900 dark:bg-slate-950 dark:text-slate-100">
    <!-- Top Header: hidden on desktop/tablet when authenticated; visible on mobile or for guests -->
    <header class="bg-indigo-900 text-white shadow-md sticky top-0 z-40 @(isAuthenticated ? "md:hidden" : "")">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
            <div class="flex items-center justify-between h-16">
                <div class="flex items-center gap-3">
                    @if (isAuthenticated)
                    {
                        <button id="openSidebar" type="button" class="md:hidden p-2 -ml-2 rounded-lg text-white hover:bg-indigo-800 focus:outline-none focus:ring-2 focus:ring-indigo-300 transition" aria-label="Open navigation menu" aria-expanded="false" aria-controls="sidebar">
                            <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16"></path>
                            </svg>
                        </button>
                    }
                    <a class="flex items-center gap-2 text-xl font-bold tracking-tight text-white hover:text-indigo-200 transition">
                        <!--
                        <svg class="w-7 h-7 text-indigo-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                        </svg>
                        -->
                        <span>eLibrary<span class="text-indigo-400 font-light text-sm ml-1">LMS</span></span>
                    </a>
                </div>

                <!-- Right: User info & Actions (Guests or Mobile) -->
                <div class="flex items-center space-x-3">
                    @if (isAuthenticated)
                    {
                        <div class="hidden sm:flex flex-col items-end text-right">
                            <div class="text-sm font-semibold text-white">@fullName</div>
                            <div class="text-xs text-indigo-300 font-mono">@userRole</div>
                        </div>
                        <!--
                        <form method="post" asp-page="/Account/Logout" class="inline" data-confirm="Are you sure you want to log out?" data-confirm-title="Confirm Logout" data-confirm-text="Log Out" data-confirm-variant="danger">
                            <button type="submit" class="bg-indigo-800 hover:bg-rose-700 text-white text-xs sm:text-sm px-3 py-2 rounded-lg font-medium transition shadow-sm">
                                Sign Out
                            </button>
                        </form> 
                        -->
                    }
                    else
                    {
                        <a asp-page="/Account/Login" class="text-sm font-medium text-white hover:text-indigo-200 px-3 py-2">Sign In</a>
                        <a asp-page="/Account/Register" class="bg-indigo-600 hover:bg-indigo-500 text-white text-sm px-3.5 py-1.5 rounded-lg font-medium transition shadow-sm">Register</a>
                    }
                </div>
            </div>
        </div>
    </header>

    @if (isAuthenticated)
    {
        <!-- Mobile sidebar backdrop overlay -->
        <div id="sidebarOverlay" class="fixed inset-0 bg-black/50 z-40 hidden md:hidden" aria-hidden="true"></div>

        <div class="flex-1 flex w-full">
            <!-- Sidebar Navigation (Mobile Drawer + Tablet/Desktop Collapsible Sidepanel) -->
            <aside id="sidebar" data-collapsed="false" class="fixed inset-y-0 left-0 z-50 w-64 bg-white dark:bg-slate-900 border-r border-slate-200 dark:border-slate-800 transform -translate-x-full transition-all duration-300 ease-in-out md:static md:inset-y-auto md:translate-x-0 md:z-0 md:flex md:flex-col md:shrink-0 md:w-64" aria-label="Main Navigation">
                <div class="flex flex-col h-full md:sticky md:top-0 md:h-screen">
                    <!-- Top Section: App Title + Collapse/Close Button -->
                    <div class="flex items-center justify-between h-16 px-4 border-b border-slate-200 dark:border-slate-800 bg-indigo-900 text-white shrink-0">
                        <a class="flex items-center gap-2 text-lg font-bold tracking-tight text-white overflow-hidden whitespace-nowrap">
                            <!--
                            <svg class="w-6 h-6 text-indigo-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                            </svg>
                            -->
                            <span data-sidebar-text>eLibrary<span class="text-indigo-400 font-light text-sm ml-1">LMS</span></span>
                        </a>
                        <!-- Mobile Close -->
                        <button id="closeSidebar" type="button" class="md:hidden p-2 rounded-lg text-indigo-200 hover:text-white hover:bg-indigo-800 transition" aria-label="Close navigation">
                            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path>
                            </svg>
                        </button>
                        <!-- Desktop/Tablet Collapse Toggle -->
                        <button id="collapseSidebarBtn" type="button" class="hidden md:inline-flex p-1.5 rounded-lg text-indigo-200 hover:text-white hover:bg-indigo-800 transition cursor-pointer" aria-label="Toggle sidebar" aria-expanded="true" title="Collapse/Expand sidebar">
                            <svg class="w-5 h-5 transition-transform duration-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <rect stroke-linecap="round" stroke-linejoin="round" stroke-width="2" x="3" y="3" width="18" height="18" rx="4"></rect>
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 3v18"></path>
                            </svg>
                        </button>
                    </div>

                    <!-- Navigation Links -->
                    <nav class="flex-1 overflow-y-auto p-3 space-y-6">
                        @if (User.IsInRole("Student"))
                        {
                            <div>
                                <h3 data-sidebar-section-title class="px-3 text-xs font-semibold text-slate-400 dark:text-slate-500 uppercase tracking-wider mb-2">Student</h3>
                                <div class="space-y-1">
                                    <a data-sidebar-nav-item asp-page="/Student/Dashboard" title="My Dashboard" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">My Dashboard</span>
                                    </a>
                                    <a data-sidebar-nav-item asp-page="/Student/Catalog" title="Book Catalog" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Book Catalog</span>
                                    </a>
                                </div>
                            </div>
                        }

                        @if (User.IsInRole("Librarian") || User.IsInRole("Admin"))
                        {
                            <div>
                                <h3 data-sidebar-section-title class="px-3 text-xs font-semibold text-slate-400 dark:text-slate-500 uppercase tracking-wider mb-2">Staff</h3>
                                <div class="space-y-1">
                                    <a data-sidebar-nav-item asp-page="/Librarian/Circulation" title="Circulation Desk" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Circulation Desk</span>
                                    </a>
                                    <a data-sidebar-nav-item asp-page="/Librarian/Books" title="Inventory" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 6h16M4 12h16M4 18h16"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Inventory</span>
                                    </a>
                                    <a data-sidebar-nav-item asp-page="/Librarian/Students" title="Patrons" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0zm6 3a2 2 0 11-4 0 2 2 0 014 0zM7 10a2 2 0 11-4 0 2 2 0 014 0z"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Patrons</span>
                                    </a>
                                    <a data-sidebar-nav-item asp-page="/Librarian/Logs" title="Shift Logs" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Shift Logs</span>
                                    </a>
                                </div>
                            </div>
                        }

                        @if (User.IsInRole("Admin"))
                        {
                            <div>
                                <h3 data-sidebar-section-title class="px-3 text-xs font-semibold text-slate-400 dark:text-slate-500 uppercase tracking-wider mb-2">Admin</h3>
                                <div class="space-y-1">
                                    <a data-sidebar-nav-item asp-page="/Admin/Dashboard" title="Analytics" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Analytics</span>
                                    </a>
                                    <a data-sidebar-nav-item asp-page="/Admin/Users" title="User Management" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">User Management</span>
                                    </a>
                                    <a data-sidebar-nav-item asp-page="/Admin/Settings" title="Settings" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10.325 4.317c.426-1.756 2.924-1.756 3.35 0a1.724 1.724 0 002.573 1.066c1.543-.94 3.31.826 2.37 2.37a1.724 1.724 0 001.065 2.572c1.756.426 1.756 2.924 0 3.35a1.724 1.724 0 00-1.066 2.573c.94 1.543-.826 3.31-2.37 2.37a1.724 1.724 0 00-2.572 1.065c-.426 1.756-2.924 1.756-3.35 0a1.724 1.724 0 00-2.573-1.066c-1.543.94-3.31-.826-2.37-2.37a1.724 1.724 0 00-1.065-2.572c-1.756-.426-1.756-2.924 0-3.35a1.724 1.724 0 001.066-2.573c-.94-1.543.826-3.31 2.37-2.37.996.608 2.296.07 2.572-1.065z"></path>
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Settings</span>
                                    </a>
                                    <a data-sidebar-nav-item asp-page="/Admin/AuditLogs" title="Audit Logs" class="flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 hover:bg-indigo-50 dark:hover:bg-slate-800 hover:text-indigo-700 dark:hover:text-indigo-400 transition">
                                        <svg class="w-5 h-5 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4"></path>
                                        </svg>
                                        <span data-sidebar-text class="truncate">Audit Logs</span>
                                    </a>
                                </div>
                            </div>
                        }
                    </nav>

                    <!-- Bottom User Profile Section -->
                    <div class="relative p-3 border-t border-slate-200 dark:border-slate-800 shrink-0">
                        <div id="userMenu" class="hidden absolute bottom-full left-3 right-3 mb-2 bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl shadow-lg py-1.5 z-50" role="menu">
                            <!--Dark Mode starts here but I don't have time to change colors yet-->
                            <!--
                            <button type="button" data-theme-toggle class="w-full flex items-center gap-2.5 px-3.5 py-2 text-sm text-slate-700 dark:text-slate-200 hover:bg-slate-100 dark:hover:bg-slate-700 transition cursor-pointer" role="menuitem">
                                <svg data-theme-icon="moon" class="w-4 h-4 text-slate-500 dark:text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M20.354 15.354A9 9 0 018.646 3.646 9.003 9.003 0 0012 21a9.003 9.003 0 008.354-5.646z"></path>
                                </svg>
                                <svg data-theme-icon="sun" class="w-4 h-4 text-amber-400 shrink-0 hidden" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 3v1m0 16v1m9-9h-1M4 12H3m15.364 6.364l-.707-.707M6.343 6.343l-.707-.707m12.728 0l-.707.707M6.343 17.657l-.707.707M16 12a4 4 0 11-8 0 4 4 0 018 0z"></path>
                                </svg>
                                <span data-theme-label>Dark Mode</span>
                            </button> -->

                            <div class="my-1 border-t border-slate-200 dark:border-slate-700"></div>
                            <form method="post" asp-page="/Account/Logout" data-confirm="Are you sure you want to log out?" data-confirm-title="Confirm Logout" data-confirm-text="Log Out" data-confirm-variant="danger">
                                <button type="submit" class="w-full flex items-center gap-2.5 px-3.5 py-2 text-sm text-rose-600 dark:text-rose-400 hover:bg-rose-50 dark:hover:bg-rose-950/50 transition cursor-pointer" role="menuitem">
                                    <svg class="w-4 h-4 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1"></path>
                                    </svg>
                                    <span>Logout</span>
                                </button>
                            </form>
                        </div>

                        <button id="userMenuBtn" type="button" class="w-full flex items-center gap-3 p-2 rounded-xl hover:bg-slate-100 dark:hover:bg-slate-800 transition cursor-pointer text-left" aria-haspopup="true" aria-expanded="false" title="@userName (@userRole)">
                            <div class="w-9 h-9 rounded-full bg-indigo-600 text-white flex items-center justify-center font-bold text-sm shrink-0">
                               @userInitial
                            </div>
                            <div data-sidebar-text class="flex-1 min-w-0">
                                <div class="text-sm font-semibold text-slate-900 dark:text-slate-100 truncate">@fullName</div>
                                <div class="text-xs text-slate-500 dark:text-slate-400 font-mono truncate">@userRole</div>
                            </div>
                            <svg data-sidebar-text class="w-4 h-4 text-slate-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 5v.01M12 12v.01M12 19v.01M12 6a1 1 0 110-2 1 1 0 010 2zm0 7a1 1 0 110-2 1 1 0 010 2zm0 7a1 1 0 110-2 1 1 0 010 2z"></path>
                            </svg>
                        </button>
                    </div>
                </div>
            </aside>

            <!-- Main Content Area -->
            <main class="flex-1 min-w-0 px-4 sm:px-6 lg:px-8 py-6">
                @if (TempData["SuccessMessage"] != null)
                {
                    <div class="mb-4 p-4 rounded-lg bg-emerald-50 dark:bg-emerald-950/50 border border-emerald-200 dark:border-emerald-800 text-emerald-800 dark:text-emerald-200 flex items-center justify-between shadow-sm">
                        <div class="flex items-center gap-2">
                            <svg class="w-5 h-5 text-emerald-600 dark:text-emerald-400 shrink-0" fill="currentColor" viewBox="0 0 20 20">
                                <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd" />
                            </svg>
                            <span>@TempData["SuccessMessage"]</span>
                        </div>
                        <button type="button" onclick="this.parentElement.remove()" class="text-emerald-600 dark:text-emerald-400 hover:text-emerald-900 text-sm font-bold ml-2">&times;</button>
                    </div>
                }

                @if (TempData["ErrorMessage"] != null)
                {
                    <div class="mb-4 p-4 rounded-lg bg-rose-50 dark:bg-rose-950/50 border border-rose-200 dark:border-rose-800 text-rose-800 dark:text-rose-200 flex items-center justify-between shadow-sm">
                        <div class="flex items-center gap-2">
                            <svg class="w-5 h-5 text-rose-600 dark:text-rose-400 shrink-0" fill="currentColor" viewBox="0 0 20 20">
                                <path fill-rule="evenodd" d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7 4a1 1 0 11-2 0 1 1 0 012 0zm-1-9a1 1 0 00-1 1v4a1 1 0 102 0V6a1 1 0 00-1-1z" clip-rule="evenodd" />
                            </svg>
                            <span>@TempData["ErrorMessage"]</span>
                        </div>
                        <button type="button" onclick="this.parentElement.remove()" class="text-rose-600 dark:text-rose-400 hover:text-rose-900 text-sm font-bold ml-2">&times;</button>
                    </div>
                }

                @RenderBody()
            </main>
        </div>
    }
    else
    {
        <!-- Guest Content Area -->
        <main class="flex-1 max-w-7xl w-full mx-auto px-4 sm:px-6 lg:px-8 py-6">
            @if (TempData["SuccessMessage"] != null)
            {
                <div class="mb-4 p-4 rounded-lg bg-emerald-50 dark:bg-emerald-950/50 border border-emerald-200 dark:border-emerald-800 text-emerald-800 dark:text-emerald-200 flex items-center justify-between shadow-sm">
                    <div class="flex items-center gap-2">
                        <svg class="w-5 h-5 text-emerald-600 dark:text-emerald-400 shrink-0" fill="currentColor" viewBox="0 0 20 20">
                            <path fill-rule="evenodd" d="M10 18a8 8 0 100-16 8 8 0 000 16zm3.707-9.293a1 1 0 00-1.414-1.414L9 10.586 7.707 9.293a1 1 0 00-1.414 1.414l2 2a1 1 0 001.414 0l4-4z" clip-rule="evenodd" />
                        </svg>
                        <span>@TempData["SuccessMessage"]</span>
                    </div>
                    <button type="button" onclick="this.parentElement.remove()" class="text-emerald-600 dark:text-emerald-400 hover:text-emerald-900 text-sm font-bold ml-2">&times;</button>
                </div>
            }

            @if (TempData["ErrorMessage"] != null)
            {
                <div class="mb-4 p-4 rounded-lg bg-rose-50 dark:bg-rose-950/50 border border-rose-200 dark:border-rose-800 text-rose-800 dark:text-rose-200 flex items-center justify-between shadow-sm">
                    <div class="flex items-center gap-2">
                        <svg class="w-5 h-5 text-rose-600 dark:text-rose-400 shrink-0" fill="currentColor" viewBox="0 0 20 20">
                            <path fill-rule="evenodd" d="M18 10a8 8 0 11-16 0 8 8 0 0116 0zm-7 4a1 1 0 11-2 0 1 1 0 012 0zm-1-9a1 1 0 00-1 1v4a1 1 0 102 0V6a1 1 0 00-1-1z" clip-rule="evenodd" />
                        </svg>
                        <span>@TempData["ErrorMessage"]</span>
                    </div>
                    <button type="button" onclick="this.parentElement.remove()" class="text-rose-600 dark:text-rose-400 hover:text-rose-900 text-sm font-bold ml-2">&times;</button>
                </div>
            }

            @RenderBody()
        </main>
    }

    <!-- Footer -->
    <footer class="bg-white dark:bg-slate-900 border-t border-slate-200 dark:border-slate-800 mt-auto py-6 @(isAuthenticated? "md:hidden": "")">
        <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 text-center sm:flex sm:justify-between sm:items-center text-xs text-slate-500 dark:text-slate-400">
            <div>
                &copy; 2026 eLibrary System. All rights reserved
            </div>
        </div>
    </footer>

    <!-- Global Confirmation Modal -->
    <div id="globalConfirmModal" class="fixed inset-0 z-50 hidden flex items-center justify-center p-4" role="dialog" aria-modal="true" aria-labelledby="globalConfirmTitle" aria-hidden="true">
        <div id="globalConfirmBackdrop" class="fixed inset-0 bg-black/50 backdrop-blur-xs"></div>
        <div class="relative bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-2xl shadow-xl max-w-md w-full p-6 z-10">
            <h3 id="globalConfirmTitle" class="text-lg font-bold text-slate-900 dark:text-slate-100">Confirm Action</h3>
            <p id="globalConfirmMessage" class="mt-2 text-sm text-slate-600 dark:text-slate-300">Are you sure you want to proceed?</p>
            <div class="mt-6 flex items-center justify-end gap-3">
                <button id="globalConfirmCancelBtn" type="button" class="px-4 py-2 rounded-lg text-sm font-medium text-slate-700 dark:text-slate-200 bg-slate-100 dark:bg-slate-800 hover:bg-slate-200 dark:hover:bg-slate-700 transition cursor-pointer">
                    Cancel
                </button>
                <button id="globalConfirmBtn" type="button" class="px-4 py-2 rounded-lg text-sm font-medium text-white bg-indigo-600 hover:bg-indigo-700 transition cursor-pointer">
                    Confirm
                </button>
            </div>
        </div>
    </div>

    <script src="~/js/theme.js" asp-append-version="true"></script>
    <script src="~/js/sidebar.js" asp-append-version="true"></script>
    <script src="~/js/confirm-modal.js" asp-append-version="true"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

## File: Pages/Student/Dashboard.cshtml
```razor
@page
@model eLibrary.Pages.Student.DashboardModel
@{
    ViewData["Title"] = "Student Dashboard";
}

<div class="space-y-8">
    <!-- Header with Digital Library Pass Card -->
    <div class="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <!-- Student Greeting & Metric Badges -->
        <div class="lg:col-span-2 bg-gradient-to-br from-indigo-900 to-indigo-800 text-white p-6 sm:p-8 rounded-3xl shadow-sm flex flex-col justify-between">
            <div>
                <h1 class="text-3xl font-bold tracking-tight">Welcome back, @Model.CurrentUser.FullName!</h1>
                <p class="text-indigo-200 text-sm mt-1">UUID: <span class="font-mono text-white">@Model.CurrentUser.UserUuid</span> | @Model.CurrentUser.Email | <span class="text-emerald-300">@Model.CurrentUser.Status</span></p>
            </div>

            <!-- Quick Metrics Grid -->
            <div class="grid grid-cols-2 sm:grid-cols-4 gap-4 mt-8 pt-6 border-t border-indigo-700/60 text-center">
                <div class="bg-indigo-950/40 p-3 rounded-2xl">
                    <div class="text-2xl font-black text-white">@Model.ActiveLoans.Count <span class="text-xs text-indigo-300 font-normal">/ @Model.MaxBorrowLimit</span></div>
                    <div class="text-xs text-indigo-300 mt-1">Books Borrowed</div>
                </div>
                <div class="bg-indigo-950/40 p-3 rounded-2xl">
                    <div class="text-2xl font-black text-amber-300">@Model.PendingHolds.Count</div>
                    <div class="text-xs text-indigo-300 mt-1">Pending Holds</div>
                </div>
                <div class="bg-indigo-950/40 p-3 rounded-2xl">
                    <div class="text-2xl font-black @(Model.TotalUnpaidFines > 0 ? "text-rose-400" : "text-emerald-300")">
                        ₱@Model.TotalUnpaidFines.ToString("F2")
                    </div>
                    <div class="text-xs text-indigo-300 mt-1">Overdue Fines</div>
                </div>
                <div class="bg-indigo-950/40 p-3 rounded-2xl">
                    <div class="text-2xl font-black text-white">@Model.PastHistory.Count</div>
                    <div class="text-xs text-indigo-300 mt-1">Total History</div>
                </div>
            </div>
        </div>

        <!-- Scannable Digital Library Card (QR) -->
        <div class="bg-white p-6 rounded-3xl border border-slate-200 shadow-sm flex flex-col items-center justify-center text-center">
            <div class="text-xs font-semibold text-slate-400 uppercase tracking-wider mb-2">Digital Library Pass</div>
            
            <button type="button" onclick="openQrModal()" class="p-3 bg-white border-2 border-indigo-100 hover:border-indigo-400 rounded-2xl shadow-inner inline-block my-2 transition cursor-pointer group" title="Click to enlarge QR code">
                @if (!string.IsNullOrEmpty(Model.QrCodeBase64))
                {
                    <img src="data:image/png;base64,@Model.QrCodeBase64" alt="Student QR ID" class="w-40 h-40 object-contain mx-auto group-hover:scale-105 transition-transform" />
                }
            </button>

            <div class="font-mono text-xs font-bold text-slate-700 dark:text-slate-300 tracking-wider">@Model.CurrentUser.UserUuid</div>
            <p class="text-xs text-slate-500 mt-1">Click QR code to enlarge for touchless checkouts.</p>
        </div>
    </div>

    <!-- Active Loans Section with Live Countdowns -->
    <div class="bg-white rounded-3xl border border-slate-200 shadow-sm p-6 sm:p-8">
        <div class="flex items-center justify-between mb-6">
            <div>
                <h2 class="text-xl font-bold text-slate-900">Active Borrowings &amp; Holds</h2>
                <p class="text-xs text-slate-500 mt-0.5">Keep track of your due dates and renew loans before penalties apply.</p>
            </div>
            <a asp-page="./Catalog" class="px-4 py-2 bg-indigo-50 hover:bg-indigo-100 text-indigo-700 text-xs font-semibold rounded-lg transition">
                + Reserve Another Book
            </a>
        </div>

        @if (!Model.ActiveLoans.Any() && !Model.PendingHolds.Any())
        {
            <div class="text-center py-12 border-2 border-dashed border-slate-200 rounded-2xl">
                <svg class="w-10 h-10 text-slate-300 mx-auto mb-2" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253"></path>
                </svg>
                <p class="text-sm text-slate-500 font-medium">You currently have no active borrowings or pending reservations.</p>
                <a asp-page="./Catalog" class="inline-block mt-3 text-xs font-semibold text-indigo-600 hover:underline">Explore the catalog &rarr;</a>
            </div>
        }

        <!-- Pending Holds List -->
        @if (Model.PendingHolds.Any())
        {
            <div class="mb-6">
                <h3 class="text-xs font-semibold uppercase tracking-wider text-amber-700 mb-3 flex items-center gap-2">
                    Pending Counter Pickups (@Model.PendingHolds.Count)
                </h3>
                <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                    @foreach (var hold in Model.PendingHolds)
                    {
                        <div class="p-4 rounded-2xl bg-amber-50/60 border border-amber-200 flex items-center justify-between">
                            <div>
                                <h4 class="font-bold text-slate-900 text-sm">@hold.Book.Title</h4>
                                <p class="text-xs text-slate-600">Reserved on @hold.RequestDate.ToString("MMM dd, yyyy HH:mm")</p>
                                <span class="inline-block mt-1 text-xs text-amber-800 font-medium">Shelf: @(hold.Book.ShelfLocation ?? "General")</span>
                            </div>
                            <form method="post" asp-page-handler="CancelHold">
                                <input type="hidden" name="transactionId" value="@hold.TransactionId" />
                                <button type="submit" class="px-3 py-1.5 bg-white border border-amber-300 hover:bg-amber-100 text-amber-800 text-xs font-semibold rounded-lg transition shadow-sm">
                                    Cancel Hold
                                </button>
                            </form>
                        </div>
                    }
                </div>
            </div>
        }

        <!-- Active Loans List -->
        @if (Model.ActiveLoans.Any())
        {
            <div class="max-h-96 overflow-auto">
                <table class="w-full text-left border-collapse">
                    <thead>
                        <tr class="border-b border-slate-200 text-xs font-semibold text-slate-500 uppercase tracking-wider">
                            <th class="py-3 px-4">Book Details</th>
                            <th class="py-3 px-4">Borrowed Date</th>
                            <th class="py-3 px-4">Due Date</th>
                            <th class="py-3 px-4">Status &amp; Countdown</th>
                            <th class="py-3 px-4 text-right">Actions</th>
                        </tr>
                    </thead>
                    <tbody class="divide-y divide-slate-100 text-sm">
                        @foreach (var loan in Model.ActiveLoans)
                        {
                            var daysRemaining = loan.DueDate.HasValue 
                                ? (int)Math.Ceiling((loan.DueDate.Value - DateTime.UtcNow).TotalDays) 
                                : 0;
                            bool isOverdue = daysRemaining < 0 || loan.Status == TransactionStatuses.Overdue;

                            <tr class="hover:bg-slate-50/80 transition">
                                <td class="py-3.5 px-4">
                                    <div class="font-bold text-slate-900">@loan.Book.Title</div>
                                    <div class="text-xs text-slate-500">by @loan.Book.Author | ISBN: @loan.Book.ISBN</div>
                                </td>
                                <td class="py-3.5 px-4 text-slate-600 text-xs">
                                    @(loan.BorrowDate?.ToString("MMM dd, yyyy") ?? "—")
                                </td>
                                <td class="py-3.5 px-4 text-xs font-semibold @(isOverdue ? "text-rose-600" : "text-slate-800")">
                                    @(loan.DueDate?.ToString("MMM dd, yyyy") ?? "—")
                                </td>
                                <td class="py-3.5 px-4">
                                    @if (isOverdue)
                                    {
                                        <span class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-rose-100 text-rose-700">
                                            Overdue by @Math.Abs(daysRemaining) day(s) (₱@(loan.FineAmount.ToString("F2")) fine)
                                        </span>
                                    }
                                    else if (daysRemaining <= 2)
                                    {
                                        <span class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-bold bg-amber-100 text-amber-800">
                                            Due soon (@daysRemaining days remaining)
                                        </span>
                                    }
                                    else
                                    {
                                        <span class="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-xs font-medium bg-emerald-100 text-emerald-800">
                                            @daysRemaining days left
                                        </span>
                                    }
                                </td>
                                <td class="py-3.5 px-4 text-right">
                                    @if (!isOverdue)
                                    {
                                        <form method="post" asp-page-handler="Renew" class="inline">
                                            <input type="hidden" name="transactionId" value="@loan.TransactionId" />
                                            <button type="submit" class="px-3 py-1.5 bg-indigo-50 hover:bg-indigo-100 text-indigo-700 text-xs font-semibold rounded-lg transition">
                                                Renew Loan
                                            </button>
                                        </form>
                                    }
                                    else
                                    {
                                        <span class="text-xs text-rose-600 font-semibold">Please return at counter</span>
                                    }
                                </td>
                            </tr>
                        }
                    </tbody>
                </table>
            </div>
        }
    </div>

    <!-- Toggleable Past Loans History -->
    <div class="bg-white rounded-3xl border border-slate-200 shadow-sm p-6 sm:p-8">
        <details class="group">
            <summary class="flex items-center justify-between cursor-pointer list-none">
                <div>
                    <h2 class="text-lg font-bold text-slate-900">Borrowing History (@Model.PastHistory.Count)</h2>
                    <p class="text-xs text-slate-500 mt-0.5">Archived and returned reading records.</p>
                </div>
                <span class="px-3 py-1 bg-slate-100 text-slate-700 text-xs font-semibold rounded-lg group-open:rotate-180 transition transform">
                    &#9660;
                </span>
            </summary>
            <div class="mt-6 pt-4 border-t border-slate-100 dark:border-slate-800 max-h-96 overflow-auto">
                @if (!Model.PastHistory.Any())
                {
                    <p class="text-xs text-slate-500 text-center py-4">No past borrowing history yet.</p>
                }
                else
                {
                    <table class="w-full text-left text-xs">
                        <thead>
                            <tr class="border-b border-slate-200 text-slate-400 uppercase font-semibold">
                                <th class="py-2.5 px-3">Book</th>
                                <th class="py-2.5 px-3">Borrowed</th>
                                <th class="py-2.5 px-3">Returned</th>
                                <th class="py-2.5 px-3">Status</th>
                                <th class="py-2.5 px-3">Fine Handled</th>
                            </tr>
                        </thead>
                        <tbody class="divide-y divide-slate-100">
                            @foreach (var past in Model.PastHistory)
                            {
                                <tr>
                                    <td class="py-2.5 px-3 font-medium text-slate-800">@past.Book.Title</td>
                                    <td class="py-2.5 px-3 text-slate-500">@(past.BorrowDate?.ToString("yyyy-MM-dd") ?? "—")</td>
                                    <td class="py-2.5 px-3 text-slate-500">@(past.ReturnDate?.ToString("yyyy-MM-dd") ?? "—")</td>
                                    <td class="py-2.5 px-3">
                                        <span class="px-2 py-0.5 rounded text-slate-600 bg-slate-100">@past.Status</span>
                                    </td>
                                    <td class="py-2.5 px-3">
                                        @if (past.FineAmount > 0)
                                        {
                                            <span>₱@past.FineAmount.ToString("F2") @(past.FineWaived ? "(Waived)" : "(Settled)")</span>
                                        }
                                        else
                                        {
                                            <span class="text-slate-400">₱0.00</span>
                                        }
                                    </td>
                                </tr>
                            }
                        </tbody>
                    </table>
                }
            </div>
        </details>
    </div>
</div>

@if (!string.IsNullOrEmpty(Model.QrCodeBase64))
{
    <div id="qrCodeModal" class="fixed inset-0 z-50 hidden flex items-center justify-center p-4" role="dialog" aria-modal="true" aria-labelledby="qrModalTitle">
        <div onclick="closeQrModal()" class="fixed inset-0 bg-black/60 backdrop-blur-xs"></div>
        <div class="relative bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-3xl shadow-2xl max-w-sm w-full p-6 text-center z-10">
            <div class="flex items-center justify-between mb-4">
                <h3 id="qrModalTitle" class="text-lg font-bold text-slate-900 dark:text-slate-100">Digital Library Pass</h3>
                <button type="button" onclick="closeQrModal()" class="p-1.5 rounded-lg text-slate-400 hover:text-slate-700 dark:hover:text-slate-200 hover:bg-slate-100 dark:hover:bg-slate-800 transition cursor-pointer" aria-label="Close modal">
                    <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"></path>
                    </svg>
                </button>
            </div>
            <div class="p-4 bg-white rounded-2xl border-2 border-indigo-100 inline-block">
                <img src="data:image/png;base64,@Model.QrCodeBase64" alt="Enlarged Student QR ID" class="w-72 h-72 object-contain mx-auto" />
            </div>
            <div class="mt-3 font-mono text-sm font-bold text-slate-800 dark:text-slate-200 tracking-wider">@Model.CurrentUser.UserUuid</div>
            <p class="text-xs text-slate-500 mt-1">Show this QR code to the circulation desk scanner.</p>
            <div class="mt-4">
                <a href="data:image/png;base64,@Model.QrCodeBase64" download="LibraryPass-@(Model.CurrentUser.UserUuid).png" class="inline-flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-xs font-semibold rounded-xl shadow-sm transition">
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"></path>
                    </svg>
                    Download QR Code
                </a>
            </div>
        </div>
    </div>
}

@section Scripts {
    <script>
        function openQrModal() {
            document.getElementById('qrCodeModal')?.classList.remove('hidden');
        }
        function closeQrModal() {
            document.getElementById('qrCodeModal')?.classList.add('hidden');
        }
        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape') closeQrModal();
        });
    </script>
}
```

## File: wwwroot/css/output.css
```css
/*! tailwindcss v4.3.5 | MIT License | https://tailwindcss.com */
@layer properties{@supports (((-webkit-hyphens:none)) and (not (margin-trim:block))) or ((-moz-orient:inline) and (not (color:rgb(from red r g b)))){*,:before,:after,::backdrop{--tw-translate-x:0;--tw-translate-y:0;--tw-translate-z:0;--tw-rotate-x:initial;--tw-rotate-y:initial;--tw-rotate-z:initial;--tw-skew-x:initial;--tw-skew-y:initial;--tw-space-y-reverse:0;--tw-space-x-reverse:0;--tw-divide-y-reverse:0;--tw-border-style:solid;--tw-gradient-position:initial;--tw-gradient-from:#0000;--tw-gradient-via:#0000;--tw-gradient-to:#0000;--tw-gradient-stops:initial;--tw-gradient-via-stops:initial;--tw-gradient-from-position:0%;--tw-gradient-via-position:50%;--tw-gradient-to-position:100%;--tw-font-weight:initial;--tw-tracking:initial;--tw-shadow:0 0 #0000;--tw-shadow-color:initial;--tw-shadow-alpha:100%;--tw-inset-shadow:0 0 #0000;--tw-inset-shadow-color:initial;--tw-inset-shadow-alpha:100%;--tw-ring-color:initial;--tw-ring-shadow:0 0 #0000;--tw-inset-ring-color:initial;--tw-inset-ring-shadow:0 0 #0000;--tw-ring-inset:initial;--tw-ring-offset-width:0px;--tw-ring-offset-color:#fff;--tw-ring-offset-shadow:0 0 #0000;--tw-blur:initial;--tw-brightness:initial;--tw-contrast:initial;--tw-grayscale:initial;--tw-hue-rotate:initial;--tw-invert:initial;--tw-opacity:initial;--tw-saturate:initial;--tw-sepia:initial;--tw-drop-shadow:initial;--tw-drop-shadow-color:initial;--tw-drop-shadow-alpha:100%;--tw-drop-shadow-size:initial;--tw-backdrop-blur:initial;--tw-backdrop-brightness:initial;--tw-backdrop-contrast:initial;--tw-backdrop-grayscale:initial;--tw-backdrop-hue-rotate:initial;--tw-backdrop-invert:initial;--tw-backdrop-opacity:initial;--tw-backdrop-saturate:initial;--tw-backdrop-sepia:initial;--tw-duration:initial;--tw-ease:initial;--tw-scale-x:1;--tw-scale-y:1;--tw-scale-z:1}}}@layer theme{:root,:host{--font-sans:-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", "Noto Sans", Arial, sans-serif, "Apple Color Emoji", "Segoe UI Emoji", "Segoe UI Symbol", "Noto Color Emoji";--font-mono:ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", "Courier New", monospace;--color-amber-50:oklch(98.7% .022 95.277);--color-amber-100:oklch(96.2% .059 95.617);--color-amber-200:oklch(92.4% .12 95.746);--color-amber-300:oklch(87.9% .169 91.605);--color-amber-400:oklch(82.8% .189 84.429);--color-amber-500:oklch(76.9% .188 70.08);--color-amber-600:oklch(66.6% .179 58.318);--color-amber-700:oklch(55.5% .163 48.998);--color-amber-800:oklch(47.3% .137 46.201);--color-emerald-50:oklch(97.9% .021 166.113);--color-emerald-100:oklch(95% .052 163.051);--color-emerald-200:oklch(90.5% .093 164.15);--color-emerald-300:oklch(84.5% .143 164.978);--color-emerald-400:oklch(76.5% .177 163.223);--color-emerald-600:oklch(59.6% .145 163.225);--color-emerald-700:oklch(50.8% .118 165.612);--color-emerald-800:oklch(43.2% .095 166.913);--color-emerald-900:oklch(37.8% .077 168.94);--color-emerald-950:oklch(26.2% .051 172.552);--color-indigo-50:oklch(96.2% .018 272.314);--color-indigo-100:oklch(93% .034 272.788);--color-indigo-200:oklch(87% .065 274.039);--color-indigo-300:oklch(78.5% .115 274.713);--color-indigo-400:oklch(67.3% .182 276.935);--color-indigo-500:oklch(58.5% .233 277.117);--color-indigo-600:oklch(51.1% .262 276.966);--color-indigo-700:oklch(45.7% .24 277.023);--color-indigo-800:oklch(39.8% .195 277.366);--color-indigo-900:oklch(35.9% .144 278.697);--color-indigo-950:oklch(25.7% .09 281.288);--color-purple-100:oklch(94.6% .033 307.174);--color-purple-800:oklch(43.8% .218 303.724);--color-rose-50:oklch(96.9% .015 12.422);--color-rose-100:oklch(94.1% .03 12.58);--color-rose-200:oklch(89.2% .058 10.001);--color-rose-300:oklch(81% .117 11.638);--color-rose-400:oklch(71.2% .194 13.428);--color-rose-500:oklch(64.5% .246 16.439);--color-rose-600:oklch(58.6% .253 17.585);--color-rose-700:oklch(51.4% .222 16.935);--color-rose-800:oklch(45.5% .188 13.697);--color-rose-900:oklch(41% .159 10.272);--color-rose-950:oklch(27.1% .105 12.094);--color-slate-50:oklch(98.4% .003 247.858);--color-slate-100:oklch(96.8% .007 247.896);--color-slate-200:oklch(92.9% .013 255.508);--color-slate-300:oklch(86.9% .022 252.894);--color-slate-400:oklch(70.4% .04 256.788);--color-slate-500:oklch(55.4% .046 257.417);--color-slate-600:oklch(44.6% .043 257.281);--color-slate-700:oklch(37.2% .044 257.287);--color-slate-800:oklch(27.9% .041 260.031);--color-slate-900:oklch(20.8% .042 265.755);--color-slate-950:oklch(12.9% .042 264.695);--color-black:#000;--color-white:#fff;--spacing:.25rem;--container-sm:24rem;--container-md:28rem;--container-lg:32rem;--container-2xl:42rem;--container-4xl:56rem;--container-7xl:80rem;--text-xs:.75rem;--text-xs--line-height:calc(1 / .75);--text-sm:.875rem;--text-sm--line-height:calc(1.25 / .875);--text-base:1rem;--text-base--line-height:calc(1.5 / 1);--text-lg:1.125rem;--text-lg--line-height:calc(1.75 / 1.125);--text-xl:1.25rem;--text-xl--line-height:calc(1.75 / 1.25);--text-2xl:1.5rem;--text-2xl--line-height:calc(2 / 1.5);--text-3xl:1.875rem;--text-3xl--line-height:calc(2.25 / 1.875);--text-4xl:2.25rem;--text-4xl--line-height:calc(2.5 / 2.25);--text-5xl:3rem;--text-5xl--line-height:1;--font-weight-light:300;--font-weight-normal:400;--font-weight-medium:500;--font-weight-semibold:600;--font-weight-bold:700;--font-weight-extrabold:800;--font-weight-black:900;--tracking-tight:-.025em;--tracking-wider:.05em;--radius-lg:.5rem;--radius-xl:.75rem;--radius-2xl:1rem;--radius-3xl:1.5rem;--ease-in-out:cubic-bezier(.4, 0, .2, 1);--blur-xs:4px;--blur-sm:8px;--default-transition-duration:.15s;--default-transition-timing-function:cubic-bezier(.4, 0, .2, 1);--default-font-family:var(--font-sans);--default-mono-font-family:var(--font-mono)}}@layer base{*,:after,:before,::backdrop{box-sizing:border-box;border:0 solid;margin:0;padding:0}::file-selector-button{box-sizing:border-box;border:0 solid;margin:0;padding:0}html,:host{-webkit-text-size-adjust:100%;tab-size:4;line-height:1.5;font-family:var(--default-font-family,-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", "Noto Sans", Arial, sans-serif, "Apple Color Emoji", "Segoe UI Emoji", "Segoe UI Symbol", "Noto Color Emoji");font-feature-settings:var(--default-font-feature-settings,normal);font-variation-settings:var(--default-font-variation-settings,normal);-webkit-tap-highlight-color:transparent}hr{height:0;color:inherit;border-top-width:1px}abbr:where([title]){-webkit-text-decoration:underline dotted;text-decoration:underline dotted}h1,h2,h3,h4,h5,h6{font-size:inherit;font-weight:inherit}a{color:inherit;-webkit-text-decoration:inherit;-webkit-text-decoration:inherit;-webkit-text-decoration:inherit;text-decoration:inherit}b,strong{font-weight:bolder}code,kbd,samp,pre{font-family:var(--default-mono-font-family,ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", "Courier New", monospace);font-feature-settings:var(--default-mono-font-feature-settings,normal);font-variation-settings:var(--default-mono-font-variation-settings,normal);font-size:1em}small{font-size:80%}sub,sup{vertical-align:baseline;font-size:75%;line-height:0;position:relative}sub{bottom:-.25em}sup{top:-.5em}table{text-indent:0;border-color:inherit;border-collapse:collapse}:-moz-focusring:where(:not(iframe)){outline:auto}progress{vertical-align:baseline}summary{display:list-item}ol,ul,menu{list-style:none}img,svg,video,canvas,audio,iframe,embed,object{vertical-align:middle;display:block}img,video{max-width:100%;height:auto}button,input,select,optgroup,textarea{font:inherit;font-feature-settings:inherit;font-variation-settings:inherit;letter-spacing:inherit;color:inherit;opacity:1;background-color:#0000;border-radius:0}::file-selector-button{font:inherit;font-feature-settings:inherit;font-variation-settings:inherit;letter-spacing:inherit;color:inherit;opacity:1;background-color:#0000;border-radius:0}:where(select:is([multiple],[size])) optgroup{font-weight:bolder}:where(select:is([multiple],[size])) optgroup option{padding-inline-start:20px}::file-selector-button{margin-inline-end:4px}::placeholder{opacity:1}@supports (not ((-webkit-appearance:-apple-pay-button))) or (contain-intrinsic-size:1px){::placeholder{color:currentColor}@supports (color:color-mix(in lab, red, red)){::placeholder{color:color-mix(in oklab, currentcolor 50%, transparent)}}}textarea{resize:vertical}::-webkit-search-decoration{-webkit-appearance:none}::-webkit-date-and-time-value{min-height:1lh;text-align:inherit}::-webkit-datetime-edit{display:inline-flex}::-webkit-datetime-edit-fields-wrapper{padding:0}::-webkit-datetime-edit{padding-block:0}::-webkit-datetime-edit-year-field{padding-block:0}::-webkit-datetime-edit-month-field{padding-block:0}::-webkit-datetime-edit-day-field{padding-block:0}::-webkit-datetime-edit-hour-field{padding-block:0}::-webkit-datetime-edit-minute-field{padding-block:0}::-webkit-datetime-edit-second-field{padding-block:0}::-webkit-datetime-edit-millisecond-field{padding-block:0}::-webkit-datetime-edit-meridiem-field{padding-block:0}::-webkit-calendar-picker-indicator{line-height:1}:-moz-ui-invalid{box-shadow:none}button,input:where([type=button],[type=reset],[type=submit]){appearance:button}::file-selector-button{appearance:button}::-webkit-inner-spin-button{height:auto}::-webkit-outer-spin-button{height:auto}[hidden]:where(:not([hidden=until-found])){display:none!important}}@layer components;@layer utilities{.pointer-events-none{pointer-events:none}.visible{visibility:visible}.absolute{position:absolute}.fixed{position:fixed}.relative{position:relative}.static{position:static}.sticky{position:sticky}.inset-0{inset:0}.inset-y-0{inset-block:0}.top-0{top:0}.top-1\/2{top:50%}.right-3{right:calc(var(--spacing) * 3)}.bottom-full{bottom:100%}.left-0{left:0}.left-3{left:calc(var(--spacing) * 3)}.z-10{z-index:10}.z-40{z-index:40}.z-50{z-index:50}.col-span-full{grid-column:1/-1}.mx-auto{margin-inline:auto}.my-1{margin-block:var(--spacing)}.my-2{margin-block:calc(var(--spacing) * 2)}.my-4{margin-block:calc(var(--spacing) * 4)}.my-6{margin-block:calc(var(--spacing) * 6)}.my-8{margin-block:calc(var(--spacing) * 8)}.my-12{margin-block:calc(var(--spacing) * 12)}.mt-0\.5{margin-top:calc(var(--spacing) * .5)}.mt-1{margin-top:var(--spacing)}.mt-1\.5{margin-top:calc(var(--spacing) * 1.5)}.mt-2{margin-top:calc(var(--spacing) * 2)}.mt-3{margin-top:calc(var(--spacing) * 3)}.mt-4{margin-top:calc(var(--spacing) * 4)}.mt-5{margin-top:calc(var(--spacing) * 5)}.mt-6{margin-top:calc(var(--spacing) * 6)}.mt-8{margin-top:calc(var(--spacing) * 8)}.mt-auto{margin-top:auto}.mb-1{margin-bottom:var(--spacing)}.mb-2{margin-bottom:calc(var(--spacing) * 2)}.mb-3{margin-bottom:calc(var(--spacing) * 3)}.mb-4{margin-bottom:calc(var(--spacing) * 4)}.mb-6{margin-bottom:calc(var(--spacing) * 6)}.-ml-2{margin-left:calc(var(--spacing) * -2)}.ml-1{margin-left:var(--spacing)}.ml-2{margin-left:calc(var(--spacing) * 2)}.line-clamp-2{-webkit-line-clamp:2;-webkit-box-orient:vertical;display:-webkit-box;overflow:hidden}.block{display:block}.flex{display:flex}.grid{display:grid}.hidden{display:none}.inline{display:inline}.inline-block{display:inline-block}.inline-flex{display:inline-flex}.h-1\.5{height:calc(var(--spacing) * 1.5)}.h-2{height:calc(var(--spacing) * 2)}.h-4{height:calc(var(--spacing) * 4)}.h-5{height:calc(var(--spacing) * 5)}.h-6{height:calc(var(--spacing) * 6)}.h-7{height:calc(var(--spacing) * 7)}.h-8{height:calc(var(--spacing) * 8)}.h-9{height:calc(var(--spacing) * 9)}.h-10{height:calc(var(--spacing) * 10)}.h-12{height:calc(var(--spacing) * 12)}.h-14{height:calc(var(--spacing) * 14)}.h-16{height:calc(var(--spacing) * 16)}.h-40{height:calc(var(--spacing) * 40)}.h-64{height:calc(var(--spacing) * 64)}.h-72{height:calc(var(--spacing) * 72)}.h-full{height:100%}.max-h-60{max-height:calc(var(--spacing) * 60)}.max-h-72{max-height:calc(var(--spacing) * 72)}.max-h-96{max-height:calc(var(--spacing) * 96)}.max-h-\[32rem\]{max-height:32rem}.max-h-\[34rem\]{max-height:34rem}.max-h-\[42rem\]{max-height:42rem}.min-h-\[260px\]{min-height:260px}.min-h-full{min-height:100%}.w-1\.5{width:calc(var(--spacing) * 1.5)}.w-2{width:calc(var(--spacing) * 2)}.w-4{width:calc(var(--spacing) * 4)}.w-5{width:calc(var(--spacing) * 5)}.w-6{width:calc(var(--spacing) * 6)}.w-7{width:calc(var(--spacing) * 7)}.w-8{width:calc(var(--spacing) * 8)}.w-9{width:calc(var(--spacing) * 9)}.w-10{width:calc(var(--spacing) * 10)}.w-12{width:calc(var(--spacing) * 12)}.w-14{width:calc(var(--spacing) * 14)}.w-16{width:calc(var(--spacing) * 16)}.w-40{width:calc(var(--spacing) * 40)}.w-64{width:calc(var(--spacing) * 64)}.w-72{width:calc(var(--spacing) * 72)}.w-full{width:100%}.max-w-2xl{max-width:var(--container-2xl)}.max-w-4xl{max-width:var(--container-4xl)}.max-w-7xl{max-width:var(--container-7xl)}.max-w-lg{max-width:var(--container-lg)}.max-w-md{max-width:var(--container-md)}.max-w-sm{max-width:var(--container-sm)}.min-w-0{min-width:0}.min-w-full{min-width:100%}.flex-1{flex:1}.shrink-0{flex-shrink:0}.flex-grow{flex-grow:1}.border-collapse{border-collapse:collapse}.-translate-x-full{--tw-translate-x:-100%;translate:var(--tw-translate-x) var(--tw-translate-y)}.-translate-y-1\/2{--tw-translate-y:calc(calc(1 / 2 * 100%) * -1);translate:var(--tw-translate-x) var(--tw-translate-y)}.rotate-180{rotate:180deg}.transform{transform:var(--tw-rotate-x, ) var(--tw-rotate-y, ) var(--tw-rotate-z, ) var(--tw-skew-x, ) var(--tw-skew-y, )}.cursor-not-allowed{cursor:not-allowed}.cursor-pointer{cursor:pointer}.list-disc{list-style-type:disc}.list-none{list-style-type:none}.grid-cols-1{grid-template-columns:repeat(1,minmax(0,1fr))}.grid-cols-2{grid-template-columns:repeat(2,minmax(0,1fr))}.flex-col{flex-direction:column}.flex-wrap{flex-wrap:wrap}.items-center{align-items:center}.items-end{align-items:flex-end}.items-start{align-items:flex-start}.justify-between{justify-content:space-between}.justify-center{justify-content:center}.justify-end{justify-content:flex-end}.gap-1{gap:var(--spacing)}.gap-1\.5{gap:calc(var(--spacing) * 1.5)}.gap-2{gap:calc(var(--spacing) * 2)}.gap-2\.5{gap:calc(var(--spacing) * 2.5)}.gap-3{gap:calc(var(--spacing) * 3)}.gap-4{gap:calc(var(--spacing) * 4)}.gap-6{gap:calc(var(--spacing) * 6)}:where(.space-y-1>:not(:last-child)){--tw-space-y-reverse:0;margin-block-start:calc(var(--spacing) * var(--tw-space-y-reverse));margin-block-end:calc(var(--spacing) * calc(1 - var(--tw-space-y-reverse)))}:where(.space-y-1\.5>:not(:last-child)){--tw-space-y-reverse:0;margin-block-start:calc(calc(var(--spacing) * 1.5) * var(--tw-space-y-reverse));margin-block-end:calc(calc(var(--spacing) * 1.5) * calc(1 - var(--tw-space-y-reverse)))}:where(.space-y-3>:not(:last-child)){--tw-space-y-reverse:0;margin-block-start:calc(calc(var(--spacing) * 3) * var(--tw-space-y-reverse));margin-block-end:calc(calc(var(--spacing) * 3) * calc(1 - var(--tw-space-y-reverse)))}:where(.space-y-3\.5>:not(:last-child)){--tw-space-y-reverse:0;margin-block-start:calc(calc(var(--spacing) * 3.5) * var(--tw-space-y-reverse));margin-block-end:calc(calc(var(--spacing) * 3.5) * calc(1 - var(--tw-space-y-reverse)))}:where(.space-y-4>:not(:last-child)){--tw-space-y-reverse:0;margin-block-start:calc(calc(var(--spacing) * 4) * var(--tw-space-y-reverse));margin-block-end:calc(calc(var(--spacing) * 4) * calc(1 - var(--tw-space-y-reverse)))}:where(.space-y-6>:not(:last-child)){--tw-space-y-reverse:0;margin-block-start:calc(calc(var(--spacing) * 6) * var(--tw-space-y-reverse));margin-block-end:calc(calc(var(--spacing) * 6) * calc(1 - var(--tw-space-y-reverse)))}:where(.space-y-8>:not(:last-child)){--tw-space-y-reverse:0;margin-block-start:calc(calc(var(--spacing) * 8) * var(--tw-space-y-reverse));margin-block-end:calc(calc(var(--spacing) * 8) * calc(1 - var(--tw-space-y-reverse)))}:where(.space-x-2>:not(:last-child)){--tw-space-x-reverse:0;margin-inline-start:calc(calc(var(--spacing) * 2) * var(--tw-space-x-reverse));margin-inline-end:calc(calc(var(--spacing) * 2) * calc(1 - var(--tw-space-x-reverse)))}:where(.space-x-3>:not(:last-child)){--tw-space-x-reverse:0;margin-inline-start:calc(calc(var(--spacing) * 3) * var(--tw-space-x-reverse));margin-inline-end:calc(calc(var(--spacing) * 3) * calc(1 - var(--tw-space-x-reverse)))}:where(.divide-y>:not(:last-child)){--tw-divide-y-reverse:0;border-bottom-style:var(--tw-border-style);border-top-style:var(--tw-border-style);border-top-width:calc(1px * var(--tw-divide-y-reverse));border-bottom-width:calc(1px * calc(1 - var(--tw-divide-y-reverse)))}:where(.divide-slate-100>:not(:last-child)){border-color:var(--color-slate-100)}:where(.divide-slate-200>:not(:last-child)){border-color:var(--color-slate-200)}.self-end{align-self:flex-end}.truncate{text-overflow:ellipsis;white-space:nowrap;overflow:hidden}.overflow-auto{overflow:auto}.overflow-hidden{overflow:hidden}.overflow-x-auto{overflow-x:auto}.overflow-y-auto{overflow-y:auto}.rounded{border-radius:.25rem}.rounded-2xl{border-radius:var(--radius-2xl)}.rounded-3xl{border-radius:var(--radius-3xl)}.rounded-full{border-radius:2147483647px}.rounded-lg{border-radius:var(--radius-lg)}.rounded-xl{border-radius:var(--radius-xl)}.border{border-style:var(--tw-border-style);border-width:1px}.border-2{border-style:var(--tw-border-style);border-width:2px}.border-t{border-top-style:var(--tw-border-style);border-top-width:1px}.border-r{border-right-style:var(--tw-border-style);border-right-width:1px}.border-b{border-bottom-style:var(--tw-border-style);border-bottom-width:1px}.border-dashed{--tw-border-style:dashed;border-style:dashed}.border-amber-200{border-color:var(--color-amber-200)}.border-amber-300{border-color:var(--color-amber-300)}.border-emerald-200{border-color:var(--color-emerald-200)}.border-indigo-100{border-color:var(--color-indigo-100)}.border-indigo-200{border-color:var(--color-indigo-200)}.border-indigo-700\/60{border-color:#432dd799}@supports (color:color-mix(in lab, red, red)){.border-indigo-700\/60{border-color:color-mix(in oklab, var(--color-indigo-700) 60%, transparent)}}.border-rose-200{border-color:var(--color-rose-200)}.border-rose-300{border-color:var(--color-rose-300)}.border-slate-100{border-color:var(--color-slate-100)}.border-slate-200{border-color:var(--color-slate-200)}.border-slate-300{border-color:var(--color-slate-300)}.bg-amber-50{background-color:var(--color-amber-50)}.bg-amber-50\/60{background-color:#fffbeb99}@supports (color:color-mix(in lab, red, red)){.bg-amber-50\/60{background-color:color-mix(in oklab, var(--color-amber-50) 60%, transparent)}}.bg-amber-50\/70{background-color:#fffbebb3}@supports (color:color-mix(in lab, red, red)){.bg-amber-50\/70{background-color:color-mix(in oklab, var(--color-amber-50) 70%, transparent)}}.bg-amber-100{background-color:var(--color-amber-100)}.bg-amber-500{background-color:var(--color-amber-500)}.bg-black\/50{background-color:#00000080}@supports (color:color-mix(in lab, red, red)){.bg-black\/50{background-color:color-mix(in oklab, var(--color-black) 50%, transparent)}}.bg-black\/60{background-color:#0009}@supports (color:color-mix(in lab, red, red)){.bg-black\/60{background-color:color-mix(in oklab, var(--color-black) 60%, transparent)}}.bg-emerald-50{background-color:var(--color-emerald-50)}.bg-emerald-100{background-color:var(--color-emerald-100)}.bg-emerald-600{background-color:var(--color-emerald-600)}.bg-indigo-50{background-color:var(--color-indigo-50)}.bg-indigo-100{background-color:var(--color-indigo-100)}.bg-indigo-600{background-color:var(--color-indigo-600)}.bg-indigo-800{background-color:var(--color-indigo-800)}.bg-indigo-900{background-color:var(--color-indigo-900)}.bg-indigo-950\/40{background-color:#1e1a4d66}@supports (color:color-mix(in lab, red, red)){.bg-indigo-950\/40{background-color:color-mix(in oklab, var(--color-indigo-950) 40%, transparent)}}.bg-purple-100{background-color:var(--color-purple-100)}.bg-rose-50{background-color:var(--color-rose-50)}.bg-rose-50\/40{background-color:#fff1f266}@supports (color:color-mix(in lab, red, red)){.bg-rose-50\/40{background-color:color-mix(in oklab, var(--color-rose-50) 40%, transparent)}}.bg-rose-100{background-color:var(--color-rose-100)}.bg-rose-200{background-color:var(--color-rose-200)}.bg-rose-500{background-color:var(--color-rose-500)}.bg-rose-600{background-color:var(--color-rose-600)}.bg-slate-50{background-color:var(--color-slate-50)}.bg-slate-100{background-color:var(--color-slate-100)}.bg-slate-200{background-color:var(--color-slate-200)}.bg-slate-900\/50{background-color:#0f172b80}@supports (color:color-mix(in lab, red, red)){.bg-slate-900\/50{background-color:color-mix(in oklab, var(--color-slate-900) 50%, transparent)}}.bg-slate-900\/60{background-color:#0f172b99}@supports (color:color-mix(in lab, red, red)){.bg-slate-900\/60{background-color:color-mix(in oklab, var(--color-slate-900) 60%, transparent)}}.bg-white{background-color:var(--color-white)}.bg-gradient-to-br{--tw-gradient-position:to bottom right in oklab;background-image:linear-gradient(var(--tw-gradient-stops))}.from-indigo-900{--tw-gradient-from:var(--color-indigo-900);--tw-gradient-stops:var(--tw-gradient-via-stops,var(--tw-gradient-position), var(--tw-gradient-from) var(--tw-gradient-from-position), var(--tw-gradient-to) var(--tw-gradient-to-position))}.to-indigo-800{--tw-gradient-to:var(--color-indigo-800);--tw-gradient-stops:var(--tw-gradient-via-stops,var(--tw-gradient-position), var(--tw-gradient-from) var(--tw-gradient-from-position), var(--tw-gradient-to) var(--tw-gradient-to-position))}.object-contain{object-fit:contain}.p-1\.5{padding:calc(var(--spacing) * 1.5)}.p-2{padding:calc(var(--spacing) * 2)}.p-3{padding:calc(var(--spacing) * 3)}.p-4{padding:calc(var(--spacing) * 4)}.p-5{padding:calc(var(--spacing) * 5)}.p-6{padding:calc(var(--spacing) * 6)}.p-8{padding:calc(var(--spacing) * 8)}.p-12{padding:calc(var(--spacing) * 12)}.px-1\.5{padding-inline:calc(var(--spacing) * 1.5)}.px-2{padding-inline:calc(var(--spacing) * 2)}.px-2\.5{padding-inline:calc(var(--spacing) * 2.5)}.px-3{padding-inline:calc(var(--spacing) * 3)}.px-3\.5{padding-inline:calc(var(--spacing) * 3.5)}.px-4{padding-inline:calc(var(--spacing) * 4)}.px-5{padding-inline:calc(var(--spacing) * 5)}.px-6{padding-inline:calc(var(--spacing) * 6)}.py-0\.5{padding-block:calc(var(--spacing) * .5)}.py-1{padding-block:var(--spacing)}.py-1\.5{padding-block:calc(var(--spacing) * 1.5)}.py-2{padding-block:calc(var(--spacing) * 2)}.py-2\.5{padding-block:calc(var(--spacing) * 2.5)}.py-3{padding-block:calc(var(--spacing) * 3)}.py-3\.5{padding-block:calc(var(--spacing) * 3.5)}.py-4{padding-block:calc(var(--spacing) * 4)}.py-6{padding-block:calc(var(--spacing) * 6)}.py-12{padding-block:calc(var(--spacing) * 12)}.pt-2{padding-top:calc(var(--spacing) * 2)}.pt-3{padding-top:calc(var(--spacing) * 3)}.pt-4{padding-top:calc(var(--spacing) * 4)}.pt-6{padding-top:calc(var(--spacing) * 6)}.pr-1{padding-right:var(--spacing)}.pr-4{padding-right:calc(var(--spacing) * 4)}.pr-16{padding-right:calc(var(--spacing) * 16)}.pb-2{padding-bottom:calc(var(--spacing) * 2)}.pb-3{padding-bottom:calc(var(--spacing) * 3)}.pb-4{padding-bottom:calc(var(--spacing) * 4)}.pl-3{padding-left:calc(var(--spacing) * 3)}.pl-3\.5{padding-left:calc(var(--spacing) * 3.5)}.pl-5{padding-left:calc(var(--spacing) * 5)}.pl-10{padding-left:calc(var(--spacing) * 10)}.text-center{text-align:center}.text-left{text-align:left}.text-right{text-align:right}.font-mono{font-family:var(--font-mono)}.font-sans{font-family:var(--font-sans)}.text-2xl{font-size:var(--text-2xl);line-height:var(--tw-leading,var(--text-2xl--line-height))}.text-3xl{font-size:var(--text-3xl);line-height:var(--tw-leading,var(--text-3xl--line-height))}.text-4xl{font-size:var(--text-4xl);line-height:var(--tw-leading,var(--text-4xl--line-height))}.text-base{font-size:var(--text-base);line-height:var(--tw-leading,var(--text-base--line-height))}.text-lg{font-size:var(--text-lg);line-height:var(--tw-leading,var(--text-lg--line-height))}.text-sm{font-size:var(--text-sm);line-height:var(--tw-leading,var(--text-sm--line-height))}.text-xl{font-size:var(--text-xl);line-height:var(--tw-leading,var(--text-xl--line-height))}.text-xs{font-size:var(--text-xs);line-height:var(--tw-leading,var(--text-xs--line-height))}.text-\[10px\]{font-size:10px}.text-\[11px\]{font-size:11px}.font-black{--tw-font-weight:var(--font-weight-black);font-weight:var(--font-weight-black)}.font-bold{--tw-font-weight:var(--font-weight-bold);font-weight:var(--font-weight-bold)}.font-extrabold{--tw-font-weight:var(--font-weight-extrabold);font-weight:var(--font-weight-extrabold)}.font-light{--tw-font-weight:var(--font-weight-light);font-weight:var(--font-weight-light)}.font-medium{--tw-font-weight:var(--font-weight-medium);font-weight:var(--font-weight-medium)}.font-normal{--tw-font-weight:var(--font-weight-normal);font-weight:var(--font-weight-normal)}.font-semibold{--tw-font-weight:var(--font-weight-semibold);font-weight:var(--font-weight-semibold)}.tracking-tight{--tw-tracking:var(--tracking-tight);letter-spacing:var(--tracking-tight)}.tracking-wider{--tw-tracking:var(--tracking-wider);letter-spacing:var(--tracking-wider)}.whitespace-nowrap{white-space:nowrap}.text-amber-300{color:var(--color-amber-300)}.text-amber-400{color:var(--color-amber-400)}.text-amber-600{color:var(--color-amber-600)}.text-amber-700{color:var(--color-amber-700)}.text-amber-800{color:var(--color-amber-800)}.text-emerald-300{color:var(--color-emerald-300)}.text-emerald-600{color:var(--color-emerald-600)}.text-emerald-700{color:var(--color-emerald-700)}.text-emerald-800{color:var(--color-emerald-800)}.text-indigo-200{color:var(--color-indigo-200)}.text-indigo-300{color:var(--color-indigo-300)}.text-indigo-400{color:var(--color-indigo-400)}.text-indigo-600{color:var(--color-indigo-600)}.text-indigo-700{color:var(--color-indigo-700)}.text-indigo-800{color:var(--color-indigo-800)}.text-indigo-900{color:var(--color-indigo-900)}.text-purple-800{color:var(--color-purple-800)}.text-rose-400{color:var(--color-rose-400)}.text-rose-600{color:var(--color-rose-600)}.text-rose-700{color:var(--color-rose-700)}.text-rose-800{color:var(--color-rose-800)}.text-slate-300{color:var(--color-slate-300)}.text-slate-400{color:var(--color-slate-400)}.text-slate-500{color:var(--color-slate-500)}.text-slate-600{color:var(--color-slate-600)}.text-slate-700{color:var(--color-slate-700)}.text-slate-800{color:var(--color-slate-800)}.text-slate-900{color:var(--color-slate-900)}.text-white{color:var(--color-white)}.uppercase{text-transform:uppercase}.antialiased{-webkit-font-smoothing:antialiased;-moz-osx-font-smoothing:grayscale}.opacity-70{opacity:.7}.shadow-2xl{--tw-shadow:0 25px 50px -12px var(--tw-shadow-color,#00000040);box-shadow:var(--tw-inset-shadow), var(--tw-inset-ring-shadow), var(--tw-ring-offset-shadow), var(--tw-ring-shadow), var(--tw-shadow)}.shadow-inner{--tw-shadow:inset 0 2px 4px 0 var(--tw-shadow-color,#0000000d);box-shadow:var(--tw-inset-shadow), var(--tw-inset-ring-shadow), var(--tw-ring-offset-shadow), var(--tw-ring-shadow), var(--tw-shadow)}.shadow-lg{--tw-shadow:0 10px 15px -3px var(--tw-shadow-color,#0000001a), 0 4px 6px -4px var(--tw-shadow-color,#0000001a);box-shadow:var(--tw-inset-shadow), var(--tw-inset-ring-shadow), var(--tw-ring-offset-shadow), var(--tw-ring-shadow), var(--tw-shadow)}.shadow-md{--tw-shadow:0 4px 6px -1px var(--tw-shadow-color,#0000001a), 0 2px 4px -2px var(--tw-shadow-color,#0000001a);box-shadow:var(--tw-inset-shadow), var(--tw-inset-ring-shadow), var(--tw-ring-offset-shadow), var(--tw-ring-shadow), var(--tw-shadow)}.shadow-sm{--tw-shadow:0 1px 3px 0 var(--tw-shadow-color,#0000001a), 0 1px 2px -1px var(--tw-shadow-color,#0000001a);box-shadow:var(--tw-inset-shadow), var(--tw-inset-ring-shadow), var(--tw-ring-offset-shadow), var(--tw-ring-shadow), var(--tw-shadow)}.shadow-xl{--tw-shadow:0 20px 25px -5px var(--tw-shadow-color,#0000001a), 0 8px 10px -6px var(--tw-shadow-color,#0000001a);box-shadow:var(--tw-inset-shadow), var(--tw-inset-ring-shadow), var(--tw-ring-offset-shadow), var(--tw-ring-shadow), var(--tw-shadow)}.filter{filter:var(--tw-blur, ) var(--tw-brightness, ) var(--tw-contrast, ) var(--tw-grayscale, ) var(--tw-hue-rotate, ) var(--tw-invert, ) var(--tw-saturate, ) var(--tw-sepia, ) var(--tw-drop-shadow, )}.backdrop-blur-sm{--tw-backdrop-blur:blur(var(--blur-sm));-webkit-backdrop-filter:var(--tw-backdrop-blur, ) var(--tw-backdrop-brightness, ) var(--tw-backdrop-contrast, ) var(--tw-backdrop-grayscale, ) var(--tw-backdrop-hue-rotate, ) var(--tw-backdrop-invert, ) var(--tw-backdrop-opacity, ) var(--tw-backdrop-saturate, ) var(--tw-backdrop-sepia, );backdrop-filter:var(--tw-backdrop-blur, ) var(--tw-backdrop-brightness, ) var(--tw-backdrop-contrast, ) var(--tw-backdrop-grayscale, ) var(--tw-backdrop-hue-rotate, ) var(--tw-backdrop-invert, ) var(--tw-backdrop-opacity, ) var(--tw-backdrop-saturate, ) var(--tw-backdrop-sepia, )}.backdrop-blur-xs{--tw-backdrop-blur:blur(var(--blur-xs));-webkit-backdrop-filter:var(--tw-backdrop-blur, ) var(--tw-backdrop-brightness, ) var(--tw-backdrop-contrast, ) var(--tw-backdrop-grayscale, ) var(--tw-backdrop-hue-rotate, ) var(--tw-backdrop-invert, ) var(--tw-backdrop-opacity, ) var(--tw-backdrop-saturate, ) var(--tw-backdrop-sepia, );backdrop-filter:var(--tw-backdrop-blur, ) var(--tw-backdrop-brightness, ) var(--tw-backdrop-contrast, ) var(--tw-backdrop-grayscale, ) var(--tw-backdrop-hue-rotate, ) var(--tw-backdrop-invert, ) var(--tw-backdrop-opacity, ) var(--tw-backdrop-saturate, ) var(--tw-backdrop-sepia, )}.transition{transition-property:color,background-color,border-color,outline-color,text-decoration-color,fill,stroke,--tw-gradient-from,--tw-gradient-via,--tw-gradient-to,opacity,box-shadow,transform,translate,scale,rotate,filter,-webkit-backdrop-filter,backdrop-filter,display,content-visibility,overlay,pointer-events;transition-timing-function:var(--tw-ease,var(--default-transition-timing-function));transition-duration:var(--tw-duration,var(--default-transition-duration))}.transition-all{transition-property:all;transition-timing-function:var(--tw-ease,var(--default-transition-timing-function));transition-duration:var(--tw-duration,var(--default-transition-duration))}.transition-colors{transition-property:color,background-color,border-color,outline-color,text-decoration-color,fill,stroke,--tw-gradient-from,--tw-gradient-via,--tw-gradient-to;transition-timing-function:var(--tw-ease,var(--default-transition-timing-function));transition-duration:var(--tw-duration,var(--default-transition-duration))}.transition-transform{transition-property:transform,translate,scale,rotate;transition-timing-function:var(--tw-ease,var(--default-transition-timing-function));transition-duration:var(--tw-duration,var(--default-transition-duration))}.duration-300{--tw-duration:.3s;transition-duration:.3s}.ease-in-out{--tw-ease:var(--ease-in-out);transition-timing-function:var(--ease-in-out)}.select-none{-webkit-user-select:none;user-select:none}:is(:where(.group):is([open],:popover-open,:open) .group-open\:rotate-180){rotate:180deg}@media (hover:hover){:is(:where(.group):hover .group-hover\:scale-105){--tw-scale-x:105%;--tw-scale-y:105%;--tw-scale-z:105%;scale:var(--tw-scale-x) var(--tw-scale-y)}.hover\:border-indigo-300:hover{border-color:var(--color-indigo-300)}.hover\:border-indigo-400:hover{border-color:var(--color-indigo-400)}.hover\:bg-amber-100:hover{background-color:var(--color-amber-100)}.hover\:bg-emerald-100:hover{background-color:var(--color-emerald-100)}.hover\:bg-emerald-700:hover{background-color:var(--color-emerald-700)}.hover\:bg-indigo-50:hover{background-color:var(--color-indigo-50)}.hover\:bg-indigo-100:hover{background-color:var(--color-indigo-100)}.hover\:bg-indigo-500:hover{background-color:var(--color-indigo-500)}.hover\:bg-indigo-700:hover{background-color:var(--color-indigo-700)}.hover\:bg-indigo-800:hover{background-color:var(--color-indigo-800)}.hover\:bg-rose-50:hover{background-color:var(--color-rose-50)}.hover\:bg-rose-100:hover{background-color:var(--color-rose-100)}.hover\:bg-rose-700:hover{background-color:var(--color-rose-700)}.hover\:bg-slate-50:hover{background-color:var(--color-slate-50)}.hover\:bg-slate-50\/70:hover{background-color:#f8fafcb3}@supports (color:color-mix(in lab, red, red)){.hover\:bg-slate-50\/70:hover{background-color:color-mix(in oklab, var(--color-slate-50) 70%, transparent)}}.hover\:bg-slate-50\/80:hover{background-color:#f8fafccc}@supports (color:color-mix(in lab, red, red)){.hover\:bg-slate-50\/80:hover{background-color:color-mix(in oklab, var(--color-slate-50) 80%, transparent)}}.hover\:bg-slate-100:hover{background-color:var(--color-slate-100)}.hover\:bg-slate-200:hover{background-color:var(--color-slate-200)}.hover\:text-emerald-900:hover{color:var(--color-emerald-900)}.hover\:text-indigo-200:hover{color:var(--color-indigo-200)}.hover\:text-indigo-600:hover{color:var(--color-indigo-600)}.hover\:text-indigo-700:hover{color:var(--color-indigo-700)}.hover\:text-rose-900:hover{color:var(--color-rose-900)}.hover\:text-slate-700:hover{color:var(--color-slate-700)}.hover\:text-white:hover{color:var(--color-white)}.hover\:underline:hover{text-decoration-line:underline}}.focus\:border-indigo-500:focus{border-color:var(--color-indigo-500)}.focus\:ring-2:focus{--tw-ring-shadow:var(--tw-ring-inset, ) 0 0 0 calc(2px + var(--tw-ring-offset-width)) var(--tw-ring-color,currentcolor);box-shadow:var(--tw-inset-shadow), var(--tw-inset-ring-shadow), var(--tw-ring-offset-shadow), var(--tw-ring-shadow), var(--tw-shadow)}.focus\:ring-indigo-300:focus{--tw-ring-color:var(--color-indigo-300)}.focus\:ring-indigo-500:focus{--tw-ring-color:var(--color-indigo-500)}.focus\:ring-rose-500:focus{--tw-ring-color:var(--color-rose-500)}.focus\:outline-none:focus{--tw-outline-style:none;outline-style:none}@media (min-width:40rem){.sm\:col-span-2{grid-column:span 2/span 2}.sm\:mt-0{margin-top:0}.sm\:flex{display:flex}.sm\:w-48{width:calc(var(--spacing) * 48)}.sm\:w-60{width:calc(var(--spacing) * 60)}.sm\:w-64{width:calc(var(--spacing) * 64)}.sm\:grid-cols-2{grid-template-columns:repeat(2,minmax(0,1fr))}.sm\:grid-cols-4{grid-template-columns:repeat(4,minmax(0,1fr))}.sm\:flex-row{flex-direction:row}.sm\:items-center{align-items:center}.sm\:justify-between{justify-content:space-between}.sm\:p-8{padding:calc(var(--spacing) * 8)}.sm\:px-6{padding-inline:calc(var(--spacing) * 6)}.sm\:px-12{padding-inline:calc(var(--spacing) * 12)}.sm\:text-5xl{font-size:var(--text-5xl);line-height:var(--tw-leading,var(--text-5xl--line-height))}.sm\:text-sm{font-size:var(--text-sm);line-height:var(--tw-leading,var(--text-sm--line-height))}}@media (min-width:48rem){.md\:static{position:static}.md\:sticky{position:sticky}.md\:inset-y-auto{inset-block:auto}.md\:top-0{top:0}.md\:z-0{z-index:0}.md\:flex{display:flex}.md\:hidden{display:none}.md\:inline-flex{display:inline-flex}.md\:h-screen{height:100vh}.md\:w-20{width:calc(var(--spacing) * 20)}.md\:w-64{width:calc(var(--spacing) * 64)}.md\:shrink-0{flex-shrink:0}.md\:translate-x-0{--tw-translate-x:0px;translate:var(--tw-translate-x) var(--tw-translate-y)}.md\:grid-cols-2{grid-template-columns:repeat(2,minmax(0,1fr))}.md\:flex-col{flex-direction:column}.md\:justify-center{justify-content:center}}@media (min-width:64rem){.lg\:col-span-2{grid-column:span 2/span 2}.lg\:col-span-6{grid-column:span 6/span 6}.lg\:grid-cols-3{grid-template-columns:repeat(3,minmax(0,1fr))}.lg\:grid-cols-5{grid-template-columns:repeat(5,minmax(0,1fr))}.lg\:grid-cols-6{grid-template-columns:repeat(6,minmax(0,1fr))}.lg\:px-8{padding-inline:calc(var(--spacing) * 8)}}:where(.dark\:divide-slate-700:where(.dark,.dark *)>:not(:last-child)){border-color:var(--color-slate-700)}:where(.dark\:divide-slate-800:where(.dark,.dark *)>:not(:last-child)){border-color:var(--color-slate-800)}.dark\:border-emerald-800:where(.dark,.dark *){border-color:var(--color-emerald-800)}.dark\:border-rose-800:where(.dark,.dark *){border-color:var(--color-rose-800)}.dark\:border-slate-700:where(.dark,.dark *){border-color:var(--color-slate-700)}.dark\:border-slate-800:where(.dark,.dark *){border-color:var(--color-slate-800)}.dark\:bg-emerald-950\/50:where(.dark,.dark *){background-color:#002c2280}@supports (color:color-mix(in lab, red, red)){.dark\:bg-emerald-950\/50:where(.dark,.dark *){background-color:color-mix(in oklab, var(--color-emerald-950) 50%, transparent)}}.dark\:bg-indigo-950\/40:where(.dark,.dark *){background-color:#1e1a4d66}@supports (color:color-mix(in lab, red, red)){.dark\:bg-indigo-950\/40:where(.dark,.dark *){background-color:color-mix(in oklab, var(--color-indigo-950) 40%, transparent)}}.dark\:bg-rose-950\/50:where(.dark,.dark *){background-color:#4d021880}@supports (color:color-mix(in lab, red, red)){.dark\:bg-rose-950\/50:where(.dark,.dark *){background-color:color-mix(in oklab, var(--color-rose-950) 50%, transparent)}}.dark\:bg-slate-800:where(.dark,.dark *){background-color:var(--color-slate-800)}.dark\:bg-slate-800\/60:where(.dark,.dark *){background-color:#1d293d99}@supports (color:color-mix(in lab, red, red)){.dark\:bg-slate-800\/60:where(.dark,.dark *){background-color:color-mix(in oklab, var(--color-slate-800) 60%, transparent)}}.dark\:bg-slate-900:where(.dark,.dark *){background-color:var(--color-slate-900)}.dark\:bg-slate-950:where(.dark,.dark *){background-color:var(--color-slate-950)}.dark\:text-emerald-200:where(.dark,.dark *){color:var(--color-emerald-200)}.dark\:text-emerald-400:where(.dark,.dark *){color:var(--color-emerald-400)}.dark\:text-rose-200:where(.dark,.dark *){color:var(--color-rose-200)}.dark\:text-rose-400:where(.dark,.dark *){color:var(--color-rose-400)}.dark\:text-slate-100:where(.dark,.dark *){color:var(--color-slate-100)}.dark\:text-slate-200:where(.dark,.dark *){color:var(--color-slate-200)}.dark\:text-slate-300:where(.dark,.dark *){color:var(--color-slate-300)}.dark\:text-slate-400:where(.dark,.dark *){color:var(--color-slate-400)}.dark\:text-slate-500:where(.dark,.dark *){color:var(--color-slate-500)}@media (hover:hover){.dark\:hover\:bg-rose-950\/50:where(.dark,.dark *):hover{background-color:#4d021880}@supports (color:color-mix(in lab, red, red)){.dark\:hover\:bg-rose-950\/50:where(.dark,.dark *):hover{background-color:color-mix(in oklab, var(--color-rose-950) 50%, transparent)}}.dark\:hover\:bg-slate-700:where(.dark,.dark *):hover{background-color:var(--color-slate-700)}.dark\:hover\:bg-slate-800:where(.dark,.dark *):hover{background-color:var(--color-slate-800)}.dark\:hover\:bg-slate-800\/60:where(.dark,.dark *):hover{background-color:#1d293d99}@supports (color:color-mix(in lab, red, red)){.dark\:hover\:bg-slate-800\/60:where(.dark,.dark *):hover{background-color:color-mix(in oklab, var(--color-slate-800) 60%, transparent)}}.dark\:hover\:text-indigo-400:where(.dark,.dark *):hover{color:var(--color-indigo-400)}.dark\:hover\:text-slate-200:where(.dark,.dark *):hover{color:var(--color-slate-200)}}}@property --tw-translate-x{syntax:"*";inherits:false;initial-value:0}@property --tw-translate-y{syntax:"*";inherits:false;initial-value:0}@property --tw-translate-z{syntax:"*";inherits:false;initial-value:0}@property --tw-rotate-x{syntax:"*";inherits:false}@property --tw-rotate-y{syntax:"*";inherits:false}@property --tw-rotate-z{syntax:"*";inherits:false}@property --tw-skew-x{syntax:"*";inherits:false}@property --tw-skew-y{syntax:"*";inherits:false}@property --tw-space-y-reverse{syntax:"*";inherits:false;initial-value:0}@property --tw-space-x-reverse{syntax:"*";inherits:false;initial-value:0}@property --tw-divide-y-reverse{syntax:"*";inherits:false;initial-value:0}@property --tw-border-style{syntax:"*";inherits:false;initial-value:solid}@property --tw-gradient-position{syntax:"*";inherits:false}@property --tw-gradient-from{syntax:"<color>";inherits:false;initial-value:#0000}@property --tw-gradient-via{syntax:"<color>";inherits:false;initial-value:#0000}@property --tw-gradient-to{syntax:"<color>";inherits:false;initial-value:#0000}@property --tw-gradient-stops{syntax:"*";inherits:false}@property --tw-gradient-via-stops{syntax:"*";inherits:false}@property --tw-gradient-from-position{syntax:"<length-percentage>";inherits:false;initial-value:0%}@property --tw-gradient-via-position{syntax:"<length-percentage>";inherits:false;initial-value:50%}@property --tw-gradient-to-position{syntax:"<length-percentage>";inherits:false;initial-value:100%}@property --tw-font-weight{syntax:"*";inherits:false}@property --tw-tracking{syntax:"*";inherits:false}@property --tw-shadow{syntax:"*";inherits:false;initial-value:0 0 #0000}@property --tw-shadow-color{syntax:"*";inherits:false}@property --tw-shadow-alpha{syntax:"<percentage>";inherits:false;initial-value:100%}@property --tw-inset-shadow{syntax:"*";inherits:false;initial-value:0 0 #0000}@property --tw-inset-shadow-color{syntax:"*";inherits:false}@property --tw-inset-shadow-alpha{syntax:"<percentage>";inherits:false;initial-value:100%}@property --tw-ring-color{syntax:"*";inherits:false}@property --tw-ring-shadow{syntax:"*";inherits:false;initial-value:0 0 #0000}@property --tw-inset-ring-color{syntax:"*";inherits:false}@property --tw-inset-ring-shadow{syntax:"*";inherits:false;initial-value:0 0 #0000}@property --tw-ring-inset{syntax:"*";inherits:false}@property --tw-ring-offset-width{syntax:"<length>";inherits:false;initial-value:0}@property --tw-ring-offset-color{syntax:"*";inherits:false;initial-value:#fff}@property --tw-ring-offset-shadow{syntax:"*";inherits:false;initial-value:0 0 #0000}@property --tw-blur{syntax:"*";inherits:false}@property --tw-brightness{syntax:"*";inherits:false}@property --tw-contrast{syntax:"*";inherits:false}@property --tw-grayscale{syntax:"*";inherits:false}@property --tw-hue-rotate{syntax:"*";inherits:false}@property --tw-invert{syntax:"*";inherits:false}@property --tw-opacity{syntax:"*";inherits:false}@property --tw-saturate{syntax:"*";inherits:false}@property --tw-sepia{syntax:"*";inherits:false}@property --tw-drop-shadow{syntax:"*";inherits:false}@property --tw-drop-shadow-color{syntax:"*";inherits:false}@property --tw-drop-shadow-alpha{syntax:"<percentage>";inherits:false;initial-value:100%}@property --tw-drop-shadow-size{syntax:"*";inherits:false}@property --tw-backdrop-blur{syntax:"*";inherits:false}@property --tw-backdrop-brightness{syntax:"*";inherits:false}@property --tw-backdrop-contrast{syntax:"*";inherits:false}@property --tw-backdrop-grayscale{syntax:"*";inherits:false}@property --tw-backdrop-hue-rotate{syntax:"*";inherits:false}@property --tw-backdrop-invert{syntax:"*";inherits:false}@property --tw-backdrop-opacity{syntax:"*";inherits:false}@property --tw-backdrop-saturate{syntax:"*";inherits:false}@property --tw-backdrop-sepia{syntax:"*";inherits:false}@property --tw-duration{syntax:"*";inherits:false}@property --tw-ease{syntax:"*";inherits:false}@property --tw-scale-x{syntax:"*";inherits:false;initial-value:1}@property --tw-scale-y{syntax:"*";inherits:false;initial-value:1}@property --tw-scale-z{syntax:"*";inherits:false;initial-value:1}
```
