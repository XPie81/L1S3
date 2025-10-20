using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Logic;
using DataAccess;
using Microsoft.EntityFrameworkCore;
using Model;

namespace UI.WinForms
{
    public class FormMain : Form
    {
        private ComboBox repoCombo;
        private Button connectBtn;
        private DataGridView _grid;
        private BindingList<GameItem> _bindingList;
        private bool _columnsConfigured;
        private GameItemLogic _logic;

        /// <summary>
        /// Конструктор главной формы.
        /// </summary>
        public FormMain()
        {
            Text = "Инвентарь";
            Width = 1000;
            Height = 600;
            MinimumSize = new System.Drawing.Size(700, 400);
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(8);

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            repoCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4)
            };
            repoCombo.Items.AddRange(new object[] { "EF Core", "Dapper" });
            repoCombo.SelectedIndex = 0;

            connectBtn = new Button
            {
                Text = "Подключиться",
                AutoSize = true,
                Margin = new Padding(4)
            };
            connectBtn.Click += ConnectBtn_Click;

            var resetBtn = new Button
            {
                Text = "Сбросить подключение",
                AutoSize = true,
                Margin = new Padding(4),
                Enabled = false 
            };
            resetBtn.Click += ResetBtn_Click;

            var topPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(4)
            };
            topPanel.Controls.AddRange(new Control[] { repoCombo, connectBtn, resetBtn }); 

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

            var bottomPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(4),
                WrapContents = false
            };

            bottomPanel.Controls.AddRange(new Control[] { addBtn, editBtn, delBtn, refreshBtn, groupBtn, totalBtn });

            Controls.Add(_grid);
            Controls.Add(bottomPanel);
            Controls.Add(topPanel);

            // Блокировка кнопки до подключения
            SetControlsEnabled(false);
        }

        /// <summary>
        /// Обработчик кнопки 'Подключиться': выбор сценария работы с БД.
        /// </summary>
        private void ConnectBtn_Click(object? sender, EventArgs e)
        {
            string selected = repoCombo.SelectedItem.ToString();
            try
            {
                if (selected == "EF Core")
                {
                    var connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=LabGameItemsDb;Integrated Security=True;TrustServerCertificate=true";
                    var optionsBuilder = new DbContextOptionsBuilder<DBContext>();
                    optionsBuilder.UseSqlServer(connStr);

                    var context = new DBContext(optionsBuilder.Options);
                    var repo = new EfGameItemRepository(context);
                    _logic = new GameItemLogic(repo);
                }
                else // Dapper
                {
                    var connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=LabGameItemsDb;Integrated Security=True;TrustServerCertificate=true";
                    var repo = new DapperGameItemRepository(connStr);
                    _logic = new GameItemLogic(repo);
                }

                MessageBox.Show($"Подключение успешно через {selected}. Теперь можно работать с данными.");

                // Блокировка выбора репозитория после успешного подключения
                repoCombo.Enabled = false;
                connectBtn.Enabled = false;

                // Включение кнопки сброса
                var resetBtn = Controls.OfType<FlowLayoutPanel>()
                    .Where(p => p.Dock == DockStyle.Top)
                    .SelectMany(p => p.Controls.OfType<Button>())
                    .FirstOrDefault(b => b.Text == "Сбросить подключение");

                if (resetBtn != null)
                    resetBtn.Enabled = true;

                SetControlsEnabled(true);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при подключении: {ex.Message}");
                SetControlsEnabled(false);
            }
        }

        /// <summary>
        /// Сбрасывает подключение и позволяет выбрать другой репозиторий
        /// </summary>
        private void ResetBtn_Click(object? sender, EventArgs e)
        {
            repoCombo.Enabled = true;
            connectBtn.Enabled = true;

            var resetBtn = Controls.OfType<FlowLayoutPanel>()
                .Where(p => p.Dock == DockStyle.Top)
                .SelectMany(p => p.Controls.OfType<Button>())
                .FirstOrDefault(b => b.Text == "Сбросить подключение");

            if (resetBtn != null)
                resetBtn.Enabled = false;

            SetControlsEnabled(false);

            _logic = null;
            _grid.DataSource = null;

            MessageBox.Show("Подключение сброшено. Выберите новый репозиторий и нажмите 'Подключиться'.");
        }

        /// <summary>
        /// Включает/выключает элементы управления в зависимости от состояния подключения
        /// </summary>
        private void SetControlsEnabled(bool enabled)
        {
            foreach (Control control in Controls)
            {
                if (control is FlowLayoutPanel panel)
                {
                    if (panel.Dock == DockStyle.Bottom) 
                    {
                        foreach (Control btn in panel.Controls)
                        {
                            if (btn is Button button && button != connectBtn)
                            {
                                button.Enabled = enabled;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Загружает данные через логику и привязывает к таблице (объединенный вариант).
        /// </summary>
        private void LoadData()
        {
            if (_logic == null) return;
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
            var idCol = _grid.Columns.Cast<DataGridViewColumn>()
                .FirstOrDefault(c => string.Equals(c.DataPropertyName, "ID", StringComparison.OrdinalIgnoreCase));
            if (idCol != null) idCol.Visible = false;

            var descCol = _grid.Columns.Cast<DataGridViewColumn>()
                .FirstOrDefault(c => string.Equals(c.DataPropertyName, "Описание", StringComparison.OrdinalIgnoreCase));
            if (descCol != null)
            {
                descCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                descCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                if (descCol.MinimumWidth < 180) descCol.MinimumWidth = 180;
            }

            _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            _grid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
            _grid.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private GameItem? GetSelected()
        {
            if (_grid.CurrentRow?.DataBoundItem is GameItem gi) return gi;
            return null;
        }

        /// <summary>
        /// Добавление: открывает форму редактирования и добавляет новый предмет (объединенный вариант).
        /// </summary>
        private void AddBtn_Click(object? sender, EventArgs e)
        {
            if (_logic == null) { MessageBox.Show("Сначала подключитесь к репозиторию."); return; }
            var form = new FormEdit(null);
            if (form.ShowDialog() == DialogResult.OK && form.Item != null)
            {
                _logic.Add(form.Item);
                LoadData();
            }
        }

        /// <summary>
        /// Редактирование выбранного предмета (объединенный вариант).
        /// </summary>
        private void EditBtn_Click(object? sender, EventArgs e)
        {
            if (_logic == null) { MessageBox.Show("Сначала подключитесь к репозиторию."); return; }
            var sel = GetSelected();
            if (sel == null) { MessageBox.Show("Выберите запись."); return; }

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

        /// <summary>
        /// Удаление выбранного предмета (объединенный вариант).
        /// </summary>
        private void DelBtn_Click(object? sender, EventArgs e)
        {
            if (_logic == null) { MessageBox.Show("Сначала подключитесь к репозиторию."); return; }
            var sel = GetSelected();
            if (sel == null) { MessageBox.Show("Выберите запись."); return; }

            if (MessageBox.Show($"Удалить {sel.Name}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _logic.Delete(sel.Id);
                LoadData();
            }
        }

        /// <summary>
        /// Группировка по типу (из второго кода).
        /// </summary>
        private void GroupBtn_Click(object? sender, EventArgs e)
        {
            if (_logic == null) { MessageBox.Show("Сначала подключитесь к репозиторию."); return; }

            var groups = _logic.GroupByType();
            var lines = groups.Select(g => $"{g.Key}: {g.Value.Count}");
            MessageBox.Show(string.Join(Environment.NewLine, lines), "Группировка по типу");
        }

        /// <summary>
        /// Общая стоимость инвентаря (из второго кода).
        /// </summary>
        private void TotalBtn_Click(object? sender, EventArgs e)
        {
            if (_logic == null) { MessageBox.Show("Сначала подключитесь к репозиторию."); return; }

            var total = _logic.TotalInventoryValue();
            MessageBox.Show($"Общая стоимость инвентаря: {total:C}", "Общая стоимость");
        }
    }
}