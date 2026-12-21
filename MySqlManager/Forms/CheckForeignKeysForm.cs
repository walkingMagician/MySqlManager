using MySql.Data.MySqlClient;
using MySqlManager.Db;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MySqlManager.Forms
{
    public partial class CheckForeignKeysForm : Form
    {
        private readonly string _database;

        // текущий список результатов проверки (кнопка показать сироты)
        private List<ForeignKeyChecker.FkCheckResult> _results = new();

        // токен отмены проверки
        private CancellationTokenSource? _ctsCheck;

        // событие - нажали показать сироты > родительская форма откроет sql
        public event Action<string, string, string, string>? ShowOrphansRequested;

        public CheckForeignKeysForm()
        {
            InitializeComponent();
            _database = "";
        }

        public CheckForeignKeysForm(string database)
        {
            InitializeComponent();
            _database = database;
            Text = $"Проверка внешних ключей — `{database}`";
            lblFkInfo.Text = $"База: `{database}`";
        }

        // загрузка формы - настройка грида и автозапуск проверки
        private void CheckForeignKeysForm_Load(object sender, EventArgs e)
        {
            gridFk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            foreach (DataGridViewColumn col in gridFk.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;

            _ = RunCheckAsync();
        }

        // закрытие формы и отмена если идёт проверка
        private void CheckForeignKeysForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _ctsCheck?.Cancel();
        }

        // кнопка проверки
        private async void btnCheck_Click(object sender, EventArgs e)
        {
            await RunCheckAsync();
        }

        // запускает проверку всех fk в базе
        private async Task RunCheckAsync()
        {
            if (string.IsNullOrWhiteSpace(_database))
            {
                MessageBox.Show("Не выбрана база данных.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_ctsCheck != null)
            {
                MessageBox.Show("Проверка уже идёт. Дождитесь окончания.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnCheck.Enabled = false;
            btnShowOrphans.Enabled = false;
            _ctsCheck = new CancellationTokenSource();
            var token = _ctsCheck.Token;

            lblFkProgress.Text = "Получение списка FK...";
            gridFk.DataSource = null;
            _results.Clear();

            try
            {
                var fks = await ForeignKeyChecker.GetForeignKeysAsync(_database, token);

                if (fks.Count == 0)
                {
                    lblFkProgress.Text = "В этой базе нет внешних ключей.";
                    return;
                }

                lblFkProgress.Text = $"Проверка 0 из {fks.Count}...";

                var results = new List<ForeignKeyChecker.FkCheckResult>();

                for (int i = 0; i < fks.Count; i++)
                {
                    token.ThrowIfCancellationRequested();

                    var fk = fks[i];
                    long orphans = await ForeignKeyChecker.CountOrphansAsync(_database, fk, token);

                    results.Add(new ForeignKeyChecker.FkCheckResult(
                        fk.ConstraintName,
                        fk.Table,
                        fk.Column,
                        fk.RefTable,
                        fk.RefColumn,
                        orphans));

                    lblFkProgress.Text = $"Проверка {i + 1} из {fks.Count}...";
                    lblFkProgress.Refresh();
                }

                _results = results;
                BuildGrid(results);

                lblFkProgress.Text = $"Проверено: {fks.Count} FK. " +
                    $"Найдено с сиротами: {results.Count(r => r.OrphanCount > 0)}.";
            }
            catch (OperationCanceledException)
            {
                lblFkProgress.Text = "Проверка отменена.";
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка проверки:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblFkProgress.Text = "Ошибка.";
            }
            finally
            {
                _ctsCheck?.Dispose();
                _ctsCheck = null;
                btnCheck.Enabled = true;
            }
        }

        // строит таблицу результатов в гриде
        private void BuildGrid(List<ForeignKeyChecker.FkCheckResult> results)
        {
            var dt = new DataTable();
            dt.Columns.Add("Таблица");
            dt.Columns.Add("Колонка");
            dt.Columns.Add("Ссылается на");
            dt.Columns.Add("Сирот", typeof(long));
            dt.Columns.Add("FK имя");

            foreach (var r in results)
            {
                dt.Rows.Add(
                    r.Table,
                    r.Column,
                    $"{r.RefTable}.{r.RefColumn}",
                    r.OrphanCount,
                    r.ConstraintName);
            }

            gridFk.DataSource = dt;

            // красим строки с сиротами
            foreach (DataGridViewRow row in gridFk.Rows)
            {
                if (row.IsNewRow) continue;

                object? countObj = row.Cells["Сирот"].Value;
                if (countObj != null && Convert.ToInt64(countObj) > 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }

            gridFk.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridFk.Columns["Сирот"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            UpdateShowOrphansButton();
        }

        // обновляет доступность кнопки показать сироты
        private void UpdateShowOrphansButton()
        {
            bool hasSelection = gridFk.CurrentRow != null && gridFk.Rows.Count > 0;

            if (!hasSelection)
            {
                btnShowOrphans.Enabled = false;
                return;
            }

            object? countObj = gridFk.CurrentRow.Cells["Сирот"]?.Value;
            long count = 0;
            if (countObj != null && countObj != DBNull.Value)
                long.TryParse(countObj.ToString(), out count);

            btnShowOrphans.Enabled = count > 0;
        }

        // смена выбранной строки в гриде
        private void gridFk_SelectionChanged(object sender, EventArgs e)
        {
            UpdateShowOrphansButton();
        }

        // кнопка показать сироты
        private void btnShowOrphans_Click(object sender, EventArgs e)
        {
            if (gridFk.CurrentRow == null) return;

            string table = gridFk.CurrentRow.Cells["Таблица"]?.Value?.ToString() ?? "";
            string column = gridFk.CurrentRow.Cells["Колонка"]?.Value?.ToString() ?? "";
            string refCombined = gridFk.CurrentRow.Cells["Ссылается на"]?.Value?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(table) || string.IsNullOrWhiteSpace(column) ||
                string.IsNullOrWhiteSpace(refCombined))
                return;

            int dot = refCombined.IndexOf('.');
            if (dot <= 0) return;
            string refTable = refCombined.Substring(0, dot);
            string refColumn = refCombined.Substring(dot + 1);

            string sql =
                $"SELECT c.* \n" +
                $"FROM {_database}.`{table}` AS c \n" +
                $"LEFT JOIN {_database}.`{refTable}` AS p ON c.`{column}` = p.`{refColumn}` \n" +
                $"WHERE c.`{column}` IS NOT NULL AND p.`{refColumn}` IS NULL \n" +
                $"LIMIT 100;";

            ShowOrphansRequested?.Invoke(_database, sql, table, column);
            Close();
        }

        // кнопка закрыть
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}