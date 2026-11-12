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
