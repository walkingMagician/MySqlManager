using MySql.Data.MySqlClient;
using MySqlManager.Db;
using System.Data;

namespace MySqlManager.Forms
{
    public partial class CreateForeignKeyForm : Form
    {
        private readonly string _database;
        private readonly string _table;

        public CreateForeignKeyForm()
        {
            InitializeComponent();
            _database = "";
            _table = "";
        }

        // создание внеш ключа
        public CreateForeignKeyForm(string database, string table)
        {
            InitializeComponent();
            _database = database;
            _table = table;
            Text = $"Добавление внешнего ключа в `{database}`.`{table}`";
        }

        // загрузка формы
        private async void CreateForeignKeyForm_Load(object sender, EventArgs e)
        {
            string[] actions = { "RESTRICT", "CASCADE", "SET NULL", "NO ACTION" };
            comboOnDelete.Items.AddRange(actions);
            comboOnUpdate.Items.AddRange(actions);
            comboOnDelete.SelectedIndex = 0;
            comboOnUpdate.SelectedIndex = 1;

            await LoadLocalColumnsAsync();
            await LoadRefTablesAsync();
        }

        // загружает колонки таблицы в comboLocalColumn
        private async Task LoadLocalColumnsAsync()
        {
            try
            {
                await FillComboWithColumnsAsync(comboLocalColumn, _table);
                if (comboLocalColumn.Items.Count > 0)
                    comboLocalColumn.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Не удалось загрузить колонки таблицы:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // загружает список таблиц для ссылки в comboRefTable
        private async Task LoadRefTablesAsync()
        {
            try
            {
                var tables = await DbHelper.GetTablesAsync(_database);
                comboRefTable.Items.Clear();
                foreach (var t in tables)
                {
                    if (t == _table) continue;
                    comboRefTable.Items.Add(t);
                }
                if (comboRefTable.Items.Count > 0)
                    comboRefTable.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Не удалось загрузить список таблиц:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // смена выбранной ссылочной таблицы — загрузка её колонок
        private async void comboRefTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboRefTable.SelectedItem == null) return;
            string refTable = comboRefTable.SelectedItem.ToString()!;

            try
            {
                await FillComboWithColumnsAsync(comboRefColumn, refTable);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Не удалось загрузить колонки таблицы `{refTable}`:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // смена локальной колонки — автогенерация имени fk
        private void comboLocalColumn_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboLocalColumn.SelectedItem == null) return;

            string col = comboLocalColumn.SelectedItem.ToString()!;

            string autoName = $"fk_{_table}_{col}";

            // mysql ограничивает длину имени идентификатора 64 символа
            if (autoName.Length > 64)
                autoName = autoName.Substring(0, 64);

            txtFkName.Text = autoName;
        }

        // кнопка создать - создаёт через alter table
        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (comboLocalColumn.SelectedItem == null)
            {
                MessageBox.Show("Выберите колонку в текущей таблице.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboRefTable.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу, на которую ссылаемся.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (comboRefColumn.SelectedItem == null)
            {
                MessageBox.Show("Выберите колонку, на которую ссылаемся.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string localColumn = comboLocalColumn.SelectedItem.ToString()!;
            string refTable = comboRefTable.SelectedItem.ToString()!;
            string refColumn = comboRefColumn.SelectedItem.ToString()!;
            string fkName = txtFkName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fkName))
            {
                fkName = $"fk_{_table}_{localColumn}";
                if (fkName.Length > 64) fkName = fkName.Substring(0, 64);
            }

            if (fkName.Contains('`') || fkName.Contains(';')
                || fkName.Contains(' ') || fkName.Contains('\''))
            {
                MessageBox.Show("Имя FK не должно содержать ` ; пробелы и кавычки.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string onDelete = comboOnDelete.SelectedItem?.ToString() ?? "RESTRICT";
            string onUpdate = comboOnUpdate.SelectedItem?.ToString() ?? "RESTRICT";

            string sql =
                $"ALTER TABLE `{_table}`\n" +
                $"  ADD CONSTRAINT `{fkName}`\n" +
                $"  FOREIGN KEY (`{localColumn}`)\n" +
                $"  REFERENCES `{refTable}` (`{refColumn}`)\n" +
                $"  ON DELETE {onDelete}\n" +
                $"  ON UPDATE {onUpdate};";

            try
            {
                await DbHelper.ExecuteAsync(sql, _database);

                MessageBox.Show($"Внешний ключ `{fkName}` создан.",
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Не удалось создать внешний ключ.\n\nSQL:\n{sql}\n\nОшибка MySQL:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // заполняет комбобокс колонками указанной таблицы
        private async Task FillComboWithColumnsAsync(ComboBox combo, string table)
        {
            var describe = await DbHelper.QueryAsync($"DESCRIBE `{table}`", _database);
            combo.Items.Clear();
            foreach (DataRow row in describe.Rows)
                combo.Items.Add(row["Field"].ToString());
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }
    }
}