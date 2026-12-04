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

        // The ComboBox shows the text returned by ToString()
        public override string? ToString()
        {
            return Name;
        }
    }
}