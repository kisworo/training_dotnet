# Panduan Pembuatan Aplikasi Library Management System

## Daftar Isi
1. [Deskripsi Proyek](#deskripsi-proyek)
2. [Persiapan Awal](#persiapan-awal)
3. [Struktur Proyek](#struktur-proyek)
4. [Pembuatan Models](#pembuatan-models)
5. [Pembuatan Abstract/Interfaces](#pembuatan-abstractinterfaces)
6. [Pembuatan DTOs](#pembuatan-dtos)
7. [Pembuatan Services](#pembuatan-services)
8. [Pembuatan Database Context](#pembuatan-database-context)
9. [Konfigurasi Database MySQL](#konfigurasi-database-mysql)
10. [Pembuatan Data Seeder](#pembuatan-data-seeder)
11. [Pembuatan Controllers](#pembuatan-controllers)
12. [Konfigurasi Program.cs](#konfigurasi-programcs)
13. [Menjalankan Aplikasi](#menjalankan-aplikasi)

## Deskripsi Proyek

Aplikasi Library Management System adalah sistem manajemen perpustakaan yang memungkinkan pengguna untuk mengelola buku, anggota, dan peminjaman buku. Sistem ini menyediakan API RESTful untuk operasi CRUD (Create, Read, Update, Delete) pada entitas buku, anggota, dan catatan peminjaman.

## Persiapan Awal

### 1. Membuat Proyek
```bash
dotnet new webapi -n LibraryApp --no-https
cd LibraryApp
```

### 2. Membuat Struktur Direktori
```bash
mkdir Controllers Models Abstract Services DTOs
```

### 3. Menambahkan Paket yang Dibutuhkan
```bash
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Swashbuckle.AspNetCore --version 6.5.0
```

## Struktur Proyek

Setelah menyelesaikan langkah-langkah awal, struktur proyek akan terlihat seperti berikut:

```
LibraryApp/
├── Controllers/
│   ├── BooksController.cs
│   ├── MembersController.cs
│   └── BorrowingRecordsController.cs
├── Models/
│   ├── Book.cs
│   ├── Member.cs
│   └── BorrowingRecord.cs
├── Abstract/
│   ├── IBookService.cs
│   ├── IMemberService.cs
│   └── IBorrowingService.cs
├── Services/
│   ├── BookService.cs
│   ├── MemberService.cs
│   ├── BorrowingService.cs
│   └── DataSeeder.cs
├── DTOs/
│   ├── BookDto.cs
│   ├── MemberDto.cs
│   └── BorrowingRecordDto.cs
├── LibraryContext.cs
├── appsettings.json
├── Program.cs
└── panduan.md
```

## Pembuatan Models

### 1. Membuat Model Book

File: `Models/Book.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string ISBN { get; set; } = string.Empty;
        
        public int PublicationYear { get; set; }
        
        public string? Description { get; set; }
        
        public int CopiesAvailable { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
```

### 2. Membuat Model Member

File: `Models/Member.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Member
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        public string? Address { get; set; }
        
        public DateTime MembershipDate { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
```

### 3. Membuat Model BorrowingRecord

File: `Models/BorrowingRecord.cs`
```csharp
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class BorrowingRecord
    {
        public int Id { get; set; }
        
        public int BookId { get; set; }
        public Book? Book { get; set; }
        
        public int MemberId { get; set; }
        public Member? Member { get; set; }
        
        public DateTime BorrowedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ReturnedDate { get; set; }
        
        public DateTime DueDate { get; set; }
        
        public bool IsReturned { get; set; } = false;
        
        public decimal FineAmount { get; set; } = 0;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
```

## Pembuatan Abstract/Interfaces

### 1. Membuat Interface IBookService

File: `Abstract/IBookService.cs`
```csharp
using LibraryApp.DTOs;
using LibraryApp.Models;

namespace LibraryApp.Abstract
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllBooksAsync();
        Task<BookDto?> GetBookByIdAsync(int id);
        Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);
        Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto);
        Task<bool> DeleteBookAsync(int id);
        Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm);
    }
}
```

### 2. Membuat Interface IMemberService

File: `Abstract/IMemberService.cs`
```csharp
using LibraryApp.DTOs;
using LibraryApp.Models;

namespace LibraryApp.Abstract
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllMembersAsync();
        Task<MemberDto?> GetMemberByIdAsync(int id);
        Task<MemberDto> CreateMemberAsync(CreateMemberDto createMemberDto);
        Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto updateMemberDto);
        Task<bool> DeleteMemberAsync(int id);
        Task<IEnumerable<MemberDto>> SearchMembersAsync(string searchTerm);
    }
}
```

### 3. Membuat Interface IBorrowingService

File: `Abstract/IBorrowingService.cs`
```csharp
using LibraryApp.DTOs;
using LibraryApp.Models;

namespace LibraryApp.Abstract
{
    public interface IBorrowingService
    {
        Task<IEnumerable<BorrowingRecordDto>> GetAllBorrowingRecordsAsync();
        Task<BorrowingRecordDto?> GetBorrowingRecordByIdAsync(int id);
        Task<BorrowingRecordDto> CreateBorrowingRecordAsync(CreateBorrowingRecordDto createBorrowingRecordDto);
        Task<BorrowingRecordDto?> UpdateBorrowingRecordAsync(int id, UpdateBorrowingRecordDto updateBorrowingRecordDto);
        Task<bool> DeleteBorrowingRecordAsync(int id);
        Task<IEnumerable<BorrowingRecordDto>> GetBorrowingRecordsForMemberAsync(int memberId);
        Task<IEnumerable<BorrowingRecordDto>> GetBorrowingRecordsForBookAsync(int bookId);
        Task<bool> ReturnBookAsync(int borrowingRecordId);
    }
}
```

## Pembuatan DTOs

### 1. Membuat DTO Book

File: `DTOs/BookDto.cs`
```csharp
namespace LibraryApp.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string? Description { get; set; }
        public int CopiesAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    public class CreateBookDto
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublicationYear { get; set; }
        public string? Description { get; set; }
        public int CopiesAvailable { get; set; } = 1;
    }
    
    public class UpdateBookDto
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int? PublicationYear { get; set; }
        public string? Description { get; set; }
        public int? CopiesAvailable { get; set; }
    }
}
```

### 2. Membuat DTO Member

File: `DTOs/MemberDto.cs`
```csharp
namespace LibraryApp.DTOs
{
    public class MemberDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public DateTime MembershipDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    public class CreateMemberDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
    }
    
    public class UpdateMemberDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool? IsActive { get; set; }
    }
}
```

### 3. Membuat DTO BorrowingRecord

File: `DTOs/BorrowingRecordDto.cs`
```csharp
namespace LibraryApp.DTOs
{
    public class BorrowingRecordDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public DateTime BorrowedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsReturned { get; set; }
        public decimal FineAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    public class CreateBorrowingRecordDto
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public DateTime DueDate { get; set; }
    }
    
    public class UpdateBorrowingRecordDto
    {
        public DateTime? ReturnedDate { get; set; }
        public bool? IsReturned { get; set; }
        public decimal? FineAmount { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
```

## Pembuatan Services

### 1. Membuat Service BookService

File: `Services/BookService.cs`
```csharp
using LibraryApp.Abstract;
using LibraryApp.DTOs;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _context;

        public BookService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var books = await _context.Books
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear,
                    Description = b.Description,
                    CopiesAvailable = b.CopiesAvailable,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt
                })
                .ToListAsync();

            return books;
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _context.Books
                .Where(b => b.Id == id)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear,
                    Description = b.Description,
                    CopiesAvailable = b.CopiesAvailable,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt
                })
                .FirstOrDefaultAsync();

            return book;
        }

        public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
        {
            var book = new Book
            {
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                ISBN = createBookDto.ISBN,
                PublicationYear = createBookDto.PublicationYear,
                Description = createBookDto.Description,
                CopiesAvailable = createBookDto.CopiesAvailable,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                Description = book.Description,
                CopiesAvailable = book.CopiesAvailable,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };

            return bookDto;
        }

        public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return null;
            }

            if (updateBookDto.Title != null) book.Title = updateBookDto.Title;
            if (updateBookDto.Author != null) book.Author = updateBookDto.Author;
            if (updateBookDto.ISBN != null) book.ISBN = updateBookDto.ISBN;
            if (updateBookDto.PublicationYear.HasValue) book.PublicationYear = updateBookDto.PublicationYear.Value;
            if (updateBookDto.Description != null) book.Description = updateBookDto.Description;
            if (updateBookDto.CopiesAvailable.HasValue) book.CopiesAvailable = updateBookDto.CopiesAvailable.Value;
            
            book.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var bookDto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublicationYear = book.PublicationYear,
                Description = book.Description,
                CopiesAvailable = book.CopiesAvailable,
                CreatedAt = book.CreatedAt,
                UpdatedAt = book.UpdatedAt
            };

            return bookDto;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return false;
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm)
        {
            var books = await _context.Books
                .Where(b => b.Title.Contains(searchTerm) || 
                           b.Author.Contains(searchTerm) || 
                           b.ISBN.Contains(searchTerm))
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Author = b.Author,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear,
                    Description = b.Description,
                    CopiesAvailable = b.CopiesAvailable,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt
                })
                .ToListAsync();

            return books;
        }
    }
}
```

### 2. Membuat Service MemberService

File: `Services/MemberService.cs`
```csharp
using LibraryApp.Abstract;
using LibraryApp.DTOs;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services
{
    public class MemberService : IMemberService
    {
        private readonly LibraryContext _context;

        public MemberService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
        {
            var members = await _context.Members
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .ToListAsync();

            return members;
        }

        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            var member = await _context.Members
                .Where(m => m.Id == id)
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .FirstOrDefaultAsync();

            return member;
        }

        public async Task<MemberDto> CreateMemberAsync(CreateMemberDto createMemberDto)
        {
            var member = new Member
            {
                FirstName = createMemberDto.FirstName,
                LastName = createMemberDto.LastName,
                Email = createMemberDto.Email,
                PhoneNumber = createMemberDto.PhoneNumber,
                Address = createMemberDto.Address,
                MembershipDate = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            var memberDto = new MemberDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                MembershipDate = member.MembershipDate,
                IsActive = member.IsActive,
                CreatedAt = member.CreatedAt,
                UpdatedAt = member.UpdatedAt
            };

            return memberDto;
        }

        public async Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto updateMemberDto)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return null;
            }

            if (updateMemberDto.FirstName != null) member.FirstName = updateMemberDto.FirstName;
            if (updateMemberDto.LastName != null) member.LastName = updateMemberDto.LastName;
            if (updateMemberDto.Email != null) member.Email = updateMemberDto.Email;
            if (updateMemberDto.PhoneNumber != null) member.PhoneNumber = updateMemberDto.PhoneNumber;
            if (updateMemberDto.Address != null) member.Address = updateMemberDto.Address;
            if (updateMemberDto.IsActive.HasValue) member.IsActive = updateMemberDto.IsActive.Value;
            
            member.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var memberDto = new MemberDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                MembershipDate = member.MembershipDate,
                IsActive = member.IsActive,
                CreatedAt = member.CreatedAt,
                UpdatedAt = member.UpdatedAt
            };

            return memberDto;
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return false;
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MemberDto>> SearchMembersAsync(string searchTerm)
        {
            var members = await _context.Members
                .Where(m => m.FirstName.Contains(searchTerm) || 
                           m.LastName.Contains(searchTerm) || 
                           m.Email.Contains(searchTerm))
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .ToListAsync();

            return members;
        }
    }
}
```

### 3. Membuat Service BorrowingService

File: `Services/BorrowingService.cs`
```csharp
using LibraryApp.Abstract;
using LibraryApp.DTOs;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly LibraryContext _context;

        public BorrowingService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BorrowingRecordDto>> GetAllBorrowingRecordsAsync()
        {
            var borrowingRecords = await _context.BorrowingRecords
                .Include(br => br.Book)
                .Include(br => br.Member)
                .Select(br => new BorrowingRecordDto
                {
                    Id = br.Id,
                    BookId = br.BookId,
                    BookTitle = br.Book != null ? br.Book.Title : string.Empty,
                    MemberId = br.MemberId,
                    MemberName = br.Member != null ? $"{br.Member.FirstName} {br.Member.LastName}" : string.Empty,
                    BorrowedDate = br.BorrowedDate,
                    ReturnedDate = br.ReturnedDate,
                    DueDate = br.DueDate,
                    IsReturned = br.IsReturned,
                    FineAmount = br.FineAmount,
                    CreatedAt = br.CreatedAt,
                    UpdatedAt = br.UpdatedAt
                })
                .ToListAsync();

            return borrowingRecords;
        }

        public async Task<BorrowingRecordDto?> GetBorrowingRecordByIdAsync(int id)
        {
            var borrowingRecord = await _context.BorrowingRecords
                .Include(br => br.Book)
                .Include(br => br.Member)
                .Where(br => br.Id == id)
                .Select(br => new BorrowingRecordDto
                {
                    Id = br.Id,
                    BookId = br.BookId,
                    BookTitle = br.Book != null ? br.Book.Title : string.Empty,
                    MemberId = br.MemberId,
                    MemberName = br.Member != null ? $"{br.Member.FirstName} {br.Member.LastName}" : string.Empty,
                    BorrowedDate = br.BorrowedDate,
                    ReturnedDate = br.ReturnedDate,
                    DueDate = br.DueDate,
                    IsReturned = br.IsReturned,
                    FineAmount = br.FineAmount,
                    CreatedAt = br.CreatedAt,
                    UpdatedAt = br.UpdatedAt
                })
                .FirstOrDefaultAsync();

            return borrowingRecord;
        }

        public async Task<BorrowingRecordDto> CreateBorrowingRecordAsync(CreateBorrowingRecordDto createBorrowingRecordDto)
        {
            // Check if the book is available
            var book = await _context.Books.FindAsync(createBorrowingRecordDto.BookId);
            if (book == null || book.CopiesAvailable <= 0)
            {
                throw new ArgumentException("Book is not available for borrowing.");
            }

            var borrowingRecord = new BorrowingRecord
            {
                BookId = createBorrowingRecordDto.BookId,
                MemberId = createBorrowingRecordDto.MemberId,
                BorrowedDate = DateTime.UtcNow,
                DueDate = createBorrowingRecordDto.DueDate,
                IsReturned = false,
                FineAmount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Decrease the available copies
            book.CopiesAvailable--;

            _context.BorrowingRecords.Add(borrowingRecord);
            await _context.SaveChangesAsync();

            var borrowingRecordDto = new BorrowingRecordDto
            {
                Id = borrowingRecord.Id,
                BookId = borrowingRecord.BookId,
                BookTitle = book.Title,
                MemberId = borrowingRecord.MemberId,
                MemberName = $"{(await _context.Members.FindAsync(borrowingRecord.MemberId))?.FirstName} {(await _context.Members.FindAsync(borrowingRecord.MemberId))?.LastName}",
                BorrowedDate = borrowingRecord.BorrowedDate,
                ReturnedDate = borrowingRecord.ReturnedDate,
                DueDate = borrowingRecord.DueDate,
                IsReturned = borrowingRecord.IsReturned,
                FineAmount = borrowingRecord.FineAmount,
                CreatedAt = borrowingRecord.CreatedAt,
                UpdatedAt = borrowingRecord.UpdatedAt
            };

            return borrowingRecordDto;
        }

        public async Task<BorrowingRecordDto?> UpdateBorrowingRecordAsync(int id, UpdateBorrowingRecordDto updateBorrowingRecordDto)
        {
            var borrowingRecord = await _context.BorrowingRecords.FindAsync(id);
            if (borrowingRecord == null)
            {
                return null;
            }

            if (updateBorrowingRecordDto.ReturnedDate.HasValue) borrowingRecord.ReturnedDate = updateBorrowingRecordDto.ReturnedDate.Value;
            if (updateBorrowingRecordDto.IsReturned.HasValue) borrowingRecord.IsReturned = updateBorrowingRecordDto.IsReturned.Value;
            if (updateBorrowingRecordDto.FineAmount.HasValue) borrowingRecord.FineAmount = updateBorrowingRecordDto.FineAmount.Value;
            if (updateBorrowingRecordDto.DueDate.HasValue) borrowingRecord.DueDate = updateBorrowingRecordDto.DueDate.Value;
            
            borrowingRecord.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var book = await _context.Books.FindAsync(borrowingRecord.BookId);
            var member = await _context.Members.FindAsync(borrowingRecord.MemberId);

            var borrowingRecordDto = new BorrowingRecordDto
            {
                Id = borrowingRecord.Id,
                BookId = borrowingRecord.BookId,
                BookTitle = book != null ? book.Title : string.Empty,
                MemberId = borrowingRecord.MemberId,
                MemberName = member != null ? $"{member.FirstName} {member.LastName}" : string.Empty,
                BorrowedDate = borrowingRecord.BorrowedDate,
                ReturnedDate = borrowingRecord.ReturnedDate,
                DueDate = borrowingRecord.DueDate,
                IsReturned = borrowingRecord.IsReturned,
                FineAmount = borrowingRecord.FineAmount,
                CreatedAt = borrowingRecord.CreatedAt,
                UpdatedAt = borrowingRecord.UpdatedAt
            };

            return borrowingRecordDto;
        }

        public async Task<bool> DeleteBorrowingRecordAsync(int id)
        {
            var borrowingRecord = await _context.BorrowingRecords.FindAsync(id);
            if (borrowingRecord == null)
            {
                return false;
            }

            // If the book hasn't been returned, increase the available copies
            if (!borrowingRecord.IsReturned)
            {
                var book = await _context.Books.FindAsync(borrowingRecord.BookId);
                if (book != null)
                {
                    book.CopiesAvailable++;
                }
            }

            _context.BorrowingRecords.Remove(borrowingRecord);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<BorrowingRecordDto>> GetBorrowingRecordsForMemberAsync(int memberId)
        {
            var borrowingRecords = await _context.BorrowingRecords
                .Include(br => br.Book)
                .Include(br => br.Member)
                .Where(br => br.MemberId == memberId)
                .Select(br => new BorrowingRecordDto
                {
                    Id = br.Id,
                    BookId = br.BookId,
                    BookTitle = br.Book != null ? br.Book.Title : string.Empty,
                    MemberId = br.MemberId,
                    MemberName = br.Member != null ? $"{br.Member.FirstName} {br.Member.LastName}" : string.Empty,
                    BorrowedDate = br.BorrowedDate,
                    ReturnedDate = br.ReturnedDate,
                    DueDate = br.DueDate,
                    IsReturned = br.IsReturned,
                    FineAmount = br.FineAmount,
                    CreatedAt = br.CreatedAt,
                    UpdatedAt = br.UpdatedAt
                })
                .ToListAsync();

            return borrowingRecords;
        }

        public async Task<IEnumerable<BorrowingRecordDto>> GetBorrowingRecordsForBookAsync(int bookId)
        {
            var borrowingRecords = await _context.BorrowingRecords
                .Include(br => br.Book)
                .Include(br => br.Member)
                .Where(br => br.BookId == bookId)
                .Select(br => new BorrowingRecordDto
                {
                    Id = br.Id,
                    BookId = br.BookId,
                    BookTitle = br.Book != null ? br.Book.Title : string.Empty,
                    MemberId = br.MemberId,
                    MemberName = br.Member != null ? $"{br.Member.FirstName} {br.Member.LastName}" : string.Empty,
                    BorrowedDate = br.BorrowedDate,
                    ReturnedDate = br.ReturnedDate,
                    DueDate = br.DueDate,
                    IsReturned = br.IsReturned,
                    FineAmount = br.FineAmount,
                    CreatedAt = br.CreatedAt,
                    UpdatedAt = br.UpdatedAt
                })
                .ToListAsync();

            return borrowingRecords;
        }

        public async Task<bool> ReturnBookAsync(int borrowingRecordId)
        {
            var borrowingRecord = await _context.BorrowingRecords.FindAsync(borrowingRecordId);
            if (borrowingRecord == null || borrowingRecord.IsReturned)
            {
                return false;
            }

            borrowingRecord.IsReturned = true;
            borrowingRecord.ReturnedDate = DateTime.UtcNow;
            
            // Calculate fine if the book is returned after due date
            if (borrowingRecord.DueDate < DateTime.UtcNow)
            {
                var daysOverdue = (DateTime.UtcNow - borrowingRecord.DueDate).Days;
                borrowingRecord.FineAmount = daysOverdue * 1000; // 1000 per day fine
            }
            
            borrowingRecord.UpdatedAt = DateTime.UtcNow;

            // Increase the available copies
            var book = await _context.Books.FindAsync(borrowingRecord.BookId);
            if (book != null)
            {
                book.CopiesAvailable++;
            }

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
```

## Pembuatan Database Context

File: `LibraryContext.cs`
```csharp
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<BorrowingRecord> BorrowingRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Author).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ISBN).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Description).HasMaxLength(1000);
            });

            // Configure Member entity
            modelBuilder.Entity<Member>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Address).HasMaxLength(500);
            });

            // Configure BorrowingRecord entity
            modelBuilder.Entity<BorrowingRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Book)
                      .WithMany()
                      .HasForeignKey(e => e.BookId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Member)
                      .WithMany()
                      .HasForeignKey(e => e.MemberId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
```

## Konfigurasi Database MySQL

File: `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LibraryDB;User Id=root;Password=rootpassword;SslMode=None;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## Pembuatan Data Seeder

File: `Services/DataSeeder.cs`
```csharp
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
```

## Pembuatan Controllers

### 1. Membuat Controller BooksController

File: `Controllers/BooksController.cs`
```csharp
using LibraryApp.Abstract;
using LibraryApp.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAllBooks()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> CreateBook(CreateBookDto createBookDto)
        {
            var book = await _bookService.CreateBookAsync(createBookDto);
            return CreatedAtAction(nameof(GetBookById), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BookDto>> UpdateBook(int id, UpdateBookDto updateBookDto)
        {
            var book = await _bookService.UpdateBookAsync(id, updateBookDto);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var result = await _bookService.DeleteBookAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<BookDto>>> SearchBooks([FromQuery] string searchTerm)
        {
            var books = await _bookService.SearchBooksAsync(searchTerm);
            return Ok(books);
        }
    }
}
```

### 2. Membuat Controller MembersController

File: `Controllers/MembersController.cs`
```csharp
using LibraryApp.Abstract;
using LibraryApp.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetAllMembers()
        {
            var members = await _memberService.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemberDto>> GetMemberById(int id)
        {
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return Ok(member);
        }

        [HttpPost]
        public async Task<ActionResult<MemberDto>> CreateMember(CreateMemberDto createMemberDto)
        {
            var member = await _memberService.CreateMemberAsync(createMemberDto);
            return CreatedAtAction(nameof(GetMemberById), new { id = member.Id }, member);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MemberDto>> UpdateMember(int id, UpdateMemberDto updateMemberDto)
        {
            var member = await _memberService.UpdateMemberAsync(id, updateMemberDto);
            if (member == null)
            {
                return NotFound();
            }
            return Ok(member);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var result = await _memberService.DeleteMemberAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> SearchMembers([FromQuery] string searchTerm)
        {
            var members = await _memberService.SearchMembersAsync(searchTerm);
            return Ok(members);
        }
    }
}
```

### 3. Membuat Controller BorrowingRecordsController

File: `Controllers/BorrowingRecordsController.cs`
```csharp
using LibraryApp.Abstract;
using LibraryApp.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowingRecordsController : ControllerBase
    {
        private readonly IBorrowingService _borrowingService;

        public BorrowingRecordsController(IBorrowingService borrowingService)
        {
            _borrowingService = borrowingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowingRecordDto>>> GetAllBorrowingRecords()
        {
            var records = await _borrowingService.GetAllBorrowingRecordsAsync();
            return Ok(records);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BorrowingRecordDto>> GetBorrowingRecordById(int id)
        {
            var record = await _borrowingService.GetBorrowingRecordByIdAsync(id);
            if (record == null)
            {
                return NotFound();
            }
            return Ok(record);
        }

        [HttpPost]
        public async Task<ActionResult<BorrowingRecordDto>> CreateBorrowingRecord(
            CreateBorrowingRecordDto createBorrowingRecordDto)
        {
            var record = await _borrowingService.CreateBorrowingRecordAsync(createBorrowingRecordDto);
            return CreatedAtAction(nameof(GetBorrowingRecordById), new { id = record.Id }, record);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BorrowingRecordDto>> UpdateBorrowingRecord(int id, UpdateBorrowingRecordDto updateBorrowingRecordDto)
        {
            var record = await _borrowingService.UpdateBorrowingRecordAsync(id, updateBorrowingRecordDto);
            if (record == null)
            {
                return NotFound();
            }
            return Ok(record);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBorrowingRecord(int id)
        {
            var result = await _borrowingService.DeleteBorrowingRecordAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPut("{id}/return")]
        public async Task<ActionResult<bool>> ReturnBook(int id)
        {
            var result = await _borrowingService.ReturnBookAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpGet("member/{memberId}")]
        public async Task<ActionResult<IEnumerable<BorrowingRecordDto>>> GetBorrowingRecordsForMember(int memberId)
        {
            var records = await _borrowingService.GetBorrowingRecordsForMemberAsync(memberId);
            return Ok(records);
        }

        [HttpGet("book/{bookId}")]
        public async Task<ActionResult<IEnumerable<BorrowingRecordDto>>> GetBorrowingRecordsForBookAsync(int bookId)
        {
            var records = await _borrowingService.GetBorrowingRecordsForBookAsync(bookId);
            return Ok(records);
        }
    }
}
```

## Konfigurasi Program.cs

File: `Program.cs`
```csharp
using LibraryApp;
using LibraryApp.Abstract;
using LibraryApp.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Entity Framework
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Add services
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IBorrowingService, BorrowingService>();

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
    DataSeeder.SeedDatabase(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

## Menjalankan Aplikasi

Untuk menjalankan aplikasi, gunakan perintah berikut:

```bash
dotnet run
```

Aplikasi akan berjalan di:
- API endpoints: `http://localhost:5196/api/books`, `http://localhost:5196/api/members`, `http://localhost:5196/api/borrowingrecords`
- Swagger UI: `http://localhost:5196/swagger`

### Endpoint API yang Tersedia

1. **Books API**
   - GET `/api/books` - Mendapatkan semua buku
   - GET `/api/books/{id}` - Mendapatkan buku berdasarkan ID
   - POST `/api/books` - Membuat buku baru
   - PUT `/api/books/{id}` - Memperbarui buku
   - DELETE `/api/books/{id}` - Menghapus buku
   - GET `/api/books/search?searchTerm={searchTerm}` - Mencari buku

2. **Members API**
   - GET `/api/members` - Mendapatkan semua anggota
   - GET `/api/members/{id}` - Mendapatkan anggota berdasarkan ID
   - POST `/api/members` - Membuat anggota baru
   - PUT `/api/members/{id}` - Memperbarui anggota
   - DELETE `/api/members/{id}` - Menghapus anggota
   - GET `/api/members/search?searchTerm={searchTerm}` - Mencari anggota

3. **Borrowing Records API**
   - GET `/api/borrowingrecords` - Mendapatkan semua catatan peminjaman
   - GET `/api/borrowingrecords/{id}` - Mendapatkan catatan peminjaman berdasarkan ID
   - POST `/api/borrowingrecords` - Membuat catatan peminjaman baru
   - PUT `/api/borrowingrecords/{id}` - Memperbarui catatan peminjaman
   - DELETE `/api/borrowingrecords/{id}` - Menghapus catatan peminjaman
   - PUT `/api/borrowingrecords/{id}/return` - Mengembalikan buku
   - GET `/api/borrowingrecords/member/{memberId}` - Mendapatkan catatan peminjaman berdasarkan anggota
   - GET `/api/borrowingrecords/book/{bookId}` - Mendapatkan catatan peminjaman berdasarkan buku

### Fitur Aplikasi

1. **Manajemen Buku**
   - CRUD operasi untuk buku
   - Pencarian buku berdasarkan judul, penulis, atau ISBN
   - Pelacakan jumlah buku yang tersedia

2. **Manajemen Anggota**
   - CRUD operasi untuk anggota
   - Pencarian anggota berdasarkan nama atau email
   - Status keanggotaan aktif/non-aktif

3. **Manajemen Peminjaman**
   - Peminjaman buku oleh anggota
   - Pengembalian buku
   - Perhitungan denda keterlambatan (Rp 1000 per hari)
   - Pelacakan status peminjaman

4. **Swagger UI**
   - Dokumentasi API interaktif
   - Kemampuan untuk menguji endpoint API langsung dari browser

Aplikasi ini siap digunakan dan dapat dikembangkan lebih lanjut sesuai kebutuhan.