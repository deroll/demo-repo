using System;
using System.Windows.Forms;

namespace obuvApp.forms
{
    public partial class form_table_select : Form
    {
        public form_table_select() => InitializeComponent();

        // Универсальный метод открытия любой формы
        private void Open(Form f)
        {
            this.Hide();
            f.ShowDialog();
            this.Close();
        }

        private void btn_table_product_Click(object sender, EventArgs e) => Open(new TovariForm());
        private void btn_table_zakazi_Click(object sender, EventArgs e) => Open(new ZakaziForm());
    }
}