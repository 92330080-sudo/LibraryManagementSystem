namespace LibraryManagementSystem
{
    public partial class frm_login : Form
    {
        public frm_login()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text.Trim();
            string password = txt_password.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password", "Login",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ADO.NET: check the username and password in the Users table
            User? user;
            try
            {
                user = AdoHelper.CheckLogin(username, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot connect to the database:" + Environment.NewLine + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user == null)
            {
                MessageBox.Show("Wrong username or password", "Login",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_password.Text = "";
                txt_password.Focus();
                return;
            }

            txt_password.Text = "";
            Session.CurrentUser = user;     // remember who is logged in (used in the ActivityLog)

            // open the main form
            this.Hide();
            frm_main main = new frm_main(user);
            main.ShowDialog();              // waits here until the main form is closed (Logout)
            Session.CurrentUser = null;     // logged out
            this.Show();
            txt_username.Focus();
        }

        private void chk_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            txt_password.UseSystemPasswordChar = !chk_showPassword.Checked;
        }
    }
}