namespace LibraryManagementSystem
{
    public class Book
    {
        public int BookID { get; private set; }
        public string ISBN { get; set; }

        // Foreign keys (columns in the Books table)
        public int AuthorID { get; set; }
        public int CategoryID { get; set; }

        // Navigation properties (the related objects)
        public Author Author { get; set; }
        public Category Category { get; set; }

        private string _title = "";
        private int _publishYear;
        private int _quantity;

        public Book(int bookID, string title, string isbn, Author author, Category category,
                    int publishYear, int quantity)
        {
            BookID = bookID;
            Title = title;
            ISBN = isbn;
            Author = author;
            AuthorID = author.ID;
            Category = category;
            CategoryID = category.ID;
            PublishYear = publishYear;
            Quantity = quantity;
        }

        // Entity Framework Core uses this empty constructor
        // when it creates Book objects from the rows of the database
        private Book()
        {
            ISBN = "";
        }

        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
                if (value.Trim() == "")
                    throw new Exception("Title cannot be empty");
                _title = value;
            }
        }

        public int PublishYear
        {
            get
            {
                return _publishYear;
            }
            set
            {
                if (value < 1000 || value > DateTime.Now.Year)
                    throw new Exception("Publish year is not valid");
                _publishYear = value;
            }
        }

        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                if (value < 0)
                    throw new Exception("Quantity cannot be negative");
                _quantity = value;
            }
        }

        public override string? ToString()
        {
            return Title;
        }
    }
}