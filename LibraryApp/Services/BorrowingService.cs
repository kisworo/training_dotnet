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