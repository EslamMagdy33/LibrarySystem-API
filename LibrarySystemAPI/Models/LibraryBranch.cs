namespace LibrarySystemAPI.Models
{
    public class LibraryBranch
    {
        public string BranchId { get; private set; }
        public string BranchName { get; private set; }
        public string Address { get; private set; }
        public string Phone { get; private set; }
        public string OpeningHours { get; private set; }
        public Librarian Manager { get; set; }


        private readonly List<BookCopy> _copies = new();
        private readonly List<Member> _members = new();

        public IReadOnlyList<BookCopy> Copies => _copies;
        public IReadOnlyList<Member> Members => _members;

        public IReadOnlyList<LibraryUser> Users
        {
            get
            {
                var users = new List<LibraryUser>();
                users.Add(Manager);
                users.AddRange(Members);
                return users;
            }
        }
        public LibraryBranch(string branchId, string branchName, string address, string phone, string openingHours, Librarian manager)
        {
            BranchId = branchId;
            BranchName = branchName;
            Address = address;
            Phone = phone;
            OpeningHours = openingHours;
            Manager = manager;
        }
        public Member RegisterMember(string name, string phone)
        {
            var member = new Member(name, phone);
            _members.Add(member);
            return member;
        }
        public Member RegisterMember(string name, DateOnly? dateOfBirth, string email, string phone, DateOnly membershipDate)
        {
            var member = new Member(name, email, membershipDate, phone, dateOfBirth);
            _members.Add(member);
            return member;
        }
        public Member FindMember(string membershipId)
        {
            var member = _members.FirstOrDefault(m =>
                m.MembershipId.Equals(membershipId.Trim().ToUpperInvariant(), StringComparison.Ordinal));

            if (member == null)
                throw new InvalidOperationException("Member not found.");

            return member;
        }
        public BookCopy FindCopy(string copyId)
        {
            var copy = _copies.FirstOrDefault(c =>
                c.CopyId.Equals(copyId.Trim().ToUpperInvariant(), StringComparison.Ordinal));

            if (copy == null)
                throw new InvalidOperationException("Book copy not found.");

            return copy;
        }
        public void AddBookCopy(BookCopy copy) => _copies.Add(copy);
        public List<BookCopy> GetAvailableCopies() =>
            _copies.Where(c => c.IsAvailable()).ToList();
    }
}
