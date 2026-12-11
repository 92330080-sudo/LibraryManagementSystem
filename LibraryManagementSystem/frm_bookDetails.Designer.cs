namespace LibraryManagementSystem
{
    partial class frm_bookDetails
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
            lbl_header = new Label();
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
            btn_save = new Button();
            btn_cancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nud_year).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_quantity).BeginInit();
            SuspendLayout();
            // 
            // lbl_header
            // 
            lbl_header.AutoSize = true;
            lbl_header.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lbl_header.Location = new Point(30, 20);
            lbl_header.Name = "lbl_header";
            lbl_header.Size = new Size(140, 28);
            lbl_header.TabIndex = 20;
            lbl_header.Text = "Add New Book";
            // 
            // lbl_bookTitle
            // 
            lbl_bookTitle.AutoSize = true;
            lbl_bookTitle.Location = new Point(30, 73);
            lbl_bookTitle.Name = "lbl_bookTitle";
            lbl_bookTitle.Size = new Size(38, 20);
            lbl_bookTitle.TabIndex = 21;
            lbl_bookTitle.Text = "Title";
            // 
            // txt_bookTitle
            // 
            txt_bookTitle.Location = new Point(150, 70);
            txt_bookTitle.Name = "txt_bookTitle";
            txt_bookTitle.Size = new Size(300, 27);
            txt_bookTitle.TabIndex = 0;
            // 
            // lbl_isbn
            // 
            lbl_isbn.AutoSize = true;
            lbl_isbn.Location = new Point(30, 118);
            lbl_isbn.Name = "lbl_isbn";
            lbl_isbn.Size = new Size(40, 20);
            lbl_isbn.TabIndex = 22;
            lbl_isbn.Text = "ISBN";
            // 
            // txt_isbn
            // 
            txt_isbn.Location = new Point(150, 115);
            txt_isbn.MaxLength = 13;
            txt_isbn.Name = "txt_isbn";
            txt_isbn.Size = new Size(300, 27);
            txt_isbn.TabIndex = 1;
            txt_isbn.KeyPress += txt_isbn_KeyPress;
            // 
            // lbl_author
            // 
            lbl_author.AutoSize = true;
            lbl_author.Location = new Point(30, 163);
            lbl_author.Name = "lbl_author";
            lbl_author.Size = new Size(54, 20);
            lbl_author.TabIndex = 23;
            lbl_author.Text = "Author";
            // 
            // cb_author
            // 
            cb_author.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_author.Location = new Point(150, 160);
            cb_author.Name = "cb_author";
            cb_author.Size = new Size(300, 28);
            cb_author.TabIndex = 2;
            // 
            // lbl_category
            // 
            lbl_category.AutoSize = true;
            lbl_category.Location = new Point(30, 208);
            lbl_category.Name = "lbl_category";
            lbl_category.Size = new Size(69, 20);
            lbl_category.TabIndex = 24;
            lbl_category.Text = "Category";
            // 
            // cb_category
            // 
            cb_category.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_category.Location = new Point(150, 205);
            cb_category.Name = "cb_category";
            cb_category.Size = new Size(300, 28);
            cb_category.TabIndex = 3;
            // 
            // lbl_year
            // 
            lbl_year.AutoSize = true;
            lbl_year.Location = new Point(30, 253);
            lbl_year.Name = "lbl_year";
            lbl_year.Size = new Size(90, 20);
            lbl_year.TabIndex = 25;
            lbl_year.Text = "Publish Year";
            // 
            // nud_year
            // 
            nud_year.Location = new Point(150, 250);
            nud_year.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nud_year.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            nud_year.Name = "nud_year";
            nud_year.Size = new Size(150, 27);
            nud_year.TabIndex = 4;
            nud_year.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // lbl_quantity
            // 
            lbl_quantity.AutoSize = true;
            lbl_quantity.Location = new Point(30, 298);
            lbl_quantity.Name = "lbl_quantity";
            lbl_quantity.Size = new Size(65, 20);
            lbl_quantity.TabIndex = 26;
            lbl_quantity.Text = "Quantity";
            // 
            // nud_quantity
            // 
            nud_quantity.Location = new Point(150, 295);
            nud_quantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nud_quantity.Name = "nud_quantity";
            nud_quantity.Size = new Size(150, 27);
            nud_quantity.TabIndex = 5;
            nud_quantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btn_save
            // 
            btn_save.Location = new Point(230, 350);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(105, 40);
            btn_save.TabIndex = 6;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.DialogResult = DialogResult.Cancel;
            btn_cancel.Location = new Point(345, 350);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(105, 40);
            btn_cancel.TabIndex = 7;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = true;
            // 
            // frm_bookDetails
            // 
            AcceptButton = btn_save;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btn_cancel;
            ClientSize = new Size(490, 415);
            Controls.Add(lbl_header);
            Controls.Add(lbl_bookTitle);
            Controls.Add(txt_bookTitle);
            Controls.Add(lbl_isbn);
            Controls.Add(txt_isbn);
            Controls.Add(lbl_author);
            Controls.Add(cb_author);
            Controls.Add(lbl_category);
            Controls.Add(cb_category);
            Controls.Add(lbl_year);
            Controls.Add(nud_year);
            Controls.Add(lbl_quantity);
            Controls.Add(nud_quantity);
            Controls.Add(btn_save);
            Controls.Add(btn_cancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frm_bookDetails";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Book";
            Load += frm_bookDetails_Load;
            ((System.ComponentModel.ISupportInitialize)nud_year).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_quantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_header;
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
        private Button btn_save;
        private Button btn_cancel;
    }
}