using LibrarySystemAPI.Models;

namespace LibrarySystemAPI.Contracts
{
    public interface IBorrowable
    {
        void Boorrow(Member member, int loanDays = 14);
        decimal Return();
        bool IsAvailable();
    }
}
