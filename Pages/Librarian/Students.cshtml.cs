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
