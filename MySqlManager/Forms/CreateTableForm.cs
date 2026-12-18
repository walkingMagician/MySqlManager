using MySql.Data.MySqlClient;
using MySqlManager.Db;
using System.Text;

namespace MySqlManager.Forms
{
    public partial class CreateTableForm : Form
    {
        private readonly string _database;

        public CreateTableForm()
        {
            InitializeComponent();
            _database = "";
            gridColumns.DataError += (s, e) => e.ThrowException = false;
        }

        public CreateTableForm(string database)
        {
            InitializeComponent();
            _database = database;
            Text = $"Создание таблицы в `{database}`";
            gridColumns.DataError += (s, e) => e.ThrowException = false;
        }

        // кнопка добавления колонки
        private void btnAddColumn_Click(object sender, EventArgs e)
        {
            gridColumns.Rows.Add();
        }

        // кнопка удаления колонки
        private void btnRemoveColumn_Click(object sender, EventArgs e)
        {
            if (gridColumns.CurrentRow == null) return;

            if (gridColumns.CurrentRow.IsNewRow) return;

            gridColumns.Rows.Remove(gridColumns.CurrentRow);
        }

        // кнопка создания и выполнения sql create table
        private async void btnCreate_Click(object sender, EventArgs e)
        {
            string tableName = txtTableName.Text.Trim();

            if (string.IsNullOrWhiteSpace(tableName))
            {
                MessageBox.Show("Введите имя таблицы.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTableName.Focus();
                return;
            }

            if (tableName.Contains('`') || tableName.Contains(';') || tableName.Contains(' '))
            {
                MessageBox.Show("Имя таблицы не должно содержать ` ; и пробелы.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var columnDefinitions = new List<string>();
            var primaryKeys = new List<string>();

            foreach (DataGridViewRow row in gridColumns.Rows)
            {
                if (row.IsNewRow) continue;

                string colName = row.Cells["colName"].Value?.ToString()?.Trim() ?? "";
                if (string.IsNullOrWhiteSpace(colName)) continue;

                if (colName.Contains('`') || colName.Contains(';') || colName.Contains(' '))
                {
                    MessageBox.Show($"Недопустимое имя колонки: «{colName}».\n" +
                                    "Нельзя использовать ` ; и пробелы.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string type = row.Cells["colType"].Value?.ToString() ?? "INT";
                string length = row.Cells["colLength"].Value?.ToString()?.Trim() ?? "";
                bool notNull = row.Cells["colNotNull"].Value is true;
                bool isPk = row.Cells["colPk"].Value is true;
                bool isAi = row.Cells["colAi"].Value is true;
                string defValue = row.Cells["colDefault"].Value?.ToString()?.Trim() ?? "";

                var def = new StringBuilder();
                def.Append($"`{colName}` {type}");

                if (!string.IsNullOrEmpty(length))
                    def.Append($"({length})");

                if (notNull)
                    def.Append(" NOT NULL");

                if (isAi)
                    def.Append(" AUTO_INCREMENT");

                if (!string.IsNullOrEmpty(defValue))
                {
                    if (IsNumeric(defValue) || defValue.ToUpper() == "NULL"
                        || defValue.ToUpper() == "CURRENT_TIMESTAMP")
                    {
                        def.Append($" DEFAULT {defValue}");
                    }
                    else
                    {
                        def.Append($" DEFAULT '{defValue.Replace("'", "''")}'");
                    }
                }

                columnDefinitions.Add(def.ToString());

                if (isPk)
                    primaryKeys.Add($"`{colName}`");
            }

            if (columnDefinitions.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну колонку.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (primaryKeys.Count > 0)
            {
                columnDefinitions.Add($"PRIMARY KEY ({string.Join(", ", primaryKeys)})");
            }

            string sql =
                $"CREATE TABLE `{tableName}` (\n  " +
                string.Join(",\n  ", columnDefinitions) +
                "\n) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";

            try
            {
                await DbHelper.ExecuteAsync(sql, _database);
                MessageBox.Show($"Таблица `{tableName}` создана.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(
                    $"Не удалось создать таблицу.\n\n" +
                    $"SQL:\n{sql}\n\n" +
                    $"Ошибка MySQL:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // проверка строку на число
        private static bool IsNumeric(string s)
        {
            return double.TryParse(s, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out _);
        }
    }
}