using System;
using System.Windows.Forms;
using Model;

namespace UI.WinForms
{
    public class FormEdit : Form
    {
        public GameItem? Item { get; private set; }

        private TextBox nameBox;
        private TextBox typeBox;
        private NumericUpDown rarityBox;
        private NumericUpDown quantityBox;
        private NumericUpDown priceBox;
        private TextBox descBox;

        public FormEdit(GameItem? item)
        {
            Item = item;
            Text = item == null ? "Добавить предмет" : "Изменить предмет";
            Width = 400;
            Height = 380;
            InitializeComponents();

            if (item != null) FillFromItem(item);
        }

        /// <summary>
        /// Создаёт и размещает элементы интерфейса (поля, кнопки, метки).
        /// Здесь полностью описана форма: таблица, кнопки, поля для ввода.
        /// </summary>
        private void InitializeComponents()
        {
            var lblName = new Label { Text = "Название", AutoSize = true };
            nameBox = new TextBox { Width = 250 };

            var lblType = new Label { Text = "Тип", AutoSize = true };
            typeBox = new TextBox { Width = 250 };

            var lblRarity = new Label { Text = "Редкость (1..5)", AutoSize = true };
            rarityBox = new NumericUpDown { Minimum = 1, Maximum = 5, Value = 1 };

            var lblQuantity = new Label { Text = "Количество", AutoSize = true };
            quantityBox = new NumericUpDown { Minimum = 0, Maximum = 1000000, Value = 0 };

            var lblPrice = new Label { Text = "Цена", AutoSize = true };
            priceBox = new NumericUpDown { Minimum = 0, Maximum = 1000000, DecimalPlaces = 2, Increment = 0.1M };

            var lblDesc = new Label { Text = "Описание", AutoSize = true };
            descBox = new TextBox { Width = 250, Height = 60, Multiline = true };

            var okBtn = new Button { Text = "OK", DialogResult = DialogResult.OK, AutoSize = false, Size = new System.Drawing.Size(100, 34), Margin = new Padding(6, 4, 6, 4) };
            okBtn.Click += OkBtn_Click;
            var cancelBtn = new Button { Text = "Назад", DialogResult = DialogResult.Cancel, AutoSize = false, Size = new System.Drawing.Size(100, 34), Margin = new Padding(6, 4, 6, 4) };

            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7, AutoSize = true };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            panel.Controls.Add(lblName, 0, 0); panel.Controls.Add(nameBox, 1, 0);
            panel.Controls.Add(lblType, 0, 1); panel.Controls.Add(typeBox, 1, 1);
            panel.Controls.Add(lblRarity, 0, 2); panel.Controls.Add(rarityBox, 1, 2);
            panel.Controls.Add(lblQuantity, 0, 3); panel.Controls.Add(quantityBox, 1, 3);
            panel.Controls.Add(lblPrice, 0, 4); panel.Controls.Add(priceBox, 1, 4);
            panel.Controls.Add(lblDesc, 0, 5); panel.Controls.Add(descBox, 1, 5);
            var btnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            btnPanel.Controls.AddRange(new Control[] { okBtn, cancelBtn });
            panel.Controls.Add(btnPanel, 1, 6);

            Controls.Add(panel);
        }

        /// <summary>
        /// Заполняет элементы управления значениями из существующего предмета.
        /// Используется только при редактировании.
        /// </summary>
        /// <param name="item">Предмет, данные которого будут показаны в форме</param>
        private void FillFromItem(GameItem item)
        {
            nameBox.Text = item.Name;
            typeBox.Text = item.Type;
            rarityBox.Value = item.Rarity;
            quantityBox.Value = item.Quantity;
            priceBox.Value = item.Price;
            descBox.Text = item.Description;
        }

        private void InitializeComponent()
        {

        }

        private void OkBtn_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Требуется имя!");
                DialogResult = DialogResult.None;
                return;
            }

            if (Item == null) Item = new GameItem();

            Item.Name = nameBox.Text;
            Item.Type = typeBox.Text;
            Item.Rarity = (int)rarityBox.Value;
            Item.Quantity = (int)quantityBox.Value;
            Item.Price = priceBox.Value;
            Item.Description = descBox.Text;
        }
    }
}
