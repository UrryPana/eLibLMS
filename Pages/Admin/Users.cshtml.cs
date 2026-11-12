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
