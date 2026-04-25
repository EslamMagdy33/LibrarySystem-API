namespace LibrarySystemAPI.DTOs
{
    public class BorrowRequestDto // the member [MEM 0001 ] take book [ id ]
    {
        public string MemberId { get; set; } = null!;
        public string CopyId { get; set; } = null!;
    }

    public class BorrowResponseDto // the member returns the book (id) with title () by (member name) today !
    {
        public string CopyId { get; set; } = null!;
        public string BookTitle { get; set; } = null!;
        public string BorrowedBy { get; set; } = null!;
        public string DueDate { get; set; } = null!;
    }

    public class ReturnResponseDto // after he returns that book is he late ? is fine ? what the msg ?
    {
        public string CopyId { get; set; } = null!;
        public string BookTitle { get; set; } = null!;
        public bool IsLate { get; set; }
        public decimal Fine { get; set; }
        public string Message { get; set; } = null!;
    }
}
