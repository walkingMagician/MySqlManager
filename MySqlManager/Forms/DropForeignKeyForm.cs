using MySql.Data.MySqlClient;
using MySqlManager.Db;

namespace MySqlManager.Forms
{
    public partial class DropForeignKeyForm : Form
    {
        private readonly string _database;
        private readonly string _table;

        private Dictionary<string, string> _fks = new();

        public DropForeignKeyForm()
        {
            InitializeComponent();
            _database = "";
            _table = "";
        }

        public DropForeignKeyForm(string database, string table)
        {
            InitializeComponent();
            _database = database;
            _table = table;
            Text = $"Удаление внешнего ключа из `{database}`.`{table}`";
        }

        // загрузка списка fk
        private async void DropForeignKeyForm_Load(object sender, EventArgs e)
        {
            await LoadForeignKeysAsync();
        }

        // загрузка внеш ключей тб в список
        private async Task LoadForeignKeysAsync()
        {
            listFks.Items.Clear();
            _fks.Clear();

            string sql = @"
        SELECT CONSTRAINT_NAME, COLUMN_NAME,
               REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME
        FROM information_schema.KEY_COLUMN_USAGE
        WHERE TABLE_SCHEMA = @db
          AND TABLE_NAME = @tbl
          AND REFERENCED_TABLE_NAME IS NOT NULL
        ORDER BY CONSTRAINT_NAME";

            try
            {
                using var conn = await DbHelper.OpenConnectionAsync(_database);
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@db", _database);
                cmd.Parameters.AddWithValue("@tbl", _table);

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    string fkName = reader.GetString(0);
                    string column = reader.GetString(1);
                    string refTable = reader.GetString(2);
                    string refColumn = reader.GetString(3);

                    string display = $"{fkName}  ({column} → {refTable}.{refColumn})";
                    _fks[fkName] = display;
                    listFks.Items.Add(display);
                }

                if (listFks.Items.Count == 0)
                {
                    lblHint.Text = "У этой таблицы нет внешних ключей.";
                    btnDrop.Enabled = false;
                }
                else
                {
                    lblHint.Text = "(выберите FK из списка и нажмите «Удалить»)";
                    btnDrop.Enabled = true;
                    listFks.SelectedIndex = 0;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Не удалось получить список FK:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // кнопка удаления fk
        private async void btnDrop_Click(object sender, EventArgs e)
        {
            if (listFks.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите внешний ключ из списка.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? fkName = null;
            foreach (var kv in _fks)
            {
                if (kv.Value == listFks.SelectedItem?.ToString())
                {
                    fkName = kv.Key;
                    break;
                }
            }

            if (string.IsNullOrEmpty(fkName))
            {
                MessageBox.Show("Не удалось определить имя FK.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Удалить внешний ключ `{fkName}`?\n\n" +
                $"Таблица: `{_database}`.`{_table}`\n" +
                "Действие необратимо.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            string dropSql = $"ALTER TABLE `{_table}` DROP FOREIGN KEY `{fkName}`;";

            try
            {
                await DbHelper.ExecuteAsync(dropSql, _database);
                MessageBox.Show($"Внешний ключ `{fkName}` удалён.",
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Не удалось удалить FK.\n\nSQL:\n{dropSql}\n\nОшибка MySQL:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}