using System;
using System.Linq;
using System.Windows.Forms;
using obuvApp.Models;

namespace obuvApp.forms
{
    public partial class form_add : Form
    {
        private Tovar _editTovar = null;

        public form_add() => InitializeComponent();

        public form_add(Tovar tovar) : this()
        {
            _editTovar = tovar;
            tb_name.Text = tovar.TovarName;
            tb_price.Text = tovar.Count.ToString();
            tb_discount.Text = tovar.Discount.ToString();
            btn_save.Text = "Сохранить изменения";
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_name.Text) || string.IsNullOrWhiteSpace(tb_price.Text))
            {
                MessageBox.Show("Пожалуйста, заполните название и цену!");
                return;
            }

            using (var db = new obuv_bdContext())
            {
                // Магия: если добавляем — создаем объект, если редактируем — находим его в БД по Id
                var t = _editTovar == null ? new Tovar() : db.Tovars.Find(_editTovar.Id);
                if (t == null) return;

                // Заполняем поля ОДИН раз для обоих режимов
                t.TovarName = tb_name.Text;
                t.Count = Convert.ToInt32(tb_price.Text);
                t.Discount = string.IsNullOrWhiteSpace(tb_discount.Text) ? 0 : Convert.ToInt32(tb_discount.Text);

                if (_editTovar == null) db.Tovars.Add(t); // Если новый — добавляем в таблицу
                db.SaveChanges();
            }

            MessageBox.Show(_editTovar == null ? "Товар добавлен" : "Товар изменен");
            DialogResult = DialogResult.OK;
        }
    }
}