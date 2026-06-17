namespace obuvApp.forms
{
    partial class TovarCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            lbl_name = new Label();
            lbl_price = new Label();
            lbl_discount = new Label();
            btn_edit_card = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(4, 4);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(214, 210);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.Location = new Point(226, 20);
            lbl_name.Margin = new Padding(4, 0, 4, 0);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(84, 21);
            lbl_name.TabIndex = 1;
            lbl_name.Text = "Название";
            // 
            // lbl_price
            // 
            lbl_price.AutoSize = true;
            lbl_price.Location = new Point(226, 70);
            lbl_price.Name = "lbl_price";
            lbl_price.Size = new Size(49, 21);
            lbl_price.TabIndex = 2;
            lbl_price.Text = "Цена";
            // 
            // lbl_discount
            // 
            lbl_discount.AutoSize = true;
            lbl_discount.Location = new Point(226, 127);
            lbl_discount.Name = "lbl_discount";
            lbl_discount.Size = new Size(69, 21);
            lbl_discount.TabIndex = 3;
            lbl_discount.Text = "Скидка";
            // 
            // btn_edit_card
            // 
            btn_edit_card.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_edit_card.Location = new Point(455, 181);
            btn_edit_card.Name = "btn_edit_card";
            btn_edit_card.Size = new Size(141, 33);
            btn_edit_card.TabIndex = 4;
            btn_edit_card.Text = "Редактировать";
            btn_edit_card.UseVisualStyleBackColor = true;
            btn_edit_card.Click += btn_edit_card_Click;
            // 
            // TovarCard
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btn_edit_card);
            Controls.Add(lbl_discount);
            Controls.Add(lbl_price);
            Controls.Add(lbl_name);
            Controls.Add(pictureBox1);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "TovarCard";
            Size = new Size(614, 220);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lbl_name;
        private Label lbl_price;
        private Label lbl_discount;
        private Button btn_edit_card;
    }
}
