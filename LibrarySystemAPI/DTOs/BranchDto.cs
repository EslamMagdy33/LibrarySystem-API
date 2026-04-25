namespace LibrarySystemAPI.DTOs
{
    public class BranchDto
    {
        public string BranchId { get; set; } = null!;
        public string BranchName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string OpeningHours { get; set; } = null!;
        public string ManagerName { get; set; } = null!;
        public int TotalMembers { get; set; }
        public int TotalCopies { get; set; }
    }
}
