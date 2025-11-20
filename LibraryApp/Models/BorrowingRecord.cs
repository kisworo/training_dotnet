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