using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem
{
    // Entity Framework Core: reading, adding and editing books in the database
    public static class BookRepository
    {
        // All books with their author and category (Include = JOIN)
        public static List<Book> GetAllBooks()
        {
            using (LibraryContext db = new LibraryContext())
            {
                var books = from b in db.Books.Include(b => b.Author).Include(b => b.Category)
                            orderby b.Title
                            select b;
                return books.ToList();
            }
        }

        public static List<Author> GetAuthors()
        {
            using (LibraryContext db = new LibraryContext())
            {
                var authors = from a in db.Authors
                              orderby a.Name
                              select a;
                return authors.ToList();
            }
        }

        public static List<Category> GetCategories()
        {
            using (LibraryContext db = new LibraryContext())
            {
                var categories = from c in db.Categories
                                 orderby c.Name
                                 select c;
                return categories.ToList();
            }
        }

        // LINQ to Entities: is there ANOTHER book with this ISBN in the database?
        public static bool IsbnExists(string isbn, int ignoreBookID)
        {
            using (LibraryContext db = new LibraryContext())
            {
                var result = from b in db.Books
                             where b.ISBN == isbn && b.BookID != ignoreBookID
                             select b;
                return result.Any();
            }
        }

        // ===== TRANSACTION: add the book AND write it in the ActivityLog =====
        // Both are saved, or nothing is saved
        public static void AddBook(Book book)
        {
            using (LibraryContext db = new LibraryContext())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.Authors.Attach(book.Author);         // already in the database, don't insert it again
                        db.Categories.Attach(book.Category);
                        db.Books.Add(book);
                        db.SaveChanges();

                        db.ActivityLogs.Add(new ActivityLog("Add", book.Title, Session.GetUsername()));
                        db.SaveChanges();

                        transaction.Commit();                   // everything OK: save for real
                    }
                    catch
                    {
                        transaction.Rollback();                 // something failed: cancel everything
                        throw;                                  // send the error to the form
                    }
                }
            }
        }

        // ===== TRANSACTION: edit the book AND write it in the ActivityLog =====
        public static void UpdateBook(Book book)
        {
            using (LibraryContext db = new LibraryContext())
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.Authors.Attach(book.Author);
                        db.Categories.Attach(book.Category);
                        db.Books.Update(book);                  // UPDATE Books ... WHERE BookID = ...
                        db.SaveChanges();

                        db.ActivityLogs.Add(new ActivityLog("Edit", book.Title, Session.GetUsername()));
                        db.SaveChanges();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}