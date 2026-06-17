namespace obuvApp.forms
{
    partial class LoginForm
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
            btn_login = new Button();
            tb_login = new TextBox();
            tb_password = new TextBox();
            SuspendLayout();
            // 
            // btn_login
            // 
            btn_login.Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btn_login.Location = new Point(152, 197);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(75, 30);
            btn_login.TabIndex = 0;
            btn_login.Text = "Войти";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // tb_login
            // 
            tb_login.Font = new Font("Times New Roman", 14.25F);
            tb_login.Location = new Point(109, 127);
            tb_login.Name = "tb_login";
            tb_login.Size = new Size(165, 29);
            tb_login.TabIndex = 1;
            
            // 
            // tb_password
            // 
            tb_password.Font = new Font("Times New Roman", 14.25F);
            tb_password.Location = new Point(109, 162);
            tb_password.Name = "tb_password";
            tb_password.Size = new Size(165, 29);
            tb_password.TabIndex = 2;
            tb_password.UseSystemPasswordChar = true;
            
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 361);
            Controls.Add(tb_password);
            Controls.Add(tb_login);
            Controls.Add(btn_login);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_login;
        private TextBox tb_login;
        private TextBox tb_password;
    }
}