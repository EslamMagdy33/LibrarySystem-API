using LibrarySystemAPI.Models;

namespace LibrarySystemAPI.Data
{
    public static class DataSeeder
    {
        public static LibraryBranch seed()
        {
            // librarian
            var manager = new Librarian("LIB-01", "Sara", salary: 500m, "0101235485", hireDate: new DateOnly(2019, 3, 5));
            // Branch
            var branch = new LibraryBranch("BR-01", "City Library — Nasr City Branch", "15 Nasr Road, Nasr City, Cairo", "01012345678", "Sat–Thu: 09:00 AM – 09:00 PM", manager);
            // Members
            branch.RegisterMember("Ahmed Kamal",
                new DateOnly(1998, 5, 10), "ahmed@email.com",
                "01098765432", new DateOnly(2023, 1, 20));

            branch.RegisterMember("Nour Hassan",
                new DateOnly(2001, 8, 22), "nour@email.com",
                "01155556677", new DateOnly(2024, 3, 5));

            branch.RegisterMember("Omar Samir", "01234567890");

            // Books
            var b1 = new Book("978-0-13-468599-1", "Clean Code",
                "Robert C. Martin", "Software Engineering", 2008);

            var b2 = new Book("978-0-13-235088-4", "The Pragmatic Programmer",
                "David Thomas", "Software Engineering", 1999);

            var b3 = new Book("978-0-06-112008-4", "To Kill a Mockingbird");
            // Book Copies
            branch.AddBookCopy(new BookCopy("COPY-001", b1, "Good"));
            branch.AddBookCopy(new BookCopy("COPY-002", b1, "Fair"));
            branch.AddBookCopy(new BookCopy("COPY-003", b2, "Excellent"));
            branch.AddBookCopy(new BookCopy("COPY-004", b3, "Good"));

            return branch;
        }
    }
}
