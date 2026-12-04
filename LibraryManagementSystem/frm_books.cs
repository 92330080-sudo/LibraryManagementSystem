namespace LibraryManagementSystem
{
    public partial class frm_books : Form
    {
        Book? selectedBook = null;

        public frm_books()
        {
            InitializeComponent();
        }

        // ===== Fill the lists when the form opens =====
        private void frm_books_Load(object sender, EventArgs e)
        {
            cb_searchBy.Items.Add("Title");
            cb_searchBy.Items.Add("Author");
            cb_searchBy.Items.Add("Category");
            cb_searchBy.Items.Add("ISBN");
            cb_searchBy.SelectedIndex = 0;

            nud_year.Maximum = DateTime.Now.Year;

            foreach (Author author in LibraryData.Authors)
            {
                cb_author.Items.Add(author);
            }
            foreach (Category category in LibraryData.Categories)
            {
                cb_category.Items.Add(category);
            }

            ShowBooks(LibraryData.Books);
        }

        private void ShowBooks(IEnumerable<Book> list)
        {
            lb_books.Items.Clear();
            foreach (var book in list)
            {
                lb_books.Items.Add(book);
            }
            lbl_count.Text = "Books: " + lb_books.Items.Count;
        }

        // ===== Search using LINQ =====
        private void btn_search_Click(object sender, EventArgs e)
        {
            string key = txt_search.Text.Trim().ToLower();
            if (key == "")
            {
                MessageBox.Show("Please enter a word to search for");
                txt_search.Focus();
                return;
            }

            IEnumerable<Book> result;
            if (cb_searchBy.Text == "Title")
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
            if (lb_books.Items.Count == 0)
            {
                MessageBox.Show("No books found");
            }
        }

        private void btn_showAll_Click(object sender, EventArgs e)
        {
            txt_search.Text = "";
            ShowBooks(LibraryData.Books);
        }

        // ===== Add a new book =====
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
                MessageBox.Show("Please enter the book title");
                txt_bookTitle.Focus();
                return false;
            }
            if (txt_isbn.Text.Length != 10 && txt_isbn.Text.Length != 13)
            {
                MessageBox.Show("ISBN must be 10 or 13 digits");
                txt_isbn.Focus();
                return false;
            }
            if (cb_author.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an author");
                return false;
            }
            if (cb_category.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a category");
                return false;
            }
            return true;
        }

        // checks with LINQ if another book already has this ISBN
        private bool IsbnExists(string isbn, int ignoreBookID)
        {
            var result = from b in LibraryData.Books
                         where b.ISBN == isbn && b.BookID != ignoreBookID
                         select b;
            return result.Count() > 0;
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            if (IsbnExists(txt_isbn.Text, 0))
            {
                MessageBox.Show("A book with this ISBN already exists");
                txt_isbn.Focus();
                return;
            }

            try
            {
                Book book = new Book(LibraryData.NextBookID, txt_bookTitle.Text.Trim(), txt_isbn.Text,
                                     (Author)cb_author.SelectedItem, (Category)cb_category.SelectedItem,
                                     (int)nud_year.Value, (int)nud_quantity.Value);
                LibraryData.Books.Add(book);
                LibraryData.NextBookID++;

                MessageBox.Show("Book added successfully");
                ClearFields();
                ShowBooks(LibraryData.Books);
                tc_books.SelectedTab = tp_list;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            txt_bookTitle.Text = "";
            txt_isbn.Text = "";
            cb_author.SelectedIndex = -1;
            cb_category.SelectedIndex = -1;
            nud_year.Value = 2020;
            nud_quantity.Value = 1;
            selectedBook = null;
            btn_add.Enabled = true;
            btn_update.Enabled = false;
            txt_bookTitle.Focus();
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // ===== Empty for now - will be filled in the next steps =====
        private void btn_edit_Click(object sender, EventArgs e)
        {
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
        }
    }
}