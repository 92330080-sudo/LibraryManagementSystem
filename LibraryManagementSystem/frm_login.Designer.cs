namespace LibraryManagementSystem
{
    partial class frm_login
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
            lbl_username = new Label();
            txt_username = new TextBox();
            lbl_password = new Label();
            txt_password = new TextBox();
            chk_showPassword = new CheckBox();
            btn_login = new Button();
            SuspendLayout();
            // 
            // lbl_username
            // 
            lbl_username.AutoSize = true;
            lbl_username.Location = new Point(30, 30);
            lbl_username.Name = "lbl_username";
            lbl_username.Size = new Size(75, 20);
            lbl_username.TabIndex = 4;
            lbl_username.Text = "Username";
            // 
            // txt_username
            // 
            txt_username.Location = new Point(130, 27);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(229, 27);
            txt_username.TabIndex = 0;
            // 
            // lbl_password
            // 
            lbl_password.AutoSize = true;
            lbl_password.Location = new Point(30, 80);
            lbl_password.Name = "lbl_password";
            lbl_password.Size = new Size(70, 20);
            lbl_password.TabIndex = 5;
            lbl_password.Text = "Password";
            // 
            // txt_password
            // 
            txt_password.Location = new Point(130, 77);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(229, 27);
            txt_password.TabIndex = 1;
            txt_password.UseSystemPasswordChar = true;
            // 
            // chk_showPassword
            // 
            chk_showPassword.AutoSize = true;
            chk_showPassword.Location = new Point(130, 115);
            chk_showPassword.Name = "chk_showPassword";
            chk_showPassword.Size = new Size(132, 24);
            chk_showPassword.TabIndex = 2;
            chk_showPassword.Text = "Show password";
            chk_showPassword.UseVisualStyleBackColor = true;
            chk_showPassword.CheckedChanged += chk_showPassword_CheckedChanged;
            // 
            // btn_login
            // 
            btn_login.Location = new Point(130, 155);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(229, 48);
            btn_login.TabIndex = 3;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // frm_login
            // 
            AcceptButton = btn_login;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 240);
            Controls.Add(lbl_username);
            Controls.Add(txt_username);
            Controls.Add(lbl_password);
            Controls.Add(txt_password);
            Controls.Add(chk_showPassword);
            Controls.Add(btn_login);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frm_login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_username;
        private TextBox txt_username;
        private Label lbl_password;
        private TextBox txt_password;
        private CheckBox chk_showPassword;
        private Button btn_login;
    }
}