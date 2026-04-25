namespace LibrarySystemAPI.DTOs
{
    public class MemberDto
    {
        public string MembershipId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string MembershipDate { get; set; } = null!;
        public int TotalBorrows { get; set; }
    }
    public class RegisterMemberDto
    {
        public string Name { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
