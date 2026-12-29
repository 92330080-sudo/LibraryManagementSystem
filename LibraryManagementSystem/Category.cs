namespace LibraryManagementSystem
{
    public class Category
    {
        public int ID { get; private set; }
        public string Name { get; set; }

        public Category(int id, string name)
        {
            ID = id;
            Name = name;
        }
        // Entity Framework Core uses this empty constructor
        // when it creates Category objects from the rows of the database
        private Category()
        {
            Name = "";
        }

        public override string? ToString()
        {
            return Name;
        }

        // Two categories are the same if they have the same ID
        public override bool Equals(object? obj)
        {
            if (obj is Category)
            {
                return ID == ((Category)obj).ID;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ID;
        }
    }
}