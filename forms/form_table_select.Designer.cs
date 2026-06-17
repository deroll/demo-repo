namespace obuvApp.forms
{
    partial class form_table_select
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
            btn_table_product = new Button();
            btn_table_zakazi = new Button();
            SuspendLayout();
            // 
            // btn_table_product
            // 
            btn_table_product.Font = new Font("Times New Roman", 14.25F);
            btn_table_product.Location = new Point(126, 71);
            btn_table_product.Name = "btn_table_product";
            btn_table_product.Size = new Size(89, 32);
            btn_table_product.TabIndex = 0;
            btn_table_product.Text = "Товары";
            btn_table_product.UseVisualStyleBackColor = true;
            btn_table_product.Click += btn_table_product_Click;
            // 
            // btn_table_zakazi
            // 
            btn_table_zakazi.Font = new Font("Times New Roman", 14.25F);
            btn_table_zakazi.Location = new Point(126, 116);
            btn_table_zakazi.Name = "btn_table_zakazi";
            btn_table_zakazi.Size = new Size(89, 32);
            btn_table_zakazi.TabIndex = 1;
            btn_table_zakazi.Text = "Заказы";
            btn_table_zakazi.UseVisualStyleBackColor = true;
            btn_table_zakazi.Click += btn_table_zakazi_Click;
            // 
            // form_table_select
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(347, 280);
            Controls.Add(btn_table_zakazi);
            Controls.Add(btn_table_product);
            Name = "form_table_select";
            Text = "form_table_select";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_table_product;
        private Button btn_table_zakazi;
    }
}