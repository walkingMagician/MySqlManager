using System.Data;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using MySqlManager.Db;


namespace MySqlManager.Forms
{
    public partial class MainForm : Form
    {
        // токен отмены загрузки данных и структуры
        private CancellationTokenSource? _ctsLoadData;

        // текущая команда sql и токен её отмены
        private MySqlCommand? _currentSqlCommand;
        private CancellationTokenSource? _ctsSql;
        private bool _sqlRunning;
        private int _currentConnectionId = -1;

        // пагинация и текущая таблица
        private const int PageSize = 100;
        private int _currentPage = 1;
        private int _totalRows = 0;
        private int _totalPages = 0;
        private string _currentDb = "";
        private string _currentTable = "";
        private string? _orderByCache;
        private string? _sortColumn = null;
        private bool _sortAscending = true;

        // база по умолчанию (из дерева)
        private string _defaultDatabase = "";

        // авто-лимит для select-запросов
        private const int AutoLimitValue = 500;

        // процессы
        private bool _suppressAutoRefreshEvent = false;
        private System.Windows.Forms.Timer? _processTimer;
        private bool _processLoading;
        private int _myConnectionId = -1;

        // тема
        private bool _darkTheme = false;



        public MainForm()
        {
            InitializeComponent();
        }

        // загрузка формы
        private async void MainForm_Load(object sender, EventArgs e)
        {
            LoadSqlHistoryToCombo();
            InitProcessContextMenu();

            ApplyTheme();
            ApplyFont();
            if (AppSettings.Current.ProcessAutoRefresh)
            {
                _suppressAutoRefreshEvent = true;
                chkProcessAuto.Checked = true;
                _suppressAutoRefreshEvent = false;
            }

            await LoadTreeAsync();
        }

        // загрузка списка бд
        private async Task LoadTreeAsync()
        {
            treeViewDb.Nodes.Clear();

            try
            {
                var databases = await DbHelper.GetDatabasesAsync();

                foreach (var db in databases)
                {
                    if (db == "information_schema" ||
                        db == "performance_schema" ||
                        db == "mysql" ||
                        db == "sys")
                        continue;

                    var dbNode = new TreeNode(db) { Tag = "db" };
                    dbNode.Nodes.Add(new TreeNode("...") { Tag = "placeholder" });
                    treeViewDb.Nodes.Add(dbNode);
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки баз:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // выбор узла и загрузка структуры и данныз
        private async void treeViewDb_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if ((string?)e.Node.Tag == "db")
            {
                _defaultDatabase = e.Node.Text;
                return;
            }
            if ((string?)e.Node.Tag != "table") return;

            string database = e.Node.Parent!.Text;
            string table = e.Node.Text;

            _defaultDatabase = database;

            ClearAllGrids();

            tabMain.SelectedTab = tabStructure;

            _ctsLoadData?.Cancel();
            _ctsLoadData?.Dispose();
            _ctsLoadData = new CancellationTokenSource();
            var token = _ctsLoadData.Token;

            try
            {
                var structureTask = LoadStructureAsync(database, table, token);
                var dataTask = LoadDataAsync(database, table, 1, token);

                await Task.WhenAll(structureTask, dataTask);
            }
            catch (OperationCanceledException)
            { }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки таблицы:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // разворачивание базы и загрузка списка таблиц
        private async void treeViewDb_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            var node = e.Node;

            if (node.Nodes.Count == 1 && (string?)node.Nodes[0].Tag == "placeholder")
            {
                node.Nodes.Clear();
                try
                {
                    var tables = await DbHelper.GetTablesAsync(node.Text);
                    foreach (var table in tables)
                        node.Nodes.Add(new TreeNode(table) { Tag = "table" });
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Ошибка загрузки таблиц:\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // выбор узла дерева contextMenu
        private void treeViewDb_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var node = treeViewDb.GetNodeAt(e.X, e.Y);
                if (node != null)
                {
                    treeViewDb.SelectedNode = node;
                }
            }
        }

        // работа с пунктами contextMenu
        private void contextMenuTree_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var selected = treeViewDb.SelectedNode;
            string? tag = selected?.Tag as string;

            menuCreateTable.Enabled = tag == "db" || tag == "table";

            menuDropTable.Enabled = tag == "table";
            menuAddFk.Enabled = tag == "table";
            menuDropFk.Enabled = tag == "table";
            menuCheckFk.Enabled = tag == "db" || tag == "table";

            menuRefresh.Enabled = true;
        }


        // загрузка структуры тб с кэшем
        private async Task LoadStructureAsync(string database, string table, CancellationToken ct = default)
        {
            if (SchemaCache.TryGet(database, table, out var cached) && cached != null)
            {
                gridStructure.DataSource = cached;
                return;
            }

            string sql = @"
        SELECT
            c.COLUMN_NAME      AS Field,
            c.COLUMN_TYPE      AS Type,
            c.IS_NULLABLE      AS IsNullable,
            c.COLUMN_KEY       AS ColKey,
            c.EXTRA            AS Extra,
            c.COLUMN_DEFAULT   AS DefaultValue,
            k.REFERENCED_TABLE_NAME  AS RefTable,
            k.REFERENCED_COLUMN_NAME AS RefColumn
        FROM information_schema.COLUMNS c
        LEFT JOIN information_schema.KEY_COLUMN_USAGE k
               ON k.TABLE_SCHEMA = c.TABLE_SCHEMA
              AND k.TABLE_NAME   = c.TABLE_NAME
              AND k.COLUMN_NAME  = c.COLUMN_NAME
              AND k.REFERENCED_TABLE_NAME IS NOT NULL
        WHERE c.TABLE_SCHEMA = @db AND c.TABLE_NAME = @tbl
        ORDER BY c.ORDINAL_POSITION;";

            DataTable raw;
            try
            {
                using var conn = await DbHelper.OpenConnectionAsync(database, ct);
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@db", database);
                cmd.Parameters.AddWithValue("@tbl", table);

                using var adapter = new MySqlDataAdapter(cmd);
                raw = new DataTable();

                await Task.Run(() => adapter.Fill(raw), ct);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки структуры:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ct.ThrowIfCancellationRequested();

            var result = new DataTable();
            result.Columns.Add("Колонка");
            result.Columns.Add("Тип");
            result.Columns.Add("Длина");
            result.Columns.Add("NOT NULL");
            result.Columns.Add("Pri Key");
            result.Columns.Add("Auto Inc");
            result.Columns.Add("DEFAULT");
            result.Columns.Add("Ссылается на");

            foreach (DataRow row in raw.Rows)
            {
                string field = row["Field"].ToString()!;
                string fullType = row["Type"].ToString()!;

                string baseType = fullType;
                string length = "";
                int parenIndex = fullType.IndexOf('(');
                if (parenIndex > 0)
                {
                    baseType = fullType.Substring(0, parenIndex);
                    length = fullType.Substring(parenIndex + 1).TrimEnd(')');
                }

                string notNull = row["IsNullable"].ToString() == "NO" ? "да" : "";
                string pk = row["ColKey"].ToString() == "PRI" ? "да" : "";

                string extra = row["Extra"].ToString() ?? "";
                string ai = extra.Contains("auto_increment") ? "да" : "";

                string def = row["DefaultValue"] == DBNull.Value
                    ? ""
                    : row["DefaultValue"].ToString() ?? "";

                string fk = row["RefTable"] == DBNull.Value
                    ? ""
                    : $"{row["RefTable"]}.{row["RefColumn"]}";

                result.Rows.Add(field, baseType, length, notNull, pk, ai, def, fk);
            }

            SchemaCache.Set(database, table, result);
            gridStructure.DataSource = result;
        }


        // загрузка данных тб + пагинация
        private async Task LoadDataAsync(string database, string table, int page = 1, CancellationToken ct = default, bool forceRecount = false)
        {
            bool tableChanged = database != _currentDb || table != _currentTable;

            if (tableChanged || forceRecount)
            {
                if (tableChanged)
                {
                    _currentDb = database;
                    _currentTable = table;
                    _currentPage = 1;
                    page = 1;
                    _orderByCache = null;

                    txtFilter.Text = "";
                    ApplyGridFilter();
                }

                try
                {
                    var countTable = await DbHelper.QueryAsync(
                        $"SELECT COUNT(*) AS c FROM `{table}`", database, ct);
                    _totalRows = Convert.ToInt32(countTable.Rows[0]["c"]);
                    _totalPages = (int)Math.Ceiling(_totalRows / (double)PageSize);
                    if (_totalPages == 0) _totalPages = 1;
                }
                catch (OperationCanceledException) { return; }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Ошибка подсчёта строк:\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdatePaginationUi();
                    return;
                }
            }

            if (page < 1) page = 1;
            if (page > _totalPages) page = _totalPages;
            _currentPage = page;

            int offset = (_currentPage - 1) * PageSize;

            try
            {
                string orderBy = await GetOrderByAsync(database, table, ct);

                var data = await DbHelper.QueryAsync(
                    $"SELECT * FROM `{table}`{orderBy} LIMIT {PageSize} OFFSET {offset}",
                    database, ct);

                ct.ThrowIfCancellationRequested();

                gridData.DataSource = data;
                foreach (DataGridViewColumn col in gridData.Columns)
                    col.SortMode = DataGridViewColumnSortMode.Programmatic;
                UpdatePaginationUi();
                UpdateSortGlyphs();

                ApplyGridFilter();
            }
            catch (OperationCanceledException)
            { }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка загрузки данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // формирование order by для запроса
        private async Task<string> GetOrderByAsync(string database, string table, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(_sortColumn))
            {
                string dir = _sortAscending ? "ASC" : "DESC";
                return $" ORDER BY `{_sortColumn}` {dir}";
            }

            var pk = await DbHelper.QueryAsync(
                $"SHOW KEYS FROM `{table}` WHERE Key_name = 'PRIMARY'", database, ct);

            if (pk.Rows.Count == 0) return "";

            var cols = pk.Rows.Cast<DataRow>().Select(r => $"`{r["Column_name"]}`");
            return " ORDER BY " + string.Join(", ", cols);
        }

        // обновления ui пагинации
        private void UpdatePaginationUi()
        {
            if (_totalRows == 0)
            {
                lblPageInfo.Text = "Нет данных";
                lblTotalRows.Text = "Всего строк: 0";
                btnPrevPage.Enabled = false;
                btnNextPage.Enabled = false;
                btnGoToPage.Enabled = false;
                txtPageNumber.Text = "";
                txtPageNumber.Enabled = false;
                return;
            }

            lblPageInfo.Text = $"Страница {_currentPage} из {_totalPages}";
            lblTotalRows.Text = $"Всего строк: {_totalRows:N0}";

            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;
            btnGoToPage.Enabled = true;
            txtPageNumber.Enabled = true;
            txtPageNumber.Text = _currentPage.ToString();
        }

        // переход на странницу по введенному номеру 
        private async Task GoToPageAsync()
        {
            if (_totalPages == 0) return;

            string input = txtPageNumber.Text.Trim();
            if (!int.TryParse(input, out int page))
            {
                MessageBox.Show("Введите число — номер страницы.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (page < 1) page = 1;
            if (page > _totalPages) page = _totalPages;

            await LoadDataAsync(_currentDb, _currentTable, page);
        }

        // очищения и сброс всего grid 
        private void ClearAllGrids()
        {
            gridStructure.DataSource = null;
            gridData.DataSource = null;

            _currentDb = "";
            _currentTable = "";
            _currentPage = 1;
            _totalRows = 0;
            _totalPages = 0;
            _orderByCache = null;
            gridSqlResult.DataSource = null;

            lblPageInfo.Text = "Страница — из —";
            lblTotalRows.Text = "Всего строк: —";
            txtPageNumber.Text = "";
            btnPrevPage.Enabled = false;
            btnNextPage.Enabled = false;
            btnGoToPage.Enabled = false;
            txtPageNumber.Enabled = false;

            _sortColumn = null;
            _sortAscending = true;
        }

        // обновление стрелок в сортировке
        private void UpdateSortGlyphs()
        {
            foreach (DataGridViewColumn col in gridData.Columns)
                col.HeaderCell.SortGlyphDirection = SortOrder.None;

            if (string.IsNullOrWhiteSpace(_sortColumn)) return;

            foreach (DataGridViewColumn col in gridData.Columns)
            {
                if (col.DataPropertyName == _sortColumn)
                {
                    col.HeaderCell.SortGlyphDirection =
                        _sortAscending ? SortOrder.Ascending : SortOrder.Descending;
                    break;
                }
            }
        }

        // сортировка по заголовку колонки
        private async void gridData_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0) return;

            if (string.IsNullOrWhiteSpace(_currentDb) || string.IsNullOrWhiteSpace(_currentTable))
                return;

            string columnName = gridData.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(columnName)) return;

            if (_sortColumn == columnName)
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _sortColumn = columnName;
                _sortAscending = true;
            }

            await LoadDataAsync(_currentDb, _currentTable, 1);
        }



        // предыдущая страница
        private async void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
                await LoadDataAsync(_currentDb, _currentTable, _currentPage - 1);
        }

        // следующая страница
        private async void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
                await LoadDataAsync(_currentDb, _currentTable, _currentPage + 1);
        }

        // перейти на страницу
        private async void btnGoToPage_Click(object sender, EventArgs e) => await GoToPageAsync();

        // переход по enter
        private async void txtPageNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await GoToPageAsync();
            }
        }


        // sql-вкладка 
        // выполнить sql
        private async void btnRunSql_Click(object sender, EventArgs e) => await RunSqlAsync();

        // выполнить по ctrl+enter или f5 в поле sql
        private async void textSql_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.Enter) || e.KeyCode == Keys.F5)
            {
                e.SuppressKeyPress = true;
                await RunSqlAsync();
            }
        }

        // отмена запроса во время выполнения - esc
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && _sqlRunning)
            {
                e.SuppressKeyPress = true;
                btnCancelSql_Click(sender, EventArgs.Empty);
            }
        }

        // выполнения sql запроса
        private async Task RunSqlAsync()
        {
            string sql = textSql.Text.Trim();

            if (string.IsNullOrWhiteSpace(sql))
            {
                MessageBox.Show("Введите SQL-запрос.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            sql = sql.TrimEnd(';', ' ', '\t', '\r', '\n');
            string originalSql = sql;
            sql = ApplyAutoLimit(sql);

            if (_sqlRunning)
            {
                MessageBox.Show("Запрос уже выполняется. Дождитесь окончания или нажмите «Остановить».",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _sqlRunning = true;
            _ctsSql = new CancellationTokenSource();
            var token = _ctsSql.Token;

            btnRunSql.Enabled = false;
            btnExplain.Enabled = false;
            btnExplainAnalyze.Enabled = false;
            btnCancelSql.Enabled = true;

            ClearSqlStatus();

            try
            {
                string? database = null;
                if (!sql.Contains('.'))
                {
                    database = string.IsNullOrWhiteSpace(_currentDb) ? _defaultDatabase : _currentDb;
                }

                using var conn = await DbHelper.OpenConnectionAsync(database, token);

                if (!string.IsNullOrWhiteSpace(database))
                {
                    using var useCmd = new MySqlCommand($"USE `{database}`;", conn);
                    await useCmd.ExecuteNonQueryAsync(token);
                }

                using (var idCmd = new MySqlCommand("SELECT CONNECTION_ID();", conn))
                {
                    _currentConnectionId = Convert.ToInt32(await idCmd.ExecuteScalarAsync(token));
                }

                using var cmd = new MySqlCommand(sql, conn);
                _currentSqlCommand = cmd;

                var sw = System.Diagnostics.Stopwatch.StartNew();

                using var reader = await cmd.ExecuteReaderAsync(token);

                if (reader.FieldCount > 0)
                {
                    var table = new DataTable();
                    table.Load(reader);
                    sw.Stop();

                    gridSqlResult.DataSource = table;
                    tabMain.SelectedTab = tabSql;

                    SetSqlStatus(
                        $"Выполнено за {FormatDuration(sw.Elapsed)}, строк: {table.Rows.Count}",
                        sw.Elapsed);
                }
                else
                {
                    gridSqlResult.DataSource = null;
                    int affected = reader.RecordsAffected;
                    sw.Stop();

                    SetSqlStatus(
                        $"Выполнено за {FormatDuration(sw.Elapsed)}, затронуто строк: {affected}",
                        sw.Elapsed);

                    MessageBox.Show($"Запрос выполнен.\nЗатронуто строк: {affected}",
                        "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    string firstWord = GetFirstWord(sql).ToUpperInvariant();

                    bool isDdl = firstWord == "CREATE" || firstWord == "DROP"
                              || firstWord == "ALTER" || firstWord == "RENAME"
                              || firstWord == "TRUNCATE";

                    bool isDml = firstWord == "INSERT" || firstWord == "UPDATE"
                              || firstWord == "DELETE" || firstWord == "REPLACE"
                              || firstWord == "LOAD";

                    if (isDdl)
                    {
                        SchemaCache.Clear();
                        await LoadTreeAsync();

                        if (!string.IsNullOrWhiteSpace(_currentDb) && !string.IsNullOrWhiteSpace(_currentTable))
                        {
                            bool exists = await DbHelper.TableExistsAsync(_currentDb, _currentTable);

                            if (exists)
                            {
                                await LoadStructureAsync(_currentDb, _currentTable);
                                await LoadDataAsync(_currentDb, _currentTable, _currentPage, forceRecount: true);
                            }
                            else
                            {
                                ClearAllGrids();
                                _defaultDatabase = _currentDb;
                            }
                        }
                    }
                    else if (isDml)
                    {
                        if (!string.IsNullOrWhiteSpace(_currentDb) && !string.IsNullOrWhiteSpace(_currentTable))
                        {
                            await LoadDataAsync(_currentDb, _currentTable, _currentPage, forceRecount: true);
                        }
                    }
                }

                SqlHistory.Add(originalSql);
                LoadSqlHistoryToCombo();
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Выполнение запроса отменено.",
                    "Отменено", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1317 || ex.Number == 1053)
                {
                    MessageBox.Show("Выполнение запроса отменено (сервер прервал запрос).",
                        "Отменено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (ex.Number == 1046)
                {
                    MessageBox.Show(
                        "Не выбрана база данных!\n\n" +
                        "Вы либо не указали базу в самом запросе (например, `book_shop`.`books`), " +
                        "либо не кликнули по таблице в дереве слева, чтобы программа поняла, " +
                        "в какой базе выполнять запрос.\n\n" +
                        "Пожалуйста, кликните по нужной таблице в дереве слева и попробуйте снова.",
                        "База данных не выбрана", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Ошибка выполнения запроса:\n\n{ex.Message}",
                        "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _sqlRunning = false;
                _currentSqlCommand = null;
                _currentConnectionId = -1;
                _ctsSql?.Dispose();
                _ctsSql = null;

                btnRunSql.Enabled = true;
                btnExplain.Enabled = true;
                btnExplainAnalyze.Enabled = true;
                btnCancelSql.Enabled = false;
            }
        }

        // отмена запроса через kill query
        private async void btnCancelSql_Click(object sender, EventArgs e)
        {
            if (!_sqlRunning) return;

            btnCancelSql.Enabled = false;

            int connId = _currentConnectionId;

            _ctsSql?.Cancel();

            if (connId > 0)
            {
                try
                {
                    using var killConn = await DbHelper.OpenConnectionAsync();
                    using var killCmd = new MySqlCommand($"KILL QUERY {connId};", killConn);
                    await killCmd.ExecuteNonQueryAsync();
                }
                catch
                {
                }
            }

            try
            {
                _currentSqlCommand?.Cancel();
            }
            catch { }
        }

        // объяснять - explain
        // выполнение explain analyze
        private async void btnExplainAnalyze_Click(object sender, EventArgs e)
        {
            await RunExplainAsync(analyze: true);
        }

        // общий для explain или explain analyze
        private async Task RunExplainAsync(bool analyze)
        {
            string sql = textSql.Text.Trim();

            if (string.IsNullOrWhiteSpace(sql))
            {
                MessageBox.Show("Введите SQL-запрос.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            sql = sql.TrimEnd(';', ' ', '\t', '\r', '\n');

            if (analyze)
            {
                string firstWord = GetFirstWord(sql);
                bool isSelectLike =
                    firstWord.Equals("SELECT", StringComparison.OrdinalIgnoreCase) ||
                    firstWord.Equals("WITH", StringComparison.OrdinalIgnoreCase) ||
                    firstWord.Equals("TABLE", StringComparison.OrdinalIgnoreCase);

                if (!isSelectLike)
                {
                    MessageBox.Show(
                        "EXPLAIN ANALYZE реально выполняет запрос, поэтому разрешён " +
                        "только для SELECT / WITH / TABLE.\n\n" +
                        "Для INSERT / UPDATE / DELETE используйте обычный EXPLAIN.",
                        "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string explainSql = (analyze ? "EXPLAIN ANALYZE " : "EXPLAIN ") + sql;

            btnExplain.Enabled = false;
            btnExplainAnalyze.Enabled = false;
            btnRunSql.Enabled = false;

            ClearSqlStatus();

            try
            {
                string database = ExtractDatabaseFromQuery(sql);

                if (string.IsNullOrWhiteSpace(database))
                {
                    database = string.IsNullOrWhiteSpace(_currentDb) ? _defaultDatabase : _currentDb;
                }

                string? dbToConnect = string.IsNullOrWhiteSpace(database) ? null : database;

                using var conn = await DbHelper.OpenConnectionAsync(dbToConnect);

                if (!string.IsNullOrWhiteSpace(database))
                {
                    using var useCmd = new MySqlCommand($"USE `{database}`;", conn);
                    await useCmd.ExecuteNonQueryAsync();
                }

                using var cmd = new MySqlCommand(explainSql, conn);

                var sw = System.Diagnostics.Stopwatch.StartNew();

                var table = new DataTable();
                using var adapter = new MySqlDataAdapter(cmd);
                await Task.Run(() => adapter.Fill(table));

                sw.Stop();

                gridSqlResult.DataSource = table;
                tabMain.SelectedTab = tabSql;

                string label = analyze ? "EXPLAIN ANALYZE" : "EXPLAIN";
                SetSqlStatus(
                    $"{label} выполнен за {FormatDuration(sw.Elapsed)}, строк в плане: {table.Rows.Count}",
                    sw.Elapsed);

                SqlHistory.Add(sql);
                LoadSqlHistoryToCombo();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1046)
                {
                    MessageBox.Show(
                        "Не выбрана база данных!\n\n" +
                        "Вы либо не указали базу в самом запросе (например, `book_shop`.`books`), " +
                        "либо не кликнули по таблице (или базе) в дереве слева, чтобы программа поняла, " +
                        "в какой базе выполнять запрос.\n\n" +
                        "Пожалуйста, кликните по нужной таблице в дереве слева и попробуйте снова.",
                        "База данных не выбрана", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        $"Не удалось выполнить EXPLAIN.\n\n" +
                        $"SQL:\n{explainSql}\n\n" +
                        $"Ошибка MySQL ({ex.Number}):\n{ex.Message}",
                        "Ошибка SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnExplain.Enabled = true;
                btnExplainAnalyze.Enabled = true;
                btnRunSql.Enabled = true;
            }
        }

        // возвращает первое слово запроса пропуская комментарии и пробелы
        private static string GetFirstWord(string sql)
        {
            int i = 0;
            int n = sql.Length;

            while (i < n)
            {
                if (char.IsWhiteSpace(sql[i])) { i++; continue; }

                if (i + 1 < n && sql[i] == '-' && sql[i + 1] == '-')
                {
                    while (i < n && sql[i] != '\n') i++;
                    continue;
                }

                if (i + 1 < n && sql[i] == '/' && sql[i + 1] == '*')
                {
                    i += 2;
                    while (i + 1 < n && !(sql[i] == '*' && sql[i + 1] == '/')) i++;
                    i += 2;
                    continue;
                }

                int start = i;
                while (i < n && (char.IsLetterOrDigit(sql[i]) || sql[i] == '_')) i++;
                return sql.Substring(start, i - start);
            }

            return "";
        }

        // извлекает имя базы из запроса типа `db`.`table`
        private static string ExtractDatabaseFromQuery(string sql)
        {
            int dotIndex = sql.IndexOf('.');
            if (dotIndex <= 0) return "";

            int endIndex = dotIndex - 1;
            if (endIndex < 0) return "";

            char quoteChar = '`';
            int startIndex = sql.LastIndexOf(quoteChar, endIndex);

            if (startIndex == -1)
            {
                startIndex = sql.LastIndexOf(' ', endIndex);
                if (startIndex == -1) startIndex = 0;
                else startIndex++;
            }
            else
            {
                startIndex++;
            }

            if (endIndex >= startIndex)
            {
                return sql.Substring(startIndex, endIndex - startIndex + 1).Trim('`', ' ', '\r', '\n', '\t');
            }

            return "";
        }

        // авто-лимит к select запросам
        private static string ApplyAutoLimit(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql)) return sql;

            string trimmed = sql.Trim().TrimEnd(';', ' ', '\t', '\r', '\n');
            string firstWord = GetFirstWord(trimmed);

            bool isSelectLike =
                firstWord.Equals("SELECT", StringComparison.OrdinalIgnoreCase) ||
                firstWord.Equals("WITH", StringComparison.OrdinalIgnoreCase) ||
                firstWord.Equals("TABLE", StringComparison.OrdinalIgnoreCase);

            if (!isSelectLike) return sql;

            if (System.Text.RegularExpressions.Regex.IsMatch(
                    trimmed,
                    @"\bLIMIT\b",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            {
                return sql;
            }

            return trimmed + $" LIMIT {AutoLimitValue}";
        }

        // форматирует длительность
        private static string FormatDuration(TimeSpan ts)
        {
            if (ts.TotalMilliseconds < 1000)
                return $"{ts.TotalMilliseconds:0} мс";
            return $"{ts.TotalSeconds:0.00} с";
        }

        // обновление статус-строки sql вкладки
        private void SetSqlStatus(string text, TimeSpan duration)
        {
            lblSqlStatus.Text = text;

            if (duration.TotalMilliseconds < 100)
                lblSqlStatus.ForeColor = Color.DarkGreen;
            else if (duration.TotalMilliseconds < 1000)
                lblSqlStatus.ForeColor = Color.DarkOrange;
            else
                lblSqlStatus.ForeColor = Color.DarkRed;
        }

        // очищает статус-строку sql-вкладки
        private void ClearSqlStatus()
        {
            lblSqlStatus.Text = "";
            lblSqlStatus.ForeColor = SystemColors.ControlText;
        }


        // загрузка sql истории
        private void LoadSqlHistoryToCombo()
        {
            comboSqlHistory.Items.Clear();
            for (int i = SqlHistory.Items.Count - 1; i >= 0; i--)
            {
                comboSqlHistory.Items.Add(SqlHistory.Items[i]);
            }
            comboSqlHistory.SelectedIndex = -1;
        }

        // выбор запроса из истории
        private void comboSqlHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboSqlHistory.SelectedItem is string sql)
            {
                textSql.Text = sql;
                textSql.SelectionStart = textSql.Text.Length;
                textSql.SelectionLength = 0;
                textSql.Focus();
            }
        }
       

        // обновляет - очистка и перезагрузка дерева
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            SchemaCache.Clear();
            await LoadTreeAsync();
        }

        // создать бд
        private async void btnCreateDb_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите имя новой базы данных:", "Создание базы данных", "");

            if (string.IsNullOrWhiteSpace(name)) return;

            if (name.Contains('`') || name.Contains(';'))
            {
                MessageBox.Show("Имя базы не должно содержать ` или ;",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await DbHelper.ExecuteAsync(
                    $"CREATE DATABASE `{name}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;");
                SchemaCache.Clear();
                MessageBox.Show($"База `{name}` создана.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadTreeAsync();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка создания БД:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // удалить бд
        private async void btnDropDb_Click(object sender, EventArgs e)
        {
            var selected = treeViewDb.SelectedNode;
            if (selected == null)
            {
                MessageBox.Show("Выберите базу данных в дереве.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? dbName = null;
            if ((string?)selected.Tag == "db") dbName = selected.Text;
            else if ((string?)selected.Tag == "table") dbName = selected.Parent?.Text;

            if (string.IsNullOrEmpty(dbName))
            {
                MessageBox.Show("Не удалось определить базу. Выберите базу или таблицу внутри неё.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Удалить базу данных `{dbName}`?\n\nЭто действие НЕОБРАТИМО.\nВсе таблицы и данные будут потеряны!",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                await DbHelper.ExecuteAsync($"DROP DATABASE `{dbName}`;");
                SchemaCache.Clear();
                MessageBox.Show($"База `{dbName}` удалена.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadTreeAsync();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка удаления БД:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // отключиться
        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Отключиться от текущей базы данных?\n\n" +
                "Все открытые данные будут закрыты, а вы вернётесь к форме подключения.",
                "Отключение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            this.Close();
        }


        // обновить дерево - контекстное меню
        private async void menuRefresh_Click(object sender, EventArgs e)
        {
            SchemaCache.Clear();
            await LoadTreeAsync();
        }

        // удалить таблицу - контекстное меню
        private async void menuDropTable_Click(object sender, EventArgs e)
        {
            var selected = treeViewDb.SelectedNode;
            if (selected == null || (string?)selected.Tag != "table")
            {
                MessageBox.Show("Выберите таблицу для удаления.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string database = selected.Parent!.Text;
            string table = selected.Text;

            var confirm = MessageBox.Show(
                $"Удалить таблицу `{database}`.`{table}`?\n\nЭто действие НЕОБРАТИМО.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                await DbHelper.ExecuteAsync($"DROP TABLE `{table}`;", database);
                SchemaCache.Remove(database, table);
                selected.Remove();
                MessageBox.Show($"Таблица `{table}` удалена.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Ошибка удаления таблицы:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // создать таблицу - контекстное меню
        private async void menuCreateTable_Click(object sender, EventArgs e)
        {
            var selected = treeViewDb.SelectedNode;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите базу данных.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? database = null;
            if ((string?)selected.Tag == "db")
                database = selected.Text;
            else if ((string?)selected.Tag == "table")
                database = selected.Parent?.Text;

            if (string.IsNullOrEmpty(database))
            {
                MessageBox.Show("Выберите базу данных или таблицу внутри неё.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new CreateTableForm(database);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SchemaCache.Clear();
                await LoadTreeAsync();
            }
        }

        // добавить fk - контекстное меню
        private async void menuAddFk_Click(object sender, EventArgs e)
        {
            var selected = treeViewDb.SelectedNode;
            if (selected == null || (string?)selected.Tag != "table")
            {
                MessageBox.Show("Выберите таблицу в дереве.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string database = selected.Parent!.Text;
            string table = selected.Text;

            using var form = new CreateForeignKeyForm(database, table);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SchemaCache.Clear();
                await LoadStructureAsync(database, table);
                tabMain.SelectedTab = tabStructure;
            }
        }

        // удалить fk - контекстное меню
        private async void menuDropFk_Click(object sender, EventArgs e)
        {
            var selected = treeViewDb.SelectedNode;
            if (selected == null || (string?)selected.Tag != "table")
            {
                MessageBox.Show("Выберите таблицу в дереве.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string database = selected.Parent!.Text;
            string table = selected.Text;

            using var form = new DropForeignKeyForm(database, table);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SchemaCache.Clear();
                await LoadStructureAsync(database, table);
                tabMain.SelectedTab = tabStructure;
            }
        }

        // проверить fk - контекстное меню
        private void menuCheckFk_Click(object sender, EventArgs e)
        {
            var selected = treeViewDb.SelectedNode;
            if (selected == null)
            {
                MessageBox.Show("Выберите базу или таблицу в дереве.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? database = null;
            if ((string?)selected.Tag == "db")
                database = selected.Text;
            else if ((string?)selected.Tag == "table")
                database = selected.Parent?.Text;

            if (string.IsNullOrEmpty(database))
            {
                MessageBox.Show("Не удалось определить базу данных.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new CheckForeignKeysForm(database);

            form.ShowOrphansRequested += async (db, sql, table, column) =>
            {
                textSql.Text = sql;
                tabMain.SelectedTab = tabSql;
                _ = RunSqlAsync();
            };

            form.ShowDialog(this);
        }


        // контекстное меню грида
        private void contextMenuGrid_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool hasData = gridData.DataSource is DataTable
                        || gridData.DataSource is DataView;

            if (gridData.CurrentRow == null || gridData.Rows.Count == 0 || !hasData)
            {
                menuGridCopyCell.Enabled = false;
                menuGridCopyRow.Enabled = false;
                menuGridCopyInsert.Enabled = false;
                menuGridCopyWhere.Enabled = false;
                return;
            }

            menuGridCopyCell.Enabled = gridData.CurrentCell != null;
            menuGridCopyInsert.Enabled = !string.IsNullOrWhiteSpace(_currentTable);
            menuGridCopyWhere.Enabled = !string.IsNullOrWhiteSpace(_currentTable);
            menuGridCopyRow.Enabled = true;
        }

        // копировать значение ячейки
        private void menuGridCopyCell_Click(object sender, EventArgs e)
        {
            if (gridData.CurrentCell == null) return;

            object? value = gridData.CurrentCell.Value;
            string text = FormatValueForCopy(value);

            CopyToClipboard(text);
        }

        // копировать строки
        private void menuGridCopyRow_Click(object sender, EventArgs e)
        {
            if (gridData.CurrentRow == null) return;

            var values = new List<string>();
            foreach (DataGridViewCell cell in gridData.CurrentRow.Cells)
            {
                values.Add(FormatValueForCopy(cell.Value));
            }

            CopyToClipboard(string.Join("\t", values));
        }

        // копировать строку как insert
        private void menuGridCopyInsert_Click(object sender, EventArgs e)
        {
            if (gridData.CurrentRow == null) return;
            if (string.IsNullOrWhiteSpace(_currentTable)) return;

            var columns = new List<string>();
            var values = new List<string>();

            foreach (DataGridViewCell cell in gridData.CurrentRow.Cells)
            {
                string columnName = gridData.Columns[cell.ColumnIndex].DataPropertyName;

                columns.Add($"`{columnName}`");
                values.Add(FormatSqlLiteral(cell.Value));
            }

            string insertSql =
                $"INSERT INTO `{_currentTable}` ({string.Join(", ", columns)})\n" +
                $"VALUES ({string.Join(", ", values)});";

            CopyToClipboard(insertSql);
        }

        // копировать как where
        private void menuGridCopyWhere_Click(object sender, EventArgs e)
        {
            if (gridData.CurrentRow == null) return;

            var conditions = new List<string>();

            foreach (DataGridViewCell cell in gridData.CurrentRow.Cells)
            {
                string columnName = gridData.Columns[cell.ColumnIndex].DataPropertyName;

                if (cell.Value == null || cell.Value == DBNull.Value)
                {
                    conditions.Add($"`{columnName}` IS NULL");
                }
                else
                {
                    conditions.Add($"`{columnName}` = {FormatSqlLiteral(cell.Value)}");
                }
            }

            string whereSql = "WHERE " + string.Join(" AND ", conditions);
            CopyToClipboard(whereSql);
        }

        // копировать текст в буфер обмена
        private static void CopyToClipboard(string text)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                    Clipboard.Clear();
                else
                    Clipboard.SetText(text);
            }
            catch
            {
                MessageBox.Show("Не удалось скопировать в буфер обмена. Попробуйте ещё раз.",
                    "Буфер обмена", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // значение как строка для обычного копирования
        private static string FormatValueForCopy(object? value)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is byte[] bytes) return $"(BLOB, {bytes.Length} байт)";
            return value.ToString() ?? "";
        }

        // значение как sql литерал
        private static string FormatSqlLiteral(object? value)
        {
            if (value == null || value == DBNull.Value)
                return "NULL";

            if (value is byte[] bytes)
            {
                return "0x" + Convert.ToHexString(bytes);
            }

            if (value is sbyte || value is byte || value is short || value is ushort
                || value is int || value is uint || value is long || value is ulong
                || value is float || value is double || value is decimal)
            {
                return Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "NULL";
            }

            if (value is DateTime dt)
                return $"'{dt:yyyy-MM-dd HH:mm:ss}'";

            if (value is DateOnly d)
                return $"'{d:yyyy-MM-dd}'";

            if (value is TimeSpan ts)
                return $"'{ts:hh\\:mm\\:ss}'";

            string s = value.ToString() ?? "";
            s = s.Replace("\\", "\\\\").Replace("'", "''");
            return $"'{s}'";
        }


        // применение фильтра
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            ApplyGridFilter();
        }

        // очистить фильтр
        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtFilter.Text = "";
        }

        // применение фильтра клиента к grid
        private void ApplyGridFilter()
        {
            if (gridData.DataSource == null)
                return;

            DataView view;
            if (gridData.DataSource is DataView existingView)
            {
                view = existingView;
            }
            else if (gridData.DataSource is DataTable dt)
            {
                view = dt.DefaultView;
                gridData.DataSource = view;
            }
            else
            {
                return;
            }

            string filter = txtFilter.Text.Trim();

            if (string.IsNullOrEmpty(filter))
            {
                view.RowFilter = "";
                return;
            }

            string escaped = EscapeRowFilter(filter);

            var conditions = new List<string>();
            foreach (DataColumn col in view.Table.Columns)
            {
                conditions.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{escaped}%'");
            }

            try
            {
                view.RowFilter = string.Join(" OR ", conditions);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтра:\n{ex.Message}",
                    "Фильтр", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                view.RowFilter = "";
            }
        }

        // экранирование строки для rowfilter
        private static string EscapeRowFilter(string input)
        {
            return input
                .Replace("\\", "\\\\")
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("]", "[]]")
                .Replace("%", "[%]")
                .Replace("*", "[*]")
                .Replace("~", "[~]");
        }


        // null форматирование в гридах
        private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null) return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid.Rows[e.RowIndex].IsNewRow) return;

            object? value = e.Value;

            if (value == null || value == DBNull.Value)
            {
                e.Value = "(NULL)";
                e.FormattingApplied = true;

                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.Font = new Font(e.CellStyle.Font ?? grid.Font, FontStyle.Italic);
                return;
            }

            DataTable? dt = grid.DataSource as DataTable
                            ?? (grid.DataSource as DataView)?.Table;

            if (dt != null)
            {
                string columnName = grid.Columns[e.ColumnIndex].DataPropertyName;
                if (!string.IsNullOrEmpty(columnName) && dt.Columns.Contains(columnName))
                {
                    Type dataType = dt.Columns[columnName]!.DataType;

                    if (dataType == typeof(byte[]))
                    {
                        byte[] bytes = (byte[])value;
                        e.Value = $"(BLOB, {bytes.Length} байт)";
                        e.FormattingApplied = true;

                        e.CellStyle.ForeColor = Color.DarkSlateBlue;
                        return;
                    }
                }
            }
        }


        // загрузка списока процессов
        private async Task LoadProcessesAsync()
        {
            if (_processLoading) return;
            _processLoading = true;

            int? selectedProcessId = null;
            if (gridProcesses.CurrentRow != null &&
                gridProcesses.CurrentRow.Cells["Id"]?.Value is object idVal &&
                idVal != DBNull.Value)
            {
                if (int.TryParse(idVal.ToString(), out int parsed))
                    selectedProcessId = parsed;
            }

            try
            {
                var table = await DbHelper.QueryAsync("SHOW FULL PROCESSLIST");

                try
                {
                    using var conn = await DbHelper.OpenConnectionAsync();
                    using var cmd = new MySqlCommand("SELECT CONNECTION_ID();", conn);
                    _myConnectionId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }
                catch
                {
                }

                gridProcesses.SuspendLayout();

                gridProcesses.DataSource = table;

                foreach (DataGridViewColumn col in gridProcesses.Columns)
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;

                if (selectedProcessId.HasValue)
                {
                    foreach (DataGridViewRow row in gridProcesses.Rows)
                    {
                        if (row.Cells["Id"]?.Value != null &&
                            int.TryParse(row.Cells["Id"].Value.ToString(), out int rowId) &&
                            rowId == selectedProcessId.Value)
                        {
                            gridProcesses.CurrentCell = row.Cells[0];
                            break;
                        }
                    }
                }

                gridProcesses.ResumeLayout();

                UpdateProcessButtons();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Не удалось получить список процессов:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _processLoading = false;
            }
        }

        // обновление кнопки убить
        private void UpdateProcessButtons()
        {
            bool hasSelection = gridProcesses.CurrentRow != null && gridProcesses.Rows.Count > 0;
            btnProcessKillQuery.Enabled = hasSelection;
            btnProcessKillConn.Enabled = hasSelection;
        }

        // выполнение kill query или kill connection
        private async Task KillProcessAsync(string killCommand, string actionName)
        {
            if (gridProcesses.CurrentRow == null) return;

            object? idObj = gridProcesses.CurrentRow.Cells["Id"]?.Value;
            if (idObj == null || idObj == DBNull.Value)
            {
                MessageBox.Show("Не удалось определить ID потока.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int processId = Convert.ToInt32(idObj);
            bool isMyConnection = (processId == _myConnectionId);

            string info = gridProcesses.CurrentRow.Cells["Info"]?.Value?.ToString() ?? "";
            string user = gridProcesses.CurrentRow.Cells["User"]?.Value?.ToString() ?? "";
            string db = gridProcesses.CurrentRow.Cells["db"]?.Value?.ToString() ?? "";

            if (isMyConnection && !killCommand.Contains("QUERY"))
            {
                MessageBox.Show(
                    "Это наше собственное соединение (через него работает программа).\n\n" +
                    "Если вы убьёте его через KILL CONNECTION, приложение потеряет соединение " +
                    "с сервером и следующий запрос выдаст ошибку.\n\n" +
                    "Используйте «Убить запрос» (KILL QUERY), если нужно прервать запрос, " +
                    "но сохранить соединение.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string confirmText =
                $"Выполнить {actionName} для потока {processId}?\n\n" +
                $"User: {user}\n" +
                $"DB: {db}\n" +
                $"SQL: {(string.IsNullOrEmpty(info) ? "(нет активного запроса)" : info)}\n\n" +
                "Действие необратимо.";

            var confirm = MessageBox.Show(confirmText, "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                await DbHelper.ExecuteAsync($"{killCommand} {processId};");

                MessageBox.Show($"Команда {killCommand} {processId} выполнена.",
                    "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadProcessesAsync();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1094)
                {
                    MessageBox.Show("Поток уже завершён (возможно, убит ранее).",
                        "KILL", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProcessesAsync();
                }
                else
                {
                    MessageBox.Show(
                        $"Не удалось выполнить {killCommand} {processId}:\n\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // котекстное меню grid process
        private void InitProcessContextMenu()
        {
            var menu = new ContextMenuStrip();

            var killQueryItem = new ToolStripMenuItem("Убить запрос (KILL QUERY)");
            killQueryItem.Click += async (s, e) => await KillProcessAsync("KILL QUERY", "KILL QUERY");

            var killConnItem = new ToolStripMenuItem("Убить соединение (KILL)");
            killConnItem.Click += async (s, e) => await KillProcessAsync("KILL", "KILL CONNECTION");

            menu.Items.Add(killQueryItem);
            menu.Items.Add(killConnItem);

            gridProcesses.ContextMenuStrip = menu;

            menu.Opening += (s, e) =>
            {
                bool hasSelection = gridProcesses.CurrentRow != null && gridProcesses.Rows.Count > 0;
                killQueryItem.Enabled = hasSelection;
                killConnItem.Enabled = hasSelection;
            };

            gridProcesses.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    gridProcesses.ClearSelection();
                    gridProcesses.Rows[e.RowIndex].Selected = true;
                    gridProcesses.CurrentCell = gridProcesses.Rows[e.RowIndex].Cells[0];
                }
            };
        }

        // обновить процессы
        private async void btnProcessRefresh_Click(object sender, EventArgs e)
        {
            await LoadProcessesAsync();
        }

        // убить запрос
        private async void btnProcessKillQuery_Click(object sender, EventArgs e)
        {
            await KillProcessAsync("KILL QUERY", "KILL QUERY");
        }

        // убить соединение
        private async void btnProcessKillConn_Click(object sender, EventArgs e)
        {
            await KillProcessAsync("KILL", "KILL CONNECTION");
        }

        // чекбокс авто-обновления процессов
        private async void chkProcessAuto_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressAutoRefreshEvent) return;

            AppSettings.Current.ProcessAutoRefresh = chkProcessAuto.Checked;
            AppSettings.Current.Save();

            if (chkProcessAuto.Checked)
            {
                if (_processTimer == null)
                {
                    _processTimer = new System.Windows.Forms.Timer();
                    _processTimer.Interval = 2000;
                    _processTimer.Tick += async (s, args) => await LoadProcessesAsync();
                }
                _processTimer.Start();
                await LoadProcessesAsync();
            }
            else
            {
                _processTimer?.Stop();
            }
        }

        // смена выбранной строки в гриде процессов
        private void gridProcesses_SelectionChanged(object sender, EventArgs e)
        {
            UpdateProcessButtons();
        }

        // разукрашивает строки в grid process
        private void gridProcesses_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = gridProcesses.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            string command = row.Cells["Command"]?.Value?.ToString() ?? "";
            string state = row.Cells["State"]?.Value?.ToString() ?? "";
            object? timeObj = row.Cells["Time"]?.Value;
            object? idObj = row.Cells["Id"]?.Value;

            int time = 0;
            if (timeObj != null && timeObj != DBNull.Value)
                int.TryParse(timeObj.ToString(), out time);

            int id = 0;
            if (idObj != null && idObj != DBNull.Value)
                int.TryParse(idObj.ToString(), out id);

            if (id == _myConnectionId)
            {
                row.DefaultCellStyle.BackColor = Color.LightBlue;
                return;
            }

            if (time > 5 && command != "Sleep")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 230, 180);
                return;
            }

            if (command == "Sleep")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                return;
            }

            if (command == "Killed" || state.StartsWith("Waiting", StringComparison.OrdinalIgnoreCase))
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                return;
            }

            row.DefaultCellStyle.BackColor = SystemColors.Window;
        }

        // запуск/остановка таймера процессов при смене вкладки
        private async void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabProcesses)
            {
                await LoadProcessesAsync();

                if (chkProcessAuto.Checked)
                {
                    if (_processTimer == null)
                    {
                        _processTimer = new System.Windows.Forms.Timer();
                        _processTimer.Interval = 2000;
                        _processTimer.Tick += async (s, args) => await LoadProcessesAsync();
                    }
                    _processTimer.Start();
                }
            }
            else
            {
                _processTimer?.Stop();
            }
        }


        // шрифт рекурсия для контролов
        private static void ApplyFontRecursive(Control parent, Font font)
        {
            foreach (Control c in parent.Controls)
            {
                c.Font = font;
                if (c.HasChildren)
                    ApplyFontRecursive(c, font);
            }
        }

        // просто шрифт для остального
        private void ApplyFont()
        {
            float size = AppSettings.Current.FontSize;
            if (size < 8) size = 8;
            if (size > 16) size = 16;

            Font newFont = new Font(Font.FontFamily, size);
            Font = newFont;
            ApplyFontRecursive(this, newFont);
        }

        // применение темы
        private void ApplyTheme()
        {
            bool dark = AppSettings.Current.DarkTheme;

            if (dark)
            {
                BackColor = Color.FromArgb(32, 32, 32);
                ForeColor = Color.WhiteSmoke;
                toolStripMain.BackColor = Color.FromArgb(45, 45, 45);
                toolStripMain.ForeColor = Color.WhiteSmoke;
                menuSettingsTheme.Text = "Тема: Тёмная";
            }
            else
            {
                BackColor = SystemColors.Control;
                ForeColor = SystemColors.ControlText;
                toolStripMain.BackColor = SystemColors.Control;
                toolStripMain.ForeColor = SystemColors.ControlText;
                menuSettingsTheme.Text = "Тема: Светлая";
            }
        }

        // переключение темы
        private void menuSettingsTheme_Click(object sender, EventArgs e)
        {
            AppSettings.Current.DarkTheme = !AppSettings.Current.DarkTheme;
            AppSettings.Current.Save();
            ApplyTheme();
        }

        // изменение размера шрифта
        private void menuSettingsFont_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите размер шрифта (8–16):",
                "Размер шрифта",
                AppSettings.Current.FontSize.ToString("0"));

            if (!float.TryParse(input, out float size))
                return;

            if (size < 8) size = 8;
            if (size > 16) size = 16;

            AppSettings.Current.FontSize = size;
            AppSettings.Current.Save();
            ApplyFont();
        }

        // открытие папки с log
        private void menuSettingsLog_Click(object sender, EventArgs e)
        {
            try
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "MySqlManager", "logs");
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, "errors.log");

                if (!File.Exists(file))
                {
                    MessageBox.Show("Лог-файл пока пуст (ошибок не было).",
                        "Лог", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = dir,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть лог:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // о приложении + html
        private void menuSettingsAbout_Click(object sender, EventArgs e)
        {
            string? htmlPath = FindAboutHtml();

            if (htmlPath == null)
            { 
            string text =
                "MySQL Manager\n" +
                "Версия 3.2\n\n" +
                "Лёгкий менеджер для работы с MySQL: быстрый доступ, дебаг, проверка.\n\n" +
                "Возможности:\n" +
                "• Просмотр структуры таблиц (колонки, типы, PK, FK)\n" +
                "• Просмотр данных с пагинацией (100 строк/стр.)\n" +
                "• Фильтр по колонкам (клиентский, по текущей странице)\n" +
                "• Сортировка по клику на заголовок (серверная)\n" +
                "• SQL-вкладка: выполнение, EXPLAIN, EXPLAIN ANALYZE\n" +
                "• Замер времени выполнения запроса\n" +
                "• Авто-LIMIT (500 строк) для SELECT\n" +
                "• Отмена запроса (KILL QUERY) — кнопка «Остановить» / Esc\n" +
                "• История SQL-запросов (сессионная + на диске, 200 шт.)\n" +
                "• Контекстное меню в гриде: копировать значение / строку / INSERT / WHERE\n" +
                "• Просмотр NULL (серым курсивом) и BLOB (заглушкой)\n" +
                "• Вкладка «Процессы»: SHOW FULL PROCESSLIST с авто-обновлением и KILL\n" +
                "• Проверка внешних ключей (поиск orphan-записей/сирот)\n" +
                "• Создание/удаление БД и таблиц, добавление/удаление FK\n" +
                "• Кэш структуры таблиц (быстрое переключение)\n" +
                "• Лог ошибок (%LocalAppData%\\MySqlManager\\logs)\n" +
                "• Настройки: тема (светлая/тёмная), размер шрифта\n\n" +
                "Файлы настроек и логов:\n" +
                "%LocalAppData%\\MySqlManager\\";

            MessageBox.Show(text, "О приложении",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = htmlPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                ErrorLog.Write(ex, "menuSettingsAbout_Click");
                MessageBox.Show($"Не удалось открыть справку:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // поиск html
        private static string? FindAboutHtml()
        {
            string exeDir = AppContext.BaseDirectory;
            string nearExe = Path.Combine(exeDir, "About", "about.html");
            if (File.Exists(nearExe)) return nearExe;

            string localDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MySqlManager");
            string inLocal = Path.Combine(localDir, "about.html");
            if (File.Exists(inLocal)) return inLocal;

            return null;
        }

        // закрытие формы остановка всего и возврат в connection форму 
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _processTimer?.Stop();
            _processTimer?.Dispose();
            _processTimer = null;

            _ctsLoadData?.Cancel();
            _ctsLoadData?.Dispose();
            _ctsLoadData = null;

            SchemaCache.Clear();

            MySqlConnection.ClearAllPools();
            ClearAllGrids();
            DbHelper.ConnectionString = "";
            foreach (Form f in Application.OpenForms)
            {
                if (f is ConnectionForm connForm)
                {
                    connForm.Show();
                    return;
                }
            }
            Application.Exit();
        }
    }
}