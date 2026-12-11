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

            // LINQ: find the user with this username and password
            var result = from u in LibraryData.Users
                         where u.Username == username && u.Password == password
                         select u;

            User? user = result.FirstOrDefault();
            if (user == null)
            {
                MessageBox.Show("Wrong username or password", "Login",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_password.Text = "";
                txt_password.Focus();
                return;
            }

            txt_password.Text = "";

            // open the main form
            this.Hide();
            frm_main main = new frm_main(user);
            main.ShowDialog();      // waits here until the main form is closed (Logout)
            this.Show();
            txt_username.Focus();
        }

        private void chk_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            txt_password.UseSystemPasswordChar = !chk_showPassword.Checked;
        }
    }
}