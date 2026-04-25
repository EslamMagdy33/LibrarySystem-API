namespace LibrarySystemAPI.Models
{
    public class BorrowTransaction
    {
        private const decimal FinePerDay = 10m;
        private static int _counter = 1000;

        public int TransactionId { get; private set; }
        public DateOnly BorrowDate { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateOnly? ReturnDate { get; private set; }
        public Member Member { get; private set; }
        public BookCopy BookCopy { get; private set; }

        public BorrowTransaction(Member member, BookCopy bookCopy, int loanDays)
        {
            TransactionId = ++_counter;
            Member = member;
            BookCopy = bookCopy;
            BorrowDate = DateOnly.FromDateTime(DateTime.Today);
            DueDate = DateOnly.FromDateTime(DateTime.Today.AddDays(loanDays));
        }
        public bool IsReturned() => ReturnDate.HasValue;
        public decimal CalculateFine()
        {
            DateOnly effDay=ReturnDate??DateOnly.FromDateTime(DateTime.Today);
            int overDays = effDay.DayNumber - DueDate.DayNumber;
            return overDays > 0 ? overDays * FinePerDay : 0;
        }
        public void MarkReturned(DateOnly returnDate) => ReturnDate = returnDate; 
    }
}
