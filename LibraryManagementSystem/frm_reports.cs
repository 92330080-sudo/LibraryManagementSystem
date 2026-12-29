namespace LibraryManagementSystem
{
    // Statistical reports: all the data comes from the database with ADO.NET
    public partial class frm_reports : Form
    {
        public frm_reports()
        {
            InitializeComponent();
        }

        private void frm_reports_Load(object sender, EventArgs e)
        {
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                // one number each (ExecuteScalar: COUNT / SUM)
                lbl_summary.Text = "Books: " + AdoHelper.CountBooks()
                                 + "     |     Copies: " + AdoHelper.CountCopies()
                                 + "     |     Authors: " + AdoHelper.CountAuthors()
                                 + "     |     Categories: " + AdoHelper.CountCategories();

                // tables (SqlDataAdapter fills a DataTable, the DataGridView shows it)
                dgv_category.DataSource = AdoHelper.BooksPerCategory();
                dgv_author.DataSource = AdoHelper.BooksPerAuthor();
                dgv_lowStock.DataSource = AdoHelper.LowStockBooks();
                dgv_log.DataSource = AdoHelper.ActivityLogTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot load the reports from the database:" + Environment.NewLine + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_refresh_Click(object sender, EventArgs e)
        {
            LoadReports();
        }
    }
}