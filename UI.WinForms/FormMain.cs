using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Logic;
using Model;

namespace UI.WinForms
{
	public class FormMain : Form
	{
		private readonly GameItemLogic _logic;
		private DataGridView _grid;
		private BindingList<GameItem> _bindingList;
		private bool _columnsConfigured;

        /// <summary>
        /// Конструктор главной формы.
        /// Инициализирует компоненты формы и подключает бизнес-логику.
        /// </summary>
        public FormMain(GameItemLogic logic)
		{
			_logic = logic;
			Text = "Игровые предметы";
			Width = 900;
			Height = 500;
			MinimumSize = new System.Drawing.Size(700, 400);
			StartPosition = FormStartPosition.CenterScreen;
			Padding = new Padding(8);

			InitializeComponents();
			LoadData();
		}

        private void InitializeComponents()
		{
			_grid = new DataGridView
			{
				Dock = DockStyle.Fill,
				ReadOnly = true,
				AutoGenerateColumns = true,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				MultiSelect = false,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				RowHeadersVisible = false,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
				ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
			};
			_grid.DataBindingComplete += Grid_DataBindingComplete;

			var addBtn = new Button { Text = "Добавить", AutoSize = true, Margin = new Padding(4) };
			addBtn.Click += AddBtn_Click;

			var editBtn = new Button { Text = "Изменить", AutoSize = true, Margin = new Padding(4) };
			editBtn.Click += EditBtn_Click;

			var delBtn = new Button { Text = "Удалить", AutoSize = true, Margin = new Padding(4) };
			delBtn.Click += DelBtn_Click;

			var refreshBtn = new Button { Text = "Обновить", AutoSize = true, Margin = new Padding(4) };
			refreshBtn.Click += (s, e) => LoadData();

			var groupBtn = new Button { Text = "Сгруппировать по типу", AutoSize = true, Margin = new Padding(4) };
			groupBtn.Click += GroupBtn_Click;

			var totalBtn = new Button { Text = "Общая стоимость инвентаря", AutoSize = true, Margin = new Padding(4) };
			totalBtn.Click += TotalBtn_Click;

			var panel = new FlowLayoutPanel
			{
				Dock = DockStyle.Bottom,
				Height = 44,
				FlowDirection = FlowDirection.LeftToRight,
				Padding = new Padding(4),
				WrapContents = false
			};

			panel.Controls.AddRange(new Control[] { addBtn, editBtn, delBtn, refreshBtn, groupBtn, totalBtn });

			Controls.Add(_grid);
			Controls.Add(panel);
		}


        /// <summary>
        /// Загружает все предметы из логики и выводит их в таблицу DataGridView.
        /// </summary>
        private void LoadData()
		{
			var list = _logic.GetAll().ToList();
			_bindingList = new BindingList<GameItem>(list);
			_columnsConfigured = false;
			_grid.DataSource = _bindingList;
		}

		private void Grid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
		{
			if (_columnsConfigured) return;
			ConfigureColumns();
			_columnsConfigured = true;
		}

		private void ConfigureColumns()
		{
			// Скрыть Id
			var idCol = _grid.Columns.Cast<DataGridViewColumn>()
				.FirstOrDefault(c => string.Equals(c.DataPropertyName, "ID", StringComparison.OrdinalIgnoreCase));
			if (idCol != null) idCol.Visible = false;

			// Настроить Description: перенос, минимальная ширина, заполнение
			var descCol = _grid.Columns.Cast<DataGridViewColumn>()
				.FirstOrDefault(c => string.Equals(c.DataPropertyName, "Описание", StringComparison.OrdinalIgnoreCase));
			if (descCol != null)
			{
				descCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
				descCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				if (descCol.MinimumWidth < 180) descCol.MinimumWidth = 180;
			}

			// Авторазмер строк с учётом переноса
			_grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			_grid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
			_grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
		}

		private GameItem? GetSelected()
		{
			if (_grid.CurrentRow?.DataBoundItem is GameItem gi) return gi;
			return null;
		}

		private void AddBtn_Click(object? sender, EventArgs e)
		{
			var form = new FormEdit(null);
			if (form.ShowDialog() == DialogResult.OK && form.Item != null)
			{
				_logic.Add(form.Item);
				LoadData();
			}
		}

		private void EditBtn_Click(object? sender, EventArgs e)
		{
			var sel = GetSelected();
			if (sel == null) { MessageBox.Show("Выберите предмет!"); return; }

			var copy = new GameItem
			{
				Id = sel.Id,
				Name = sel.Name,
				Type = sel.Type,
				Rarity = sel.Rarity,
				Price = sel.Price,
				Quantity = sel.Quantity,
				Description = sel.Description
			};

			var form = new FormEdit(copy);
			if (form.ShowDialog() == DialogResult.OK && form.Item != null)
			{
				_logic.Update(form.Item);
				LoadData();
			}
		}

		private void DelBtn_Click(object? sender, EventArgs e)
		{
			var sel = GetSelected();
			if (sel == null) { MessageBox.Show("Выберите предмет!"); return; }

			if (MessageBox.Show($"Удалить {sel.Name}?", "Подтвердить", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				_logic.Delete(sel.Id);
				LoadData();
			}
		}

		private void GroupBtn_Click(object? sender, EventArgs e)
		{
			var groups = _logic.GroupByType();
			var lines = groups.Select(g => $"{g.Key}: {g.Value.Count}");
			MessageBox.Show(string.Join(Environment.NewLine, lines), "Группировка по типу");
		}

		private void InitializeComponent()
		{

		}

		private void TotalBtn_Click(object? sender, EventArgs e)
		{
			var total = _logic.TotalInventoryValue();
			MessageBox.Show($"Общая стоимость инвентаря: {total:C}", "Общая стоимость");
		}
	}
}
