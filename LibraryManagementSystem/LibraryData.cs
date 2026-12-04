namespace LibraryManagementSystem
{
    // All the data of the program is kept in memory (List<T>)
    // "static" means all the forms share the same lists
    public static class LibraryData
    {
        public static List<User> Users = new List<User>();
        public static List<Author> Authors = new List<Author>();
        public static List<Category> Categories = new List<Category>();
        public static List<Book> Books = new List<Book>();
        public static int NextBookID = 1;

        public static void LoadSampleData()
        {
            Users.Add(new User("admin", "admin123", "Administrator"));
            Users.Add(new User("librarian", "lib123", "Librarian"));

            Categories.Add(new Category(1, "Programming"));
            Categories.Add(new Category(2, "Science"));
            Categories.Add(new Category(3, "Novel"));
            Categories.Add(new Category(4, "History"));
            Categories.Add(new Category(5, "Self-Development"));

            Authors.Add(new Author(1, "Robert C. Martin"));
            Authors.Add(new Author(2, "Andrew Hunt"));
            Authors.Add(new Author(3, "Stephen Hawking"));
            Authors.Add(new Author(4, "George Orwell"));
            Authors.Add(new Author(5, "Yuval Noah Harari"));
            Authors.Add(new Author(6, "James Clear"));
            Authors.Add(new Author(7, "Carl Sagan"));

            AddBook("Clean Code", "9780132350884", Authors[0], Categories[0], 2008, 3);
            AddBook("The Clean Coder", "9780137081073", Authors[0], Categories[0], 2011, 2);
            AddBook("The Pragmatic Programmer", "9780201616224", Authors[1], Categories[0], 1999, 4);
            AddBook("A Brief History of Time", "9780553380163", Authors[2], Categories[1], 1988, 5);
            AddBook("1984", "9780451524935", Authors[3], Categories[2], 1949, 6);
            AddBook("Animal Farm", "9780451526342", Authors[3], Categories[2], 1945, 2);
            AddBook("Sapiens", "9780062316097", Authors[4], Categories[3], 2011, 3);
            AddBook("Atomic Habits", "9780735211292", Authors[5], Categories[4], 2018, 7);
            AddBook("Cosmos", "9780345539434", Authors[6], Categories[1], 1980, 1);
        }

        private static void AddBook(string title, string isbn, Author author, Category category, int year, int quantity)
        {
            Books.Add(new Book(NextBookID, title, isbn, author, category, year, quantity));
            NextBookID++;
        }
    }
}