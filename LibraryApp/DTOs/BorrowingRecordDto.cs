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