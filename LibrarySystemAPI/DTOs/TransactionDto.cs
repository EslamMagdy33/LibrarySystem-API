namespace LibrarySystemAPI.DTOs
{
    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public string BookTitle { get; set; } = null!;
        public string CopyId { get; set; } = null!;
        public string BorrowDate { get; set; } = null!;
        public string DueDate { get; set; } = null!;
        public string ReturnDate { get; set; } = null!;
        public string Status { get; set; } = null!;
        public decimal Fine { get; set; }
    }
}
