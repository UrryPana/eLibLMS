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
