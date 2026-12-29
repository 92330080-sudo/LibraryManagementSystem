namespace LibraryManagementSystem
{
    public partial class frm_books : Form
    {
        List<Book> books = new List<Book>();    // the books loaded from the database

        public frm_books()
        {
            InitializeComponent();
        }

        private void frm_books_Load(object sender, EventArgs e)
        {
            LoadBooks();

            cb_searchBy.Items.Add("Title");
            cb_searchBy.Items.Add("Author");
            cb_searchBy.Items.Add("Category");
            cb_searchBy.Items.Add("ISBN");
            cb_searchBy.SelectedIndex = 0;      // this also shows the books (SelectedIndexChanged)
        }

        // ===== Read all the books from the database (Entity Framework Core) =====
        private void LoadBooks()
        {
            try
            {
                books = BookRepository.GetAllBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load the books from the database:" + Environment.NewLine + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                books = new List<Book>();
            }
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
                result = books;
            }
            else if (cb_searchBy.Text == "Title")
            {
                result = from b in books
                         where b.Title.ToLower().Contains(key)
                         select b;
            }
            else if (cb_searchBy.Text == "Author")
            {
                result = from b in books
                         where b.Author.Name.ToLower().Contains(key)
                         select b;
            }
            else if (cb_searchBy.Text == "Category")
            {
                result = from b in books
                         where b.Category.Name.ToLower().Contains(key)
                         select b;
            }
            else
            {
                result = from b in books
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

        // After any change: read the books again from the database and show them
        private void ReloadAfterChange()
        {
            LoadBooks();
            FilterBooks();
            RefreshSummary();
        }

        // ===== Add =====
        private void btn_add_Click(object sender, EventArgs e)
        {
            frm_bookDetails details = new frm_bookDetails();        // empty form = add mode
            if (details.ShowDialog() == DialogResult.OK)             // OK = the user saved
            {
                ReloadAfterChange();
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
                ReloadAfterChange();
            }
        }

        // ===== Delete (ADO.NET with a transaction) =====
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
                try
                {
                    AdoHelper.DeleteBook(book.BookID, book.Title);
                    ReloadAfterChange();
                    MessageBox.Show("Book deleted successfully", "Done",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Cannot delete the book:" + Environment.NewLine + ex.Message,
                                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}