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
            lbl_welcome = new Label();
            gb_summary = new GroupBox();
            lbl_totalBooks = new Label();
            lbl_totalCopies = new Label();
            lbl_totalAuthors = new Label();
            lbl_totalCategories = new Label();
            btn_manageBooks = new Button();
            btn_logout = new Button();
            gb_summary.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_welcome
            // 
            lbl_welcome.AutoSize = true;
            lbl_welcome.Location = new Point(30, 20);
            lbl_welcome.Name = "lbl_welcome";
            lbl_welcome.Size = new Size(70, 20);
            lbl_welcome.TabIndex = 0;
            lbl_welcome.Text = "Welcome";
            // 
            // gb_summary
            // 
            gb_summary.Controls.Add(lbl_totalBooks);
            gb_summary.Controls.Add(lbl_totalCopies);
            gb_summary.Controls.Add(lbl_totalAuthors);
            gb_summary.Controls.Add(lbl_totalCategories);
            gb_summary.Location = new Point(30, 60);
            gb_summary.Name = "gb_summary";
            gb_summary.Size = new Size(440, 110);
            gb_summary.TabIndex = 1;
            gb_summary.TabStop = false;
            gb_summary.Text = "Library Summary";
            // 
            // lbl_totalBooks
            // 
            lbl_totalBooks.AutoSize = true;
            lbl_totalBooks.Location = new Point(20, 35);
            lbl_totalBooks.Name = "lbl_totalBooks";
            lbl_totalBooks.Size = new Size(64, 20);
            lbl_totalBooks.TabIndex = 0;
            lbl_totalBooks.Text = "Books: 0";
            // 
            // lbl_totalCopies
            // 
            lbl_totalCopies.AutoSize = true;
            lbl_totalCopies.Location = new Point(20, 70);
            lbl_totalCopies.Name = "lbl_totalCopies";
            lbl_totalCopies.Size = new Size(68, 20);
            lbl_totalCopies.TabIndex = 1;
            lbl_totalCopies.Text = "Copies: 0";
            // 
            // lbl_totalAuthors
            // 
            lbl_totalAuthors.AutoSize = true;
            lbl_totalAuthors.Location = new Point(230, 35);
            lbl_totalAuthors.Name = "lbl_totalAuthors";
            lbl_totalAuthors.Size = new Size(74, 20);
            lbl_totalAuthors.TabIndex = 2;
            lbl_totalAuthors.Text = "Authors: 0";
            // 
            // lbl_totalCategories
            // 
            lbl_totalCategories.AutoSize = true;
            lbl_totalCategories.Location = new Point(230, 70);
            lbl_totalCategories.Name = "lbl_totalCategories";
            lbl_totalCategories.Size = new Size(95, 20);
            lbl_totalCategories.TabIndex = 3;
            lbl_totalCategories.Text = "Categories: 0";
            // 
            // btn_manageBooks
            // 
            btn_manageBooks.Location = new Point(30, 195);
            btn_manageBooks.Name = "btn_manageBooks";
            btn_manageBooks.Size = new Size(210, 48);
            btn_manageBooks.TabIndex = 2;
            btn_manageBooks.Text = "Manage Books";
            btn_manageBooks.UseVisualStyleBackColor = true;
            btn_manageBooks.Click += btn_manageBooks_Click;
            // 
            // btn_logout
            // 
            btn_logout.Location = new Point(260, 195);
            btn_logout.Name = "btn_logout";
            btn_logout.Size = new Size(210, 48);
            btn_logout.TabIndex = 3;
            btn_logout.Text = "Logout";
            btn_logout.UseVisualStyleBackColor = true;
            btn_logout.Click += btn_logout_Click;
            // 
            // frm_main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 270);
            Controls.Add(lbl_welcome);
            Controls.Add(gb_summary);
            Controls.Add(btn_manageBooks);
            Controls.Add(btn_logout);
            Name = "frm_main";
            Text = "Library Management System";
            Load += frm_main_Load;
            gb_summary.ResumeLayout(false);
            gb_summary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_welcome;
        private GroupBox gb_summary;
        private Label lbl_totalBooks;
        private Label lbl_totalCopies;
        private Label lbl_totalAuthors;
        private Label lbl_totalCategories;
        private Button btn_manageBooks;
        private Button btn_logout;
    }
}