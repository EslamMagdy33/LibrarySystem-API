namespace LibrarySystemAPI.Models
{
    public class Member : LibraryUser
    {
        public string MembershipId { get; private set; } = null!;
        public string? Email { get; private set; }
        public DateOnly? MembershipDate { get; private set; }
        public DateOnly? DateOfBirth { get; private set; }

        private readonly List<BorrowTransaction> _transactions = new();
        public IReadOnlyList<BorrowTransaction> Transactions => _transactions;

        private static int _counter = 1;

        public Member(string name, string? email, DateOnly? membershipDate, string phone, DateOnly? dateOfBirth)
            : base(name, phone)
        {
            MembershipId = $"MEM-{_counter++:D3}";
            Email = email;
            MembershipDate = membershipDate;
            DateOfBirth = dateOfBirth;
        }
        public Member(string name, string phone)
            : this(name, null, null, phone, DateOnly.FromDateTime(DateTime.Today)) { }

        public void AddTransaction(BorrowTransaction transaction) =>
            _transactions.Add(transaction);

        public override string ToDisplay()=>$"Id:{MembershipId} | Name:{Name} | Phone:{Phone} | Email:{Email ?? "N/A"} | Borrows:{Transactions.Count}";

    }
}
