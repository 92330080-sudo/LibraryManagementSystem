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
            tc_books = new TabControl();
            tp_list = new TabPage();
            gb_search = new GroupBox();
            lbl_searchBy = new Label();
            cb_searchBy = new ComboBox();
            txt_search = new TextBox();
            btn_search = new Button();
            btn_showAll = new Button();
            lb_books = new ListBox();
            lbl_count = new Label();
            btn_edit = new Button();
            btn_delete = new Button();
            tp_manage = new TabPage();
            lbl_bookTitle = new Label();
            txt_bookTitle = new TextBox();
            lbl_isbn = new Label();
            txt_isbn = new TextBox();
            lbl_author = new Label();
            cb_author = new ComboBox();
            lbl_category = new Label();
            cb_category = new ComboBox();
            lbl_year = new Label();
            nud_year = new NumericUpDown();
            lbl_quantity = new Label();
            nud_quantity = new NumericUpDown();
            btn_add = new Button();
            btn_update = new Button();
            btn_clear = new Button();
            tc_books.SuspendLayout();
            tp_list.SuspendLayout();
            gb_search.SuspendLayout();
            tp_manage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_year).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_quantity).BeginInit();
            SuspendLayout();
            // 
            // tc_books
            // 
            tc_books.Controls.Add(tp_list);
            tc_books.Controls.Add(tp_manage);
            tc_books.Location = new Point(12, 12);
            tc_books.Name = "tc_books";
            tc_books.SelectedIndex = 0;
            tc_books.Size = new Size(876, 536);
            tc_books.TabIndex = 0;
            // 
            // tp_list
            // 
            tp_list.Controls.Add(gb_search);
            tp_list.Controls.Add(lb_books);
            tp_list.Controls.Add(lbl_count);
            tp_list.Controls.Add(btn_edit);
            tp_list.Controls.Add(btn_delete);
            tp_list.Location = new Point(4, 29);
            tp_list.Name = "tp_list";
            tp_list.Padding = new Padding(3);
            tp_list.Size = new Size(868, 503);
            tp_list.TabIndex = 0;
            tp_list.Text = "Books";
            tp_list.UseVisualStyleBackColor = true;
            // 
            // gb_search
            // 
            gb_search.Controls.Add(lbl_searchBy);
            gb_search.Controls.Add(cb_searchBy);
            gb_search.Controls.Add(txt_search);
            gb_search.Controls.Add(btn_search);
            gb_search.Controls.Add(btn_showAll);
            gb_search.Location = new Point(15, 10);
            gb_search.Name = "gb_search";
            gb_search.Size = new Size(840, 75);
            gb_search.TabIndex = 0;
            gb_search.TabStop = false;
            gb_search.Text = "Search";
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
            // 
            // txt_search
            // 
            txt_search.Location = new Point(265, 32);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(300, 27);
            txt_search.TabIndex = 2;
            // 
            // btn_search
            // 
            btn_search.Location = new Point(580, 28);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(110, 35);
            btn_search.TabIndex = 3;
            btn_search.Text = "Search";
            btn_search.UseVisualStyleBackColor = true;
            btn_search.Click += btn_search_Click;
            // 
            // btn_showAll
            // 
            btn_showAll.Location = new Point(705, 28);
            btn_showAll.Name = "btn_showAll";
            btn_showAll.Size = new Size(110, 35);
            btn_showAll.TabIndex = 4;
            btn_showAll.Text = "Show All";
            btn_showAll.UseVisualStyleBackColor = true;
            btn_showAll.Click += btn_showAll_Click;
            // 
            // lb_books
            // 
            lb_books.FormattingEnabled = true;
            lb_books.Location = new Point(15, 95);
            lb_books.Name = "lb_books";
            lb_books.Size = new Size(840, 324);
            lb_books.TabIndex = 1;
            // 
            // lbl_count
            // 
            lbl_count.AutoSize = true;
            lbl_count.Location = new Point(15, 440);
            lbl_count.Name = "lbl_count";
            lbl_count.Size = new Size(64, 20);
            lbl_count.TabIndex = 2;
            lbl_count.Text = "Books: 0";
            // 
            // btn_edit
            // 
            btn_edit.Location = new Point(575, 430);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(135, 40);
            btn_edit.TabIndex = 3;
            btn_edit.Text = "Edit Selected";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(720, 430);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(135, 40);
            btn_delete.TabIndex = 4;
            btn_delete.Text = "Delete Selected";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // tp_manage
            // 
            tp_manage.Controls.Add(lbl_bookTitle);
            tp_manage.Controls.Add(txt_bookTitle);
            tp_manage.Controls.Add(lbl_isbn);
            tp_manage.Controls.Add(txt_isbn);
            tp_manage.Controls.Add(lbl_author);
            tp_manage.Controls.Add(cb_author);
            tp_manage.Controls.Add(lbl_category);
            tp_manage.Controls.Add(cb_category);
            tp_manage.Controls.Add(lbl_year);
            tp_manage.Controls.Add(nud_year);
            tp_manage.Controls.Add(lbl_quantity);
            tp_manage.Controls.Add(nud_quantity);
            tp_manage.Controls.Add(btn_add);
            tp_manage.Controls.Add(btn_update);
            tp_manage.Controls.Add(btn_clear);
            tp_manage.Location = new Point(4, 29);
            tp_manage.Name = "tp_manage";
            tp_manage.Padding = new Padding(3);
            tp_manage.Size = new Size(868, 503);
            tp_manage.TabIndex = 1;
            tp_manage.Text = "Add / Edit Book";
            tp_manage.UseVisualStyleBackColor = true;
            // 
            // lbl_bookTitle
            // 
            lbl_bookTitle.AutoSize = true;
            lbl_bookTitle.Location = new Point(30, 33);
            lbl_bookTitle.Name = "lbl_bookTitle";
            lbl_bookTitle.Size = new Size(38, 20);
            lbl_bookTitle.TabIndex = 0;
            lbl_bookTitle.Text = "Title";
            // 
            // txt_bookTitle
            // 
            txt_bookTitle.Location = new Point(150, 30);
            txt_bookTitle.Name = "txt_bookTitle";
            txt_bookTitle.Size = new Size(300, 27);
            txt_bookTitle.TabIndex = 1;
            // 
            // lbl_isbn
            // 
            lbl_isbn.AutoSize = true;
            lbl_isbn.Location = new Point(30, 78);
            lbl_isbn.Name = "lbl_isbn";
            lbl_isbn.Size = new Size(40, 20);
            lbl_isbn.TabIndex = 2;
            lbl_isbn.Text = "ISBN";
            // 
            // txt_isbn
            // 
            txt_isbn.Location = new Point(150, 75);
            txt_isbn.MaxLength = 13;
            txt_isbn.Name = "txt_isbn";
            txt_isbn.Size = new Size(300, 27);
            txt_isbn.TabIndex = 3;
            txt_isbn.KeyPress += txt_isbn_KeyPress;
            // 
            // lbl_author
            // 
            lbl_author.AutoSize = true;
            lbl_author.Location = new Point(30, 123);
            lbl_author.Name = "lbl_author";
            lbl_author.Size = new Size(54, 20);
            lbl_author.TabIndex = 4;
            lbl_author.Text = "Author";
            // 
            // cb_author
            // 
            cb_author.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_author.Location = new Point(150, 120);
            cb_author.Name = "cb_author";
            cb_author.Size = new Size(300, 28);
            cb_author.TabIndex = 5;
            // 
            // lbl_category
            // 
            lbl_category.AutoSize = true;
            lbl_category.Location = new Point(30, 168);
            lbl_category.Name = "lbl_category";
            lbl_category.Size = new Size(69, 20);
            lbl_category.TabIndex = 6;
            lbl_category.Text = "Category";
            // 
            // cb_category
            // 
            cb_category.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_category.Location = new Point(150, 165);
            cb_category.Name = "cb_category";
            cb_category.Size = new Size(300, 28);
            cb_category.TabIndex = 7;
            // 
            // lbl_year
            // 
            lbl_year.AutoSize = true;
            lbl_year.Location = new Point(30, 213);
            lbl_year.Name = "lbl_year";
            lbl_year.Size = new Size(90, 20);
            lbl_year.TabIndex = 8;
            lbl_year.Text = "Publish Year";
            // 
            // nud_year
            // 
            nud_year.Location = new Point(150, 210);
            nud_year.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nud_year.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            nud_year.Name = "nud_year";
            nud_year.Size = new Size(150, 27);
            nud_year.TabIndex = 9;
            nud_year.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // lbl_quantity
            // 
            lbl_quantity.AutoSize = true;
            lbl_quantity.Location = new Point(30, 258);
            lbl_quantity.Name = "lbl_quantity";
            lbl_quantity.Size = new Size(65, 20);
            lbl_quantity.TabIndex = 10;
            lbl_quantity.Text = "Quantity";
            // 
            // nud_quantity
            // 
            nud_quantity.Location = new Point(150, 255);
            nud_quantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nud_quantity.Name = "nud_quantity";
            nud_quantity.Size = new Size(150, 27);
            nud_quantity.TabIndex = 11;
            nud_quantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btn_add
            // 
            btn_add.Location = new Point(150, 310);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(105, 40);
            btn_add.TabIndex = 12;
            btn_add.Text = "Add Book";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_update
            // 
            btn_update.Enabled = false;
            btn_update.Location = new Point(265, 310);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(105, 40);
            btn_update.TabIndex = 13;
            btn_update.Text = "Update Book";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // btn_clear
            // 
            btn_clear.Location = new Point(380, 310);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(70, 40);
            btn_clear.TabIndex = 14;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            // 
            // frm_books
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(tc_books);
            Name = "frm_books";
            Text = "Manage Books";
            Load += frm_books_Load;
            tc_books.ResumeLayout(false);
            tp_list.ResumeLayout(false);
            tp_list.PerformLayout();
            gb_search.ResumeLayout(false);
            gb_search.PerformLayout();
            tp_manage.ResumeLayout(false);
            tp_manage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_year).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_quantity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tc_books;
        private TabPage tp_list;
        private GroupBox gb_search;
        private Label lbl_searchBy;
        private ComboBox cb_searchBy;
        private TextBox txt_search;
        private Button btn_search;
        private Button btn_showAll;
        private ListBox lb_books;
        private Label lbl_count;
        private Button btn_edit;
        private Button btn_delete;
        private TabPage tp_manage;
        private Label lbl_bookTitle;
        private TextBox txt_bookTitle;
        private Label lbl_isbn;
        private TextBox txt_isbn;
        private Label lbl_author;
        private ComboBox cb_author;
        private Label lbl_category;
        private ComboBox cb_category;
        private Label lbl_year;
        private NumericUpDown nud_year;
        private Label lbl_quantity;
        private NumericUpDown nud_quantity;
        private Button btn_add;
        private Button btn_update;
        private Button btn_clear;
    }
}