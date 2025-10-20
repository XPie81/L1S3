using DataAccess;
using Logic;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Model;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace UI.WinForms
{
    public class FormMain : Form
    {
        private ComboBox repoCombo;
        private Button connectBtn;
        private Button resetBtn;
        private DataGridView _grid;
        private BindingList<GameItem> _bindingList;
        private bool _columnsConfigured;
        private GameItemLogic _logic;

        public FormMain()
        {
            InitializeComponents();
            Text = "Инвентарь - Управление игровыми предметами";
            Width = 1000;
            Height = 600;
            MinimumSize = new System.Drawing.Size(700, 400);
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(8);
        }

        private void InitializeComponents()
        {
            repoCombo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 140
            };
            repoCombo.Items.AddRange(new object[] { "EF Core", "Dapper" });
            repoCombo.SelectedIndex = 0;

            connectBtn = new Button
            {
                Text = "Подключиться",
                AutoSize = true
            };
            connectBtn.Click += ConnectBtn_Click;

            resetBtn = new Button
            {
                Text = "Сбросить подключение",
                AutoSize = true,
                Enabled = false
            };
            resetBtn.Click += ResetBtn_Click;

            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(8)
            };

            var topFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight
            };
            topFlow.Controls.AddRange(new Control[] {
                new Label { Text = "Режим:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) },
                repoCombo,
                connectBtn,
                resetBtn
            });
            topPanel.Controls.Add(topFlow);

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
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                BackgroundColor = System.Drawing.Color.White
            };
            _grid.DataBindingComplete += Grid_DataBindingComplete;

            var addBtn = new Button { Text = "Добавить", AutoSize = true };
            addBtn.Click += AddBtn_Click;

            var editBtn = new Button { Text = "Изменить", AutoSize = true };
            editBtn.Click += EditBtn_Click;

            var delBtn = new Button { Text = "Удалить", AutoSize = true };
            delBtn.Click += DelBtn_Click;

            var refreshBtn = new Button { Text = "Обновить", AutoSize = true };
            refreshBtn.Click += (s, e) => LoadData();

            var groupBtn = new Button { Text = "Группировка по типу", AutoSize = true };
            groupBtn.Click += GroupBtn_Click;

            var totalBtn = new Button { Text = "Общая стоимость", AutoSize = true };
            totalBtn.Click += TotalBtn_Click;

            var deleteDbBtn = new Button
            {
                Text = "Удалить БД",
                AutoSize = true,
                BackColor = System.Drawing.Color.LightCoral
            };
            deleteDbBtn.Click += DeleteDbBtn_Click;

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50,
                Padding = new Padding(8)
            };

            var bottomFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            bottomFlow.Controls.AddRange(new Control[] {
                addBtn, editBtn, delBtn, refreshBtn, groupBtn, totalBtn, deleteDbBtn
            });
            bottomPanel.Controls.Add(bottomFlow);

            Controls.Add(_grid);      
            Controls.Add(topPanel);   
            Controls.Add(bottomPanel);

            SetControlsEnabled(false);
        }

        /// <summary>
        /// Обработчик кнопки 'Подключиться': выбор сценария работы с БД.
        /// </summary>
        private void ConnectBtn_Click(object sender, EventArgs e)
        {
            string selected = repoCombo.SelectedItem.ToString();
            try
            {
                string connStr = @"Server=(LocalDB)\MSSQLLocalDB;Database=LabGameItemsDb;Trusted_Connection=True;TrustServerCertificate=True;";

                if (selected == "EF Core")
                {
                    // Для EF создаем контекст и БД
                    var context = new DBContext();
                    context.Database.EnsureCreated();

                    var repo = new EfGameItemRepository(context);
                    _logic = new GameItemLogic(repo);
                }
                else // Dapper
                {
                    // Для Dapper БД создается автоматически в конструкторе репозитория
                    var repo = new DapperGameItemRepository(connStr);
                    _logic = new GameItemLogic(repo);
                }

                // Проверяем подключение и добавляем тестовые данные если таблица пуста
                var items = _logic.GetAll().ToList();
                if (!items.Any())
                {
                    // Добавляем тестовые данные
                    _logic.Add(new GameItem { Name = "Короткий меч", Type = "Оружие", Rarity = 2, Price = 10.5m, Quantity = 3 });
                    _logic.Add(new GameItem { Name = "Зелье здоровья", Type = "Используемое", Rarity = 1, Price = 2.0m, Quantity = 10 });

                    // Обновляем список items после добавления
                    items = _logic.GetAll().ToList();

                    MessageBox.Show("База данных пуста. Добавлены тестовые данные.",
                                  "Тестовые данные", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                MessageBox.Show($"Подключение успешно через {selected}. Загружено {items.Count} предметов.", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                repoCombo.Enabled = false;
                connectBtn.Enabled = false;
                resetBtn.Enabled = true;

                SetControlsEnabled(true);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при подключении: {ex.Message}\n\nУбедитесь, что LocalDB установлен и запущен.",
                              "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetControlsEnabled(false);
            }
        }

        /// <summary>
        /// Сбрасывает подключение и позволяет выбрать другой репозиторий
        /// </summary>
        private void ResetBtn_Click(object sender, EventArgs e)
        {
            repoCombo.Enabled = true;
            connectBtn.Enabled = true;
            resetBtn.Enabled = false;

            SetControlsEnabled(false);

            _logic = null;
            _grid.DataSource = null;

            MessageBox.Show("Подключение сброшено. Выберите новый репозиторий и нажмите 'Подключиться'.",
                          "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Удаляет базу данных после подтверждения пользователя
        /// </summary>
        private void DeleteDbBtn_Click(object sender, EventArgs e)
        {
            if (_logic != null)
            {
                MessageBox.Show("Сначала сбросьте подключение перед удалением базы данных.",
                              "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить базу данных? Все данные будут безвозвратно утеряны!",
                "Подтверждение удаления БД",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var masterConnStr = @"Server=(LocalDB)\MSSQLLocalDB;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

                    using (var conn = new SqlConnection(masterConnStr))
                    {
                        conn.Open();
                        var sql = @"
                            IF EXISTS (SELECT name FROM sys.databases WHERE name = 'LabGameItemsDb')
                            BEGIN
                                ALTER DATABASE LabGameItemsDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                                DROP DATABASE LabGameItemsDb;
                            END";

                        using (var command = new SqlCommand(sql, conn))
                        {
                            command.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("База данных успешно удалена. При следующем подключении будет создана новая база.",
                                  "Удаление завершено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении базы данных: {ex.Message}",
                                  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Включает или отключает элементы управления в зависимости от состояния подключения
        /// </summary>
        private void SetControlsEnabled(bool enabled)
        {
            foreach (Control control in Controls)
            {
                if (control is Panel panel && panel.Dock == DockStyle.Bottom)
                {
                    foreach (Control innerControl in panel.Controls)
                    {
                        if (innerControl is FlowLayoutPanel flowPanel)
                        {
                            foreach (Control btn in flowPanel.Controls)
                            {
                                if (btn is Button button && button.Text != "Удалить БД")
                                {
                                    button.Enabled = enabled;
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Загружает данные из базы данных и отображает их в таблице.
        /// </summary>
        private void LoadData()
        {
            if (_logic == null) return;

            try
            {
                var list = _logic.GetAll().ToList();
                _bindingList = new BindingList<GameItem>(list);
                _columnsConfigured = false;
                _grid.DataSource = _bindingList;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (_columnsConfigured) return;
            ConfigureColumns();
            _columnsConfigured = true;
        }

        /// <summary>
        /// Настраивает отображение колонок таблицы после привязки данных.
        /// </summary>
        private void ConfigureColumns()
        {
            try
            {
                var idCol = _grid.Columns.Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => string.Equals(c.DataPropertyName, "Id", StringComparison.OrdinalIgnoreCase));
                if (idCol != null) idCol.Visible = false;

                var descCol = _grid.Columns.Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => string.Equals(c.DataPropertyName, "Description", StringComparison.OrdinalIgnoreCase));
                if (descCol != null)
                {
                    descCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    descCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    descCol.MinimumWidth = 180;
                }

                _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при настройке колонок: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Возвращает выбранный в таблице предмет.
        /// </summary>
        private GameItem GetSelectedItem()
        {
            if (_grid.SelectedRows.Count > 0 && _grid.SelectedRows[0].DataBoundItem is GameItem item)
                return item;
            return null;
        }

        /// <summary>
        /// Добавление: открывает форму редактирования и добавляет новый предмет.
        /// </summary>
        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (_logic == null)
            {
                MessageBox.Show("Сначала подключитесь к репозиторию.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var form = new FormEdit(null);
            if (form.ShowDialog() == DialogResult.OK && form.Item != null)
            {
                try
                {
                    _logic.Add(form.Item);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Редактирование выбранного предмета.
        /// </summary>
        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (_logic == null)
            {
                MessageBox.Show("Сначала подключитесь к репозиторию.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = GetSelectedItem();
            if (item == null)
            {
                MessageBox.Show("Выберите запись для редактирования.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var copy = new GameItem
            {
                Id = item.Id,
                Name = item.Name,
                Type = item.Type,
                Rarity = item.Rarity,
                Price = item.Price,
                Quantity = item.Quantity,
                Description = item.Description
            };

            var form = new FormEdit(copy);
            if (form.ShowDialog() == DialogResult.OK && form.Item != null)
            {
                try
                {
                    _logic.Update(form.Item);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Удаление выбранного предмета.
        /// </summary>
        private void DelBtn_Click(object sender, EventArgs e)
        {
            if (_logic == null)
            {
                MessageBox.Show("Сначала подключитесь к репозиторию.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var item = GetSelectedItem();
            if (item == null)
            {
                MessageBox.Show("Выберите запись для удаления.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Удалить предмет '{item.Name}'?", "Подтверждение удаления",
                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _logic.Delete(item.Id);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Группировка предметов по типу.
        /// </summary>
        private void GroupBtn_Click(object sender, EventArgs e)
        {
            if (_logic == null)
            {
                MessageBox.Show("Сначала подключитесь к репозиторию.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var groups = _logic.GroupByType();
                var message = "Группировка по типам:\n\n" +
                             string.Join(Environment.NewLine, groups.Select(g => $"{g.Key}: {g.Value.Count} предметов"));
                MessageBox.Show(message, "Группировка по типу",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при группировке: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Расчет общей стоимости инвентаря.
        /// </summary>
        private void TotalBtn_Click(object sender, EventArgs e)
        {
            if (_logic == null)
            {
                MessageBox.Show("Сначала подключитесь к репозиторию.", "Информация",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var total = _logic.TotalInventoryValue();
                MessageBox.Show($"Общая стоимость инвентаря: {total:C}", "Общая стоимость",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете стоимости: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}