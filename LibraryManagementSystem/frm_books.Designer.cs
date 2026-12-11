namespace LibraryManagementSystem
{
    partial class frm_books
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
            gb_search = new GroupBox();
            lbl_searchBy = new Label();
            cb_searchBy = new ComboBox();
            txt_search = new TextBox();
            btn_clearSearch = new Button();
            dgv_books = new DataGridView();
            col_title = new DataGridViewTextBoxColumn();
            col_author = new DataGridViewTextBoxColumn();
            col_category = new DataGridViewTextBoxColumn();
            col_year = new DataGridViewTextBoxColumn();
            col_isbn = new DataGridViewTextBoxColumn();
            col_quantity = new DataGridViewTextBoxColumn();
            lbl_count = new Label();
            btn_add = new Button();
            btn_edit = new Button();
            btn_delete = new Button();
            gb_search.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_books).BeginInit();
            SuspendLayout();
            // 
            // gb_search
            // 
            gb_search.Controls.Add(lbl_searchBy);
            gb_search.Controls.Add(cb_searchBy);
            gb_search.Controls.Add(txt_search);
            gb_search.Controls.Add(btn_clearSearch);
            gb_search.Location = new Point(15, 10);
            gb_search.Name = "gb_search";
            gb_search.Size = new Size(940, 75);
            gb_search.TabIndex = 0;
            gb_search.TabStop = false;
            gb_search.Text = "Search (results appear while you type)";
            // 
            // lbl_searchBy
            // 
            lbl_searchBy.AutoSize = true;
            lbl_searchBy.Location = new Point(15, 35);
            lbl_searchBy.Name = "lbl_searchBy";
            lbl_searchBy.Size = new Size(75, 20);
            lbl_searchBy.TabIndex = 0;
            lbl_searchBy.Text = "Search by:";
            // 
            // cb_searchBy
            // 
            cb_searchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_searchBy.Location = new Point(100, 32);
            cb_searchBy.Name = "cb_searchBy";
            cb_searchBy.Size = new Size(150, 28);
            cb_searchBy.TabIndex = 1;
            cb_searchBy.SelectedIndexChanged += cb_searchBy_SelectedIndexChanged;
            // 
            // txt_search
            // 
            txt_search.Location = new Point(265, 32);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(400, 27);
            txt_search.TabIndex = 2;
            txt_search.TextChanged += txt_search_TextChanged;
            // 
            // btn_clearSearch
            // 
            btn_clearSearch.Location = new Point(680, 28);
            btn_clearSearch.Name = "btn_clearSearch";
            btn_clearSearch.Size = new Size(130, 35);
            btn_clearSearch.TabIndex = 3;
            btn_clearSearch.Text = "Clear Search";
            btn_clearSearch.UseVisualStyleBackColor = true;
            btn_clearSearch.Click += btn_clearSearch_Click;
            // 
            // dgv_books
            // 
            dgv_books.AllowUserToAddRows = false;
            dgv_books.AllowUserToDeleteRows = false;
            dgv_books.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_books.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_books.Columns.AddRange(new DataGridViewColumn[] { col_title, col_author, col_category, col_year, col_isbn, col_quantity });
            dgv_books.Location = new Point(15, 95);
            dgv_books.MultiSelect = false;
            dgv_books.Name = "dgv_books";
            dgv_books.ReadOnly = true;
            dgv_books.RowHeadersVisible = false;
            dgv_books.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_books.Size = new Size(940, 380);
            dgv_books.TabIndex = 1;
            dgv_books.CellDoubleClick += dgv_books_CellDoubleClick;
            dgv_books.SelectionChanged += dgv_books_SelectionChanged;
            // 
            // col_title
            // 
            col_title.FillWeight = 200F;
            col_title.HeaderText = "Title";
            col_title.Name = "col_title";
            col_title.ReadOnly = true;
            // 
            // col_author
            // 
            col_author.FillWeight = 150F;
            col_author.HeaderText = "Author";
            col_author.Name = "col_author";
            col_author.ReadOnly = true;
            // 
            // col_category
            // 
            col_category.FillWeight = 120F;
            col_category.HeaderText = "Category";
            col_category.Name = "col_category";
            col_category.ReadOnly = true;
            // 
            // col_year
            // 
            col_year.FillWeight = 70F;
            col_year.HeaderText = "Year";
            col_year.Name = "col_year";
            col_year.ReadOnly = true;
            // 
            // col_isbn
            // 
            col_isbn.FillWeight = 120F;
            col_isbn.HeaderText = "ISBN";
            col_isbn.Name = "col_isbn";
            col_isbn.ReadOnly = true;
            // 
            // col_quantity
            // 
            col_quantity.FillWeight = 70F;
            col_quantity.HeaderText = "Quantity";
            col_quantity.Name = "col_quantity";
            col_quantity.ReadOnly = true;
            // 
            // lbl_count
            // 
            lbl_count.AutoSize = true;
            lbl_count.Location = new Point(15, 495);
            lbl_count.Name = "lbl_count";
            lbl_count.Size = new Size(64, 20);
            lbl_count.TabIndex = 2;
            lbl_count.Text = "Books: 0";
            // 
            // btn_add
            // 
            btn_add.Location = new Point(535, 485);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(140, 40);
            btn_add.TabIndex = 3;
            btn_add.Text = "Add New Book";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_edit
            // 
            btn_edit.Enabled = false;
            btn_edit.Location = new Point(685, 485);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(130, 40);
            btn_edit.TabIndex = 4;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_delete
            // 
            btn_delete.Enabled = false;
            btn_delete.Location = new Point(825, 485);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(130, 40);
            btn_delete.TabIndex = 5;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // frm_books
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(970, 540);
            Controls.Add(gb_search);
            Controls.Add(dgv_books);
            Controls.Add(lbl_count);
            Controls.Add(btn_add);
            Controls.Add(btn_edit);
            Controls.Add(btn_delete);
            Name = "frm_books";
            Text = "Books";
            Load += frm_books_Load;
            gb_search.ResumeLayout(false);
            gb_search.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_books).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gb_search;
        private Label lbl_searchBy;
        private ComboBox cb_searchBy;
        private TextBox txt_search;
        private Button btn_clearSearch;
        private DataGridView dgv_books;
        private DataGridViewTextBoxColumn col_title;
        private DataGridViewTextBoxColumn col_author;
        private DataGridViewTextBoxColumn col_category;
        private DataGridViewTextBoxColumn col_year;
        private DataGridViewTextBoxColumn col_isbn;
        private DataGridViewTextBoxColumn col_quantity;
        private Label lbl_count;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_delete;
    }
}