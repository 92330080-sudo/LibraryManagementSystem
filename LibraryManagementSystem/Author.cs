namespace LibraryManagementSystem
{
    public class Author
    {
        public int ID { get; private set; }
        public string Name { get; set; }

        public Author(int id, string name)
        {
            ID = id;
            Name = name;
        }
        // Entity Framework Core uses this empty constructor
        // when it creates Author objects from the rows of the database
        private Author()
        {
            Name = "";
        }

        // The ComboBox shows the text returned by ToString()
        public override string? ToString()
        {
            return Name;
        }

        // Two authors are the same if they have the same ID
        // (the ComboBox uses Equals to select the author of a book)
        public override bool Equals(object? obj)
        {
            if (obj is Author)
            {
                return ID == ((Author)obj).ID;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ID;
        }
    }
}