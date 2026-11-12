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
