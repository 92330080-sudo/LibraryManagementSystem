namespace LibraryManagementSystem
{
    // One form for BOTH adding and editing a book
    public partial class frm_bookDetails : Form
    {
        Book? editingBook = null;      // null = we are adding a new book

        // used when adding a new book
        public frm_bookDetails()
        {
            InitializeComponent();
        }

        // used when editing a book: we receive the book to edit
        public frm_bookDetails(Book book)
        {
            InitializeComponent();
            editingBook = book;
        }

        private void frm_bookDetails_Load(object sender, EventArgs e)
        {
            nud_year.Maximum = DateTime.Now.Year;

            foreach (Author author in LibraryData.Authors)
            {
                cb_author.Items.Add(author);
            }
            foreach (Category category in LibraryData.Categories)
            {
                cb_category.Items.Add(category);
            }

            if (editingBook != null)
            {
                // edit mode: change the title and fill the fields with the book data
                this.Text = "Edit Book";
                lbl_header.Text = "Edit Book";
                txt_bookTitle.Text = editingBook.Title;
                txt_isbn.Text = editingBook.ISBN;
                cb_author.SelectedItem = editingBook.Author;
                cb_category.SelectedItem = editingBook.Category;
                nud_year.Value = editingBook.PublishYear;
                nud_quantity.Value = editingBook.Quantity;
            }
        }

        // ISBN accepts digits only
        private void txt_isbn_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private bool ValidateInputs()
        {
            if (txt_bookTitle.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the book title", "Missing information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_bookTitle.Focus();
                return false;
            }
            if (txt_isbn.Text.Length != 10 && txt_isbn.Text.Length != 13)
            {
                MessageBox.Show("ISBN must be 10 or 13 digits", "Wrong ISBN",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_isbn.Focus();
                return false;
            }
            if (cb_author.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an author", "Missing information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cb_author.Focus();
                return false;
            }
            if (cb_category.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category", "Missing information",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cb_category.Focus();
                return false;
            }
            return true;
        }

        // checks with LINQ if ANOTHER book already has this ISBN
        private bool IsbnExists(string isbn, int ignoreBookID)
        {
            var result = from b in LibraryData.Books
                         where b.ISBN == isbn && b.BookID != ignoreBookID
                         select b;
            return result.Count() > 0;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            // when adding: no book to ignore (0). when editing: ignore the book itself
            int ignoreID = 0;
            if (editingBook != null)
                ignoreID = editingBook.BookID;

            if (IsbnExists(txt_isbn.Text, ignoreID))
            {
                MessageBox.Show("Another book already has this ISBN", "Wrong ISBN",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_isbn.Focus();
                return;
            }

            try
            {
                if (editingBook == null)
                {
                    // ===== ADD =====
                    Book book = new Book(LibraryData.NextBookID, txt_bookTitle.Text.Trim(), txt_isbn.Text,
                                         (Author)cb_author.SelectedItem, (Category)cb_category.SelectedItem,
                                         (int)nud_year.Value, (int)nud_quantity.Value);
                    LibraryData.Books.Add(book);
                    LibraryData.NextBookID++;
                    MessageBox.Show("Book added successfully", "Done",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // ===== EDIT: new Book with the SAME ID, put it in place of the old one =====
                    Book book = new Book(editingBook.BookID, txt_bookTitle.Text.Trim(), txt_isbn.Text,
                                         (Author)cb_author.SelectedItem, (Category)cb_category.SelectedItem,
                                         (int)nud_year.Value, (int)nud_quantity.Value);
                    int index = LibraryData.Books.IndexOf(editingBook);
                    LibraryData.Books[index] = book;
                    MessageBox.Show("Book updated successfully", "Done",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;    // closes the form and tells frm_books it was saved
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}