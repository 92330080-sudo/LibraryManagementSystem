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

        public override string? ToString()
        {
            return Name;
        }
    }
}