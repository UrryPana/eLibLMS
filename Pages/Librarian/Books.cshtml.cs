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
