using LibrarySystemAPI.Contracts;

namespace LibrarySystemAPI.Models
{
    public class Book:IDisplayable
    {
        public string ISBN { get;private set; }
        public string Title { get; private set; }
        public string AuthorName { get; private set; }
        public string Category { get; private set; }
        public int PublicationYear { get; set; }
        public Book(string iSbN, string title, string authorName, string category, int publicationYear)
        {
            ISBN = iSbN;
            Title = title;
            AuthorName = authorName;
            Category = category;
            PublicationYear = publicationYear;
        }
        public Book(string isbn,string title):this(isbn,title,"Unknown","General",0)
        {
            
        }
        public string ToDisplay() => $"{ISBN}] \"{Title}\" by {AuthorName} ({PublicationYear}) - {Category}";
    }
}
