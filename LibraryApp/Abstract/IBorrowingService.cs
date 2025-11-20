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