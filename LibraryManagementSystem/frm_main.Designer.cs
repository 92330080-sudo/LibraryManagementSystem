namespace LibraryManagementSystem
{
    partial class frm_main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mnu_main = new MenuStrip();
            mnu_books = new ToolStripMenuItem();
            mnu_manageBooks = new ToolStripMenuItem();
            mnu_reports = new ToolStripMenuItem();
            mnu_statistics = new ToolStripMenuItem();
            mnu_account = new ToolStripMenuItem();
            mnu_logout = new ToolStripMenuItem();
            mnu_exit = new ToolStripMenuItem();
            ss_main = new StatusStrip();
            lbl_status = new ToolStripStatusLabel();
            mnu_main.SuspendLayout();
            ss_main.SuspendLayout();
            SuspendLayout();
            // 
            // mnu_main
            // 
            mnu_main.ImageScalingSize = new Size(20, 20);
            mnu_main.Items.AddRange(new ToolStripItem[] { mnu_books, mnu_reports, mnu_account });
            mnu_main.Location = new Point(0, 0);
            mnu_main.Name = "mnu_main";
            mnu_main.Size = new Size(1000, 28);
            mnu_main.TabIndex = 0;
            mnu_main.Text = "menuStrip1";
            // 
            // mnu_books
            // 
            mnu_books.DropDownItems.AddRange(new ToolStripItem[] { mnu_manageBooks });
            mnu_books.Name = "mnu_books";
            mnu_books.Size = new Size(59, 24);
            mnu_books.Text = "Books";
            // 
            // mnu_manageBooks
            // 
            mnu_manageBooks.Name = "mnu_manageBooks";
            mnu_manageBooks.Size = new Size(200, 26);
            mnu_manageBooks.Text = "Manage Books";
            mnu_manageBooks.Click += mnu_manageBooks_Click;
            // 
            // mnu_reports
            // 
            mnu_reports.DropDownItems.AddRange(new ToolStripItem[] { mnu_statistics });
            mnu_reports.Name = "mnu_reports";
            mnu_reports.Size = new Size(74, 24);
            mnu_reports.Text = "Reports";
            // 
            // mnu_statistics
            // 
            mnu_statistics.Name = "mnu_statistics";
            mnu_statistics.Size = new Size(200, 26);
            mnu_statistics.Text = "Statistics";
            mnu_statistics.Click += mnu_statistics_Click;
            // 
            // mnu_account
            // 
            mnu_account.DropDownItems.AddRange(new ToolStripItem[] { mnu_logout, mnu_exit });
            mnu_account.Name = "mnu_account";
            mnu_account.Size = new Size(74, 24);
            mnu_account.Text = "Account";
            // 
            // mnu_logout
            // 
            mnu_logout.Name = "mnu_logout";
            mnu_logout.Size = new Size(200, 26);
            mnu_logout.Text = "Logout";
            mnu_logout.Click += mnu_logout_Click;
            // 
            // mnu_exit
            // 
            mnu_exit.Name = "mnu_exit";
            mnu_exit.Size = new Size(200, 26);
            mnu_exit.Text = "Exit";
            mnu_exit.Click += mnu_exit_Click;
            // 
            // ss_main
            // 
            ss_main.ImageScalingSize = new Size(20, 20);
            ss_main.Items.AddRange(new ToolStripItem[] { lbl_status });
            ss_main.Location = new Point(0, 624);
            ss_main.Name = "ss_main";
            ss_main.Size = new Size(1000, 26);
            ss_main.TabIndex = 1;
            ss_main.Text = "statusStrip1";
            // 
            // lbl_status
            // 
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(49, 20);
            lbl_status.Text = "Ready";
            // 
            // frm_main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            Controls.Add(ss_main);
            Controls.Add(mnu_main);
            IsMdiContainer = true;
            MainMenuStrip = mnu_main;
            Name = "frm_main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            Load += frm_main_Load;
            mnu_main.ResumeLayout(false);
            mnu_main.PerformLayout();
            ss_main.ResumeLayout(false);
            ss_main.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnu_main;
        private ToolStripMenuItem mnu_books;
        private ToolStripMenuItem mnu_manageBooks;
        private ToolStripMenuItem mnu_reports;
        private ToolStripMenuItem mnu_statistics;
        private ToolStripMenuItem mnu_account;
        private ToolStripMenuItem mnu_logout;
        private ToolStripMenuItem mnu_exit;
        private StatusStrip ss_main;
        private ToolStripStatusLabel lbl_status;
    }
}