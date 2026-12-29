namespace LibraryManagementSystem
{
    public partial class frm_books : Form
    {
        public frm_books()
        {
            InitializeComponent();
        }

        private void frm_books_Load(object sender, EventArgs e)
        {
            cb_searchBy.Items.Add("Title");
            cb_searchBy.Items.Add("Author");
            cb_searchBy.Items.Add("Category");
            cb_searchBy.Items.Add("ISBN");
            cb_searchBy.SelectedIndex = 0;      // this also shows the books (SelectedIndexChanged)
        }

        // ===== Show a list of books in the table =====
        private void ShowBooks(IEnumerable<Book> list)
        {
            dgv_books.Rows.Clear();
            foreach (var book in list)
            {
                int index = dgv_books.Rows.Add(book.Title, book.Author.Name, book.Category.Name,
                                               book.PublishYear, book.ISBN, book.Quantity);
                dgv_books.Rows[index].Tag = book;       // keep the Book object inside the row
            }
            lbl_count.Text = "Books: " + dgv_books.Rows.Count;
            UpdateButtons();
        }

        // ===== Search with LINQ (runs every time the text changes) =====
        private void FilterBooks()
        {
            string key = txt_search.Text.Trim().ToLower();

            IEnumerable<Book> result;
            if (key == "")
            {
                result = LibraryData.Books;
            }
            else if (cb_searchBy.Text == "Title")
            {
                result = from b in LibraryData.Books
                         where b.Title.ToLower().Contains(key)
                         select b;
            }
            else if (cb_searchBy.Text == "Author")
            {
                result = from b in LibraryData.Books
                         where b.Author.Name.ToLower().Contains(key)
                         select b;
            }
            else if (cb_searchBy.Text == "Category")
            {
                result = from b in LibraryData.Books
                         where b.Category.Name.ToLower().Contains(key)
                         select b;
            }
            else
            {
                result = from b in LibraryData.Books
                         where b.ISBN.Contains(key)
                         select b;
            }

            ShowBooks(result);
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            FilterBooks();
        }

        private void cb_searchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterBooks();
        }

        private void btn_clearSearch_Click(object sender, EventArgs e)
        {
            txt_search.Text = "";       // TextChanged runs FilterBooks and shows all books
            txt_search.Focus();
        }

        // ===== Selected row =====
        private Book? GetSelectedBook()
        {
            if (dgv_books.SelectedRows.Count == 0)
                return null;
            return (Book)dgv_books.SelectedRows[0].Tag;
        }

        // Edit and Delete work only when a book is selected
        private void UpdateButtons()
        {
            bool selected = dgv_books.SelectedRows.Count > 0;
            btn_edit.Enabled = selected;
            btn_delete.Enabled = selected;
        }

        private void dgv_books_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        // ===== Tell the main form to update the numbers in the status bar =====
        private void RefreshSummary()
        {
            frm_main main = (frm_main)this.MdiParent;
            main.ShowSummary();
        }

        // ===== Add =====
        private void btn_add_Click(object sender, EventArgs e)
        {
            frm_bookDetails details = new frm_bookDetails();        // empty form = add mode
            if (details.ShowDialog() == DialogResult.OK)             // OK = the user saved
            {
                FilterBooks();
                RefreshSummary();
            }
        }

        // ===== Edit (button or double-click on a row) =====
        private void btn_edit_Click(object sender, EventArgs e)
        {
            EditSelectedBook();
        }

        private void dgv_books_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)        // -1 = the header row
            {
                EditSelectedBook();
            }
        }

        private void EditSelectedBook()
        {
            Book? book = GetSelectedBook();
            if (book == null)
            {
                MessageBox.Show("Please select a book first", "No book selected",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frm_bookDetails details = new frm_bookDetails(book);    // filled form = edit mode
            if (details.ShowDialog() == DialogResult.OK)
            {
                FilterBooks();
                RefreshSummary();
            }
        }

        // ===== Delete =====
        private void btn_delete_Click(object sender, EventArgs e)
        {
            Book? book = GetSelectedBook();
            if (book == null)
            {
                MessageBox.Show("Please select a book first", "No book selected",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult answer = MessageBox.Show("Are you sure you want to delete \"" + book.Title + "\"?",
                                                  "Delete Book", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer == DialogResult.Yes)
            {
                LibraryData.Books.Remove(book);
                FilterBooks();
                RefreshSummary();
            }
        }
    }
}
## Phase 2 - Database

The application is now connected to a **SQL Server** database (`LibraryDB`) designed in SSMS.
Script: `Database/LibraryDB.sql`

### Tables
- **Users**, **Authors**, **Categories**, **Books** (foreign keys to Authors and Categories), **ActivityLog**
- Constraints: PRIMARY KEY, FOREIGN KEY, UNIQUE (ISBN, Username, names), CHECK (PublishYear, Quantity, ISBN length)

### Data access
- **Entity Framework Core** (`LibraryContext`, `BookRepository`): load books with authors and categories, add and edit books, ISBN check
- **ADO.NET** (`AdoHelper`): login, delete, summary numbers and statistical reports

### Transactions
- Add / Edit (EF Core): the book and its ActivityLog row are saved together, or nothing is saved
- Delete (ADO.NET `SqlTransaction`): the DELETE and the ActivityLog INSERT are saved together, or nothing is saved

### How to run
1. Install SQL Server Express and SSMS
2. Open `Database/LibraryDB.sql` in SSMS and press Execute
3. If your server name is not `localhost\SQLEXPRESS`, change it in `DbConfig.cs`
4. Open `LibraryManagementSystem.slnx` in Visual Studio and press F5

Test cases: see `TestCases.md`