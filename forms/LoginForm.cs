using System;
using System.Linq;
using System.Windows.Forms;
using obuvApp.Models;

namespace obuvApp.forms
{
    public partial class LoginForm : Form
    {
        public LoginForm() => InitializeComponent();

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_login.Text) || string.IsNullOrWhiteSpace(tb_password.Text))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            using (var db = new obuv_bdContext())
            {
                // Any() возвращает true/false — это быстрее и короче, чем FirstOrDefault
                if (db.Users.Any(u => u.Login == tb_login.Text && u.Pwd == tb_password.Text))
                {
                    MessageBox.Show("Вы успешно вошли!");
                    this.Hide();
                    new form_table_select().ShowDialog();
                    this.Close();
                }
                else MessageBox.Show("Неверный логин или пароль");
            }
        }
    }
}