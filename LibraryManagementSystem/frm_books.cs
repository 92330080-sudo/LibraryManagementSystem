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

        // ===== Empty for now - will be filled in the next steps =====
        private void txt_isbn_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
        }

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