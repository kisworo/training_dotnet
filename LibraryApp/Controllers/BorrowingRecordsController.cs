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
