namespace obuvApp.forms
{
    partial class TovariForm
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
            components = new System.ComponentModel.Container();
            tovarBindingSource = new BindingSource(components);
            tb_search = new TextBox();
            label1 = new Label();
            cb_sort = new ComboBox();
            cb_filter = new ComboBox();
            lbl_count = new Label();
            btn_delete = new Button();
            btn_add = new Button();
            flp_tovari = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).BeginInit();
            SuspendLayout();
            // 
            // tovarBindingSource
            // 
            tovarBindingSource.DataSource = typeof(Models.Tovar);
            // 
            // tb_search
            // 
            tb_search.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            tb_search.Location = new Point(70, 31);
            tb_search.Name = "tb_search";
            tb_search.Size = new Size(566, 29);
            tb_search.TabIndex = 1;
            tb_search.TextChanged += tb_search_TextChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(3, 34);
            label1.Name = "label1";
            label1.Size = new Size(61, 21);
            label1.TabIndex = 2;
            label1.Text = "Поиск";
            // 
            // cb_sort
            // 
            cb_sort.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cb_sort.DisplayMember = "0";
            cb_sort.FormattingEnabled = true;
            cb_sort.Items.AddRange(new object[] { "Без сортировки", "По возрастанию цены", "По убыванию цены" });
            cb_sort.Location = new Point(642, 31);
            cb_sort.Name = "cb_sort";
            cb_sort.Size = new Size(121, 29);
            cb_sort.TabIndex = 3;
            cb_sort.Text = "Сортировка";
            cb_sort.ValueMember = "0";
            cb_sort.SelectedIndexChanged += cb_sort_SelectedIndexChanged;
            // 
            // cb_filter
            // 
            cb_filter.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cb_filter.DisplayMember = "0";
            cb_filter.FormattingEnabled = true;
            cb_filter.Items.AddRange(new object[] { "Все диапазоны", "Скидка до 10%", "Скидка от 10% до 15%", "Скидка более 15%" });
            cb_filter.Location = new Point(769, 31);
            cb_filter.Name = "cb_filter";
            cb_filter.Size = new Size(261, 29);
            cb_filter.TabIndex = 4;
            cb_filter.Text = "Фильтрация";
            cb_filter.SelectedIndexChanged += cb_filter_SelectedIndexChanged;
            // 
            // lbl_count
            // 
            lbl_count.AutoSize = true;
            lbl_count.Location = new Point(70, 7);
            lbl_count.Name = "lbl_count";
            lbl_count.Size = new Size(94, 21);
            lbl_count.TabIndex = 6;
            lbl_count.Text = "Выведено:";
            // 
            // btn_delete
            // 
            btn_delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btn_delete.Location = new Point(23, 659);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(86, 33);
            btn_delete.TabIndex = 7;
            btn_delete.Text = "Удалить";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_add
            // 
            btn_add.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btn_add.Location = new Point(991, 659);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(147, 33);
            btn_add.TabIndex = 8;
            btn_add.Text = "Добавить товар";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // flp_tovari
            // 
            flp_tovari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flp_tovari.AutoScroll = true;
            flp_tovari.Location = new Point(3, 66);
            flp_tovari.Name = "flp_tovari";
            flp_tovari.Size = new Size(1145, 587);
            flp_tovari.TabIndex = 9;
            // 
            // TovariForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 704);
            Controls.Add(flp_tovari);
            Controls.Add(btn_add);
            Controls.Add(btn_delete);
            Controls.Add(lbl_count);
            Controls.Add(cb_filter);
            Controls.Add(cb_sort);
            Controls.Add(label1);
            Controls.Add(tb_search);
            Font = new Font("Times New Roman", 14.25F);
            Margin = new Padding(4);
            Name = "TovariForm";
            Text = "Товары";
            Load += TovariForm_Load;
            ((System.ComponentModel.ISupportInitialize)tovarBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private BindingSource tovarBindingSource;
        private TextBox tb_search;
        private Label label1;
        private ComboBox cb_sort;
        private ComboBox cb_filter;
        private Label lbl_count;
        private Button btn_delete;
        private Button btn_add;
        private FlowLayoutPanel flp_tovari;
    }
}