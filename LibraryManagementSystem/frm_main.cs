namespace LibraryManagementSystem
{
    public partial class frm_main : Form
    {
        User currentUser;

        public frm_main(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void frm_main_Load(object sender, EventArgs e)
        {
            lbl_welcome.Text = "Welcome, " + currentUser.FullName;
            ShowSummary();
        }

        private void ShowSummary()
        {
            var copies = from b in LibraryData.Books
                         select b.Quantity;

            lbl_totalBooks.Text = "Books: " + LibraryData.Books.Count;
            lbl_totalCopies.Text = "Copies: " + copies.Sum();
            lbl_totalAuthors.Text = "Authors: " + LibraryData.Authors.Count;
            lbl_totalCategories.Text = "Categories: " + LibraryData.Categories.Count;
        }

        private void btn_manageBooks_Click(object sender, EventArgs e)
        {
            frm_books books = new frm_books();
            books.ShowDialog();
            ShowSummary();      // the numbers may change after adding / deleting books
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            this.Close();       // goes back to the login form
        }
    }
}