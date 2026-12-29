namespace LibraryManagementSystem
{
    partial class frm_reports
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
            lbl_summary = new Label();
            tc_reports = new TabControl();
            tp_category = new TabPage();
            dgv_category = new DataGridView();
            tp_author = new TabPage();
            dgv_author = new DataGridView();
            tp_lowStock = new TabPage();
            dgv_lowStock = new DataGridView();
            tp_log = new TabPage();
            dgv_log = new DataGridView();
            btn_refresh = new Button();
            tc_reports.SuspendLayout();
            tp_category.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_category).BeginInit();
            tp_author.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_author).BeginInit();
            tp_lowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_lowStock).BeginInit();
            tp_log.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_log).BeginInit();
            SuspendLayout();
            // 
            // lbl_summary
            // 
            lbl_summary.AutoSize = true;
            lbl_summary.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl_summary.Location = new Point(15, 15);
            lbl_summary.Name = "lbl_summary";
            lbl_summary.Size = new Size(80, 23);
            lbl_summary.TabIndex = 0;
            lbl_summary.Text = "Summary";
            // 
            // tc_reports
            // 
            tc_reports.Controls.Add(tp_category);
            tc_reports.Controls.Add(tp_author);
            tc_reports.Controls.Add(tp_lowStock);
            tc_reports.Controls.Add(tp_log);
            tc_reports.Location = new Point(15, 50);
            tc_reports.Name = "tc_reports";
            tc_reports.SelectedIndex = 0;
            tc_reports.Size = new Size(940, 425);
            tc_reports.TabIndex = 1;
            // 
            // tp_category
            // 
            tp_category.Controls.Add(dgv_category);
            tp_category.Location = new Point(4, 29);
            tp_category.Name = "tp_category";
            tp_category.Padding = new Padding(3);
            tp_category.Size = new Size(932, 392);
            tp_category.TabIndex = 0;
            tp_category.Text = "Books per Category";
            tp_category.UseVisualStyleBackColor = true;
            // 
            // dgv_category
            // 
            dgv_category.AllowUserToAddRows = false;
            dgv_category.AllowUserToDeleteRows = false;
            dgv_category.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_category.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_category.Dock = DockStyle.Fill;
            dgv_category.Name = "dgv_category";
            dgv_category.ReadOnly = true;
            dgv_category.RowHeadersVisible = false;
            dgv_category.TabIndex = 0;
            // 
            // tp_author
            // 
            tp_author.Controls.Add(dgv_author);
            tp_author.Location = new Point(4, 29);
            tp_author.Name = "tp_author";
            tp_author.Padding = new Padding(3);
            tp_author.Size = new Size(932, 392);
            tp_author.TabIndex = 1;
            tp_author.Text = "Books per Author";
            tp_author.UseVisualStyleBackColor = true;
            // 
            // dgv_author
            // 
            dgv_author.AllowUserToAddRows = false;
            dgv_author.AllowUserToDeleteRows = false;
            dgv_author.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_author.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_author.Dock = DockStyle.Fill;
            dgv_author.Name = "dgv_author";
            dgv_author.ReadOnly = true;
            dgv_author.RowHeadersVisible = false;
            dgv_author.TabIndex = 0;
            // 
            // tp_lowStock
            // 
            tp_lowStock.Controls.Add(dgv_lowStock);
            tp_lowStock.Location = new Point(4, 29);
            tp_lowStock.Name = "tp_lowStock";
            tp_lowStock.Padding = new Padding(3);
            tp_lowStock.Size = new Size(932, 392);
            tp_lowStock.TabIndex = 2;
            tp_lowStock.Text = "Low Stock (2 or less)";
            tp_lowStock.UseVisualStyleBackColor = true;
            // 
            // dgv_lowStock
            // 
            dgv_lowStock.AllowUserToAddRows = false;
            dgv_lowStock.AllowUserToDeleteRows = false;
            dgv_lowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_lowStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_lowStock.Dock = DockStyle.Fill;
            dgv_lowStock.Name = "dgv_lowStock";
            dgv_lowStock.ReadOnly = true;
            dgv_lowStock.RowHeadersVisible = false;
            dgv_lowStock.TabIndex = 0;
            // 
            // tp_log
            // 
            tp_log.Controls.Add(dgv_log);
            tp_log.Location = new Point(4, 29);
            tp_log.Name = "tp_log";
            tp_log.Padding = new Padding(3);
            tp_log.Size = new Size(932, 392);
            tp_log.TabIndex = 3;
            tp_log.Text = "Activity Log";
            tp_log.UseVisualStyleBackColor = true;
            // 
            // dgv_log
            // 
            dgv_log.AllowUserToAddRows = false;
            dgv_log.AllowUserToDeleteRows = false;
            dgv_log.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_log.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_log.Dock = DockStyle.Fill;
            dgv_log.Name = "dgv_log";
            dgv_log.ReadOnly = true;
            dgv_log.RowHeadersVisible = false;
            dgv_log.TabIndex = 0;
            // 
            // btn_refresh
            // 
            btn_refresh.Location = new Point(825, 485);
            btn_refresh.Name = "btn_refresh";
            btn_refresh.Size = new Size(130, 40);
            btn_refresh.TabIndex = 2;
            btn_refresh.Text = "Refresh";
            btn_refresh.UseVisualStyleBackColor = true;
            btn_refresh.Click += btn_refresh_Click;
            // 
            // frm_reports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 540);
            Controls.Add(lbl_summary);
            Controls.Add(tc_reports);
            Controls.Add(btn_refresh);
            Name = "frm_reports";
            Text = "Statistical Reports";
            Load += frm_reports_Load;
            tc_reports.ResumeLayout(false);
            tp_category.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_category).EndInit();
            tp_author.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_author).EndInit();
            tp_lowStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_lowStock).EndInit();
            tp_log.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_log).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_summary;
        private TabControl tc_reports;
        private TabPage tp_category;
        private DataGridView dgv_category;
        private TabPage tp_author;
        private DataGridView dgv_author;
        private TabPage tp_lowStock;
        private DataGridView dgv_lowStock;
        private TabPage tp_log;
        private DataGridView dgv_log;
        private Button btn_refresh;
    }
}