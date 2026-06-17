namespace obuvApp.forms
{
    partial class form_add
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
            lbl_name = new Label();
            lbl_price = new Label();
            lbl_discount = new Label();
            btn_save = new Button();
            tb_name = new TextBox();
            tb_price = new TextBox();
            tb_discount = new TextBox();
            SuspendLayout();
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.Location = new Point(13, 9);
            lbl_name.Margin = new Padding(4, 0, 4, 0);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(84, 21);
            lbl_name.TabIndex = 0;
            lbl_name.Text = "Название";
            // 
            // lbl_price
            // 
            lbl_price.AutoSize = true;
            lbl_price.Location = new Point(13, 45);
            lbl_price.Name = "lbl_price";
            lbl_price.Size = new Size(49, 21);
            lbl_price.TabIndex = 1;
            lbl_price.Text = "Цена";
            // 
            // lbl_discount
            // 
            lbl_discount.AutoSize = true;
            lbl_discount.Location = new Point(13, 80);
            lbl_discount.Name = "lbl_discount";
            lbl_discount.Size = new Size(69, 21);
            lbl_discount.TabIndex = 2;
            lbl_discount.Text = "Скидка";
            // 
            // btn_save
            // 
            btn_save.Location = new Point(416, 45);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(111, 31);
            btn_save.TabIndex = 3;
            btn_save.Text = "Сохранить";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // tb_name
            // 
            tb_name.Location = new Point(125, 6);
            tb_name.Name = "tb_name";
            tb_name.Size = new Size(219, 29);
            tb_name.TabIndex = 4;
            // 
            // tb_price
            // 
            tb_price.Location = new Point(125, 42);
            tb_price.Name = "tb_price";
            tb_price.Size = new Size(138, 29);
            tb_price.TabIndex = 5;
            // 
            // tb_discount
            // 
            tb_discount.Location = new Point(125, 77);
            tb_discount.Name = "tb_discount";
            tb_discount.Size = new Size(100, 29);
            tb_discount.TabIndex = 6;
            // 
            // form_add
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(539, 118);
            Controls.Add(tb_discount);
            Controls.Add(tb_price);
            Controls.Add(tb_name);
            Controls.Add(btn_save);
            Controls.Add(lbl_discount);
            Controls.Add(lbl_price);
            Controls.Add(lbl_name);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Location = new Point(500, 500);
            Margin = new Padding(4);
            Name = "form_add";
            Text = "form_add";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_name;
        private Label lbl_price;
        private Label lbl_discount;
        private Button btn_save;
        private TextBox tb_name;
        private TextBox tb_price;
        private TextBox tb_discount;
    }
}