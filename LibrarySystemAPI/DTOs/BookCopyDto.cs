namespace LibrarySystemAPI.DTOs
{
    public class BookCopyDto
    {
        public string CopyId { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string AuthorName { get; set; } = null!;
        public string Condition { get; set; } = null!;
        public string Status { get; set; } = null!;
    }
}
