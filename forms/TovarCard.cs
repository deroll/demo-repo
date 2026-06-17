using System;
using System.Drawing;
using System.Windows.Forms;
using obuvApp.Models;

namespace obuvApp.forms
{
    public partial class TovarCard : UserControl
    {
        public Tovar Data { get; }
        private Action _refresh;
        private Action<Tovar, TovarCard> _select;

        public TovarCard(Tovar tovar, Action refreshMethod, Action<Tovar, TovarCard> selectMethod)
        {
            InitializeComponent();
            Data = tovar; _refresh = refreshMethod; _select = selectMethod;

            // Заполнение текстов
            lbl_name.Text = tovar.TovarName;
            lbl_price.Text = $"Цена: {tovar.Count} руб.";
            lbl_discount.Text = $"Скидка: {tovar.Discount}%";
            lbl_discount.Visible = tovar.Discount > 0;

            // Стилизация: если скидка > 15 — красим в зеленый, иначе в белый
            bool isGreen = tovar.Discount > 15;
            BackColor = isGreen ? ColorTranslator.FromHtml("#2E8B57") : Color.White;
            lbl_name.ForeColor = lbl_price.ForeColor = isGreen ? Color.White : Color.Black;
            lbl_discount.ForeColor = isGreen ? Color.Yellow : Color.Red;

            // Чтобы клик в любое место карточки (даже по тексту) выделял её
            foreach (Control c in Controls)
                if (c != btn_edit_card) c.Click += (s, e) => _select(Data, this);
            this.Click += (s, e) => _select(Data, this);
        }

        private void btn_edit_card_Click(object sender, EventArgs e)
        {
            if (new form_add(Data).ShowDialog() == DialogResult.OK) _refresh();
        }
    }
}