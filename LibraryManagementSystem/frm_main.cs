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
            this.Text = "Library Management System - " + currentUser.FullName;
            ShowSummary();
            OpenBooksForm();        // open the books form directly after login
        }

        // public: so frm_books can call it after adding / editing / deleting
        // The numbers come from the database with ADO.NET (COUNT and SUM)
        public void ShowSummary()
        {
            try
            {
                lbl_status.Text = "Logged in as: " + currentUser.FullName
                                + "     |     Books: " + AdoHelper.CountBooks()
                                + "     |     Copies: " + AdoHelper.CountCopies()
                                + "     |     Authors: " + AdoHelper.CountAuthors()
                                + "     |     Categories: " + AdoHelper.CountCategories();
            }
            catch
            {
                lbl_status.Text = "Logged in as: " + currentUser.FullName
                                + "     |     Cannot read the summary from the database";
            }
        }

        private void OpenBooksForm()
        {
            // if the books form is already open, just bring it to the front
            foreach (Form child in this.MdiChildren)
            {
                if (child is frm_books)
                {
                    child.Activate();
                    return;
                }
            }

            frm_books books = new frm_books();
            books.MdiParent = this;                         // open it INSIDE the main form
            books.WindowState = FormWindowState.Maximized;
            books.Show();
        }

        private void mnu_manageBooks_Click(object sender, EventArgs e)
        {
            OpenBooksForm();
        }
        // ===== Reports: open the statistics form INSIDE the main form =====
        private void mnu_statistics_Click(object sender, EventArgs e)
        {
            // if the reports form is already open, refresh it and bring it to the front
            foreach (Form child in this.MdiChildren)
            {
                if (child is frm_reports)
                {
                    child.Close();      // close the old one, so the new one shows fresh data
                    break;
                }
            }

            frm_reports reports = new frm_reports();
            reports.MdiParent = this;
            reports.WindowState = FormWindowState.Maximized;
            reports.Show();
        }

        private void mnu_logout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to logout?", "Logout",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                this.Close();       // goes back to the login form
            }
        }

        private void mnu_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();     // closes the whole program
        }
    }
}