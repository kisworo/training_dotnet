using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services
{
    public class DataSeeder
    {
        public static void SeedDatabase(LibraryContext context)
        {
            // Check if there are already books in the database
            if (context.Books.Any())
            {
                return; // DB has been seeded
            }

            // Create sample books
            var books = new[]
            {
                new Book
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    ISBN = "978-0-7432-7356-5",
                    PublicationYear = 1925,
                    Description = "A classic American novel set in the Jazz Age.",
                    CopiesAvailable = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "To Kill a Mockingbird",
                    Author = "Harper Lee",
                    ISBN = "978-0-06-112008-4",
                    PublicationYear = 1960,
                    Description = "A gripping tale of racial injustice and childhood innocence.",
                    CopiesAvailable = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "1984",
                    Author = "George Orwell",
                    ISBN = "978-0-452-28423-4",
                    PublicationYear = 1949,
                    Description = "A dystopian social science fiction novel.",
                    CopiesAvailable = 4,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "Pride and Prejudice",
                    Author = "Jane Austen",
                    ISBN = "978-0-14-143951-8",
                    PublicationYear = 1813,
                    Description = "A romantic novel of manners.",
                    CopiesAvailable = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Book
                {
                    Title = "The Catcher in the Rye",
                    Author = "J.D. Salinger",
                    ISBN = "978-0-316-76948-0",
                    PublicationYear = 1951,
                    Description = "A story about teenage rebellion and angst.",
                    CopiesAvailable = 1,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.Books.AddRange(books);
            context.SaveChanges();

            // Create sample members
            var members = new[]
            {
                new Member
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@email.com",
                    PhoneNumber = "081234567890",
                    Address = "123 Main St, Anytown",
                    MembershipDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Member
                {
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@email.com",
                    PhoneNumber = "081234567891",
                    Address = "456 Oak Ave, Sometown",
                    MembershipDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Member
                {
                    FirstName = "Robert",
                    LastName = "Johnson",
                    Email = "robert.johnson@email.com",
                    PhoneNumber = "081234567892",
                    Address = "789 Pine Rd, Othertown",
                    MembershipDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Member
                {
                    FirstName = "Emily",
                    LastName = "Williams",
                    Email = "emily.williams@email.com",
                    PhoneNumber = "081234567893",
                    Address = "321 Elm St, Newtown",
                    MembershipDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Member
                {
                    FirstName = "Michael",
                    LastName = "Brown",
                    Email = "michael.brown@email.com",
                    PhoneNumber = "081234567894",
                    Address = "654 Maple Dr, Cityville",
                    MembershipDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.Members.AddRange(members);
            context.SaveChanges();

            // Create sample borrowing records
            var borrowingRecords = new[]
            {
                new BorrowingRecord
                {
                    BookId = 1,
                    MemberId = 1,
                    BorrowedDate = DateTime.UtcNow.AddDays(-10),
                    DueDate = DateTime.UtcNow.AddDays(5),
                    IsReturned = false,
                    FineAmount = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new BorrowingRecord
                {
                    BookId = 2,
                    MemberId = 2,
                    BorrowedDate = DateTime.UtcNow.AddDays(-15),
                    DueDate = DateTime.UtcNow.AddDays(-2),
                    IsReturned = false,
                    FineAmount = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new BorrowingRecord
                {
                    BookId = 3,
                    MemberId = 3,
                    BorrowedDate = DateTime.UtcNow.AddDays(-5),
                    DueDate = DateTime.UtcNow.AddDays(10),
                    IsReturned = false,
                    FineAmount = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new BorrowingRecord
                {
                    BookId = 4,
                    MemberId = 4,
                    BorrowedDate = DateTime.UtcNow.AddDays(-20),
                    DueDate = DateTime.UtcNow.AddDays(-5),
                    IsReturned = true,
                    ReturnedDate = DateTime.UtcNow.AddDays(-3),
                    FineAmount = 0,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.BorrowingRecords.AddRange(borrowingRecords);
            context.SaveChanges();
        }
    }
}