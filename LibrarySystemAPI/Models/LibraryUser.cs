using LibrarySystemAPI.Contracts;

namespace LibrarySystemAPI.Models
{
    public abstract class LibraryUser :IDisplayable
    {
        public string Name { get; protected set; }
        public string Phone { get; protected set; }

        protected LibraryUser(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        public abstract string ToDisplay();
    }
}
