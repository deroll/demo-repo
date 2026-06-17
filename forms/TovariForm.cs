using System;
using System.Linq;
using System.Windows.Forms;
using obuvApp.Models;

namespace obuvApp.forms
{
    public partial class TovariForm : Form
    {
        private Tovar _selectedTovar = null;
        private TovarCard _selectedCard = null;

        public TovariForm() => InitializeComponent();

        private void TovariForm_Load(object sender, EventArgs e) => TableUpdate();

        private void TableUpdate()
        {
            flp_tovari.Controls.Clear();
            _selectedTovar = null; _selectedCard = null; // Сброс выбора
            string zapros = tb_search.Text.ToLower();

            using (var db = new obuv_bdContext())
            {
                var spisok = db.Tovars.ToList();
                int total = spisok.Count;

                // 1. Поиск
                if (!string.IsNullOrWhiteSpace(zapros))
                    spisok = spisok.Where(p => p.TovarName.ToLower().Contains(zapros)).ToList();

                // 2. Фильтрация (cb_filter)
                if (cb_filter.SelectedIndex == 1) spisok = spisok.Where(p => p.Discount <= 10).ToList();
                else if (cb_filter.SelectedIndex == 2) spisok = spisok.Where(p => p.Discount > 10 && p.Discount <= 15).ToList();
                else if (cb_filter.SelectedIndex == 3) spisok = spisok.Where(p => p.Discount > 15).ToList();

                // 3. Сортировка (cb_sort)
                if (cb_sort.SelectedIndex == 1) spisok = spisok.OrderBy(p => p.Count).ToList();
                else if (cb_sort.SelectedIndex == 2) spisok = spisok.OrderByDescending(p => p.Count).ToList();

                // 4. Счетчик
                lbl_count.Text = $"Выведено {spisok.Count} из {total} товаров";

                // 5. Выгрузка в FlowLayoutPanel
                foreach (var t in spisok)
                    flp_tovari.Controls.Add(new TovarCard(t, TableUpdate, CardSelected));
            }
        }

        // Логика выделения карточки рамкой
        private void CardSelected(Tovar tovar, TovarCard card)
        {
            if (_selectedCard != null) _selectedCard.BorderStyle = BorderStyle.None;
            _selectedTovar = tovar; _selectedCard = card;
            _selectedCard.BorderStyle = BorderStyle.Fixed3D;
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (_selectedTovar == null)
            {
                MessageBox.Show("Сначала выберите карточку товара!");
                return;
            }

            if (MessageBox.Show($"Удалить товар '{_selectedTovar.TovarName}'?", "Внимание", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new obuv_bdContext())
                {
                    db.Tovars.Attach(_selectedTovar);
                    db.Tovars.Remove(_selectedTovar);
                    db.SaveChanges();
                }
                TableUpdate();
                MessageBox.Show("Товар успешно удален!");
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (new form_add().ShowDialog() == DialogResult.OK) TableUpdate();
        }

        // Подписки элементов управления на авто-обновление списка
        private void tb_search_TextChanged(object sender, EventArgs e) => TableUpdate();
        private void cb_sort_SelectedIndexChanged(object sender, EventArgs e) => TableUpdate();
        private void cb_filter_SelectedIndexChanged(object sender, EventArgs e) => TableUpdate();
    }
}