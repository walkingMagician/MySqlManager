namespace MySqlManager.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            splitMain = new SplitContainer();
            treeViewDb = new TreeView();
            contextMenuTree = new ContextMenuStrip(components);
            menuCreateTable = new ToolStripMenuItem();
            menuDropTable = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            menuAddFk = new ToolStripMenuItem();
            menuDropFk = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            menuRefresh = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            menuCheckFk = new ToolStripMenuItem();
            toolStripMain = new ToolStrip();
            btnRefresh = new ToolStripButton();
            btnCreateDb = new ToolStripButton();
            btnDropDb = new ToolStripButton();
            toolStripSeparator3 = new ToolStripSeparator();
            btnDisconnect = new ToolStripButton();
            toolStripSeparator5 = new ToolStripSeparator();
            btnSettings = new ToolStripDropDownButton();
            menuSettingsTheme = new ToolStripMenuItem();
            menuSettingsFont = new ToolStripMenuItem();
            menuSettingsLog = new ToolStripMenuItem();
            tabMain = new TabControl();
            tabStructure = new TabPage();
            gridStructure = new DataGridView();
            tabData = new TabPage();
            gridData = new DataGridView();
            contextMenuGrid = new ContextMenuStrip(components);
            menuGridCopyCell = new ToolStripMenuItem();
            menuGridCopyRow = new ToolStripMenuItem();
            sepGrid1 = new ToolStripSeparator();
            menuGridCopyInsert = new ToolStripMenuItem();
            menuGridCopyWhere = new ToolStripMenuItem();
            panelDataTop = new Panel();
            btnGoToPage = new Button();
            txtPageNumber = new TextBox();
            lblTotalRows = new Label();
            btnNextPage = new Button();
            lblPageInfo = new Label();
            btnPrevPage = new Button();
            panelDataFilter = new Panel();
            txtFilter = new TextBox();
            btnClearFilter = new Button();
            lblFilter = new Label();
            tabSql = new TabPage();
            gridSqlResult = new DataGridView();
            panelSqlTop = new Panel();
            btnCancelSql = new Button();
            comboSqlHistory = new ComboBox();
            btnExplainAnalyze = new Button();
            btnExplain = new Button();
            btnRunSql = new Button();
            textSql = new TextBox();
            lblSqlStatus = new Label();
            tabProcesses = new TabPage();
            gridProcesses = new DataGridView();
            panelProcessTop = new Panel();
            chkProcessAuto = new CheckBox();
            btnProcessKillConn = new Button();
            btnProcessKillQuery = new Button();
            btnProcessRefresh = new Button();
            menuSettingsAbout = new ToolStripMenuItem();
            toolStripSeparator6 = new ToolStripSeparator();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            contextMenuTree.SuspendLayout();
            toolStripMain.SuspendLayout();
            tabMain.SuspendLayout();
            tabStructure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridStructure).BeginInit();
            tabData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridData).BeginInit();
            contextMenuGrid.SuspendLayout();
            panelDataTop.SuspendLayout();
            panelDataFilter.SuspendLayout();
            tabSql.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSqlResult).BeginInit();
            panelSqlTop.SuspendLayout();
            tabProcesses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridProcesses).BeginInit();
            panelProcessTop.SuspendLayout();
            SuspendLayout();
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Location = new Point(0, 0);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(treeViewDb);
            splitMain.Panel1.Controls.Add(toolStripMain);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(tabMain);
            splitMain.Size = new Size(1084, 661);
            splitMain.SplitterDistance = 305;
            splitMain.TabIndex = 0;
            // 
            // treeViewDb
            // 
            treeViewDb.ContextMenuStrip = contextMenuTree;
            treeViewDb.Dock = DockStyle.Fill;
            treeViewDb.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            treeViewDb.HideSelection = false;
            treeViewDb.Location = new Point(0, 25);
            treeViewDb.Name = "treeViewDb";
            treeViewDb.Size = new Size(305, 636);
            treeViewDb.TabIndex = 1;
            treeViewDb.BeforeExpand += treeViewDb_BeforeExpand;
            treeViewDb.AfterSelect += treeViewDb_AfterSelect;
            treeViewDb.MouseDown += treeViewDb_MouseDown;
            // 
            // contextMenuTree
            // 
            contextMenuTree.Items.AddRange(new ToolStripItem[] { menuCreateTable, menuDropTable, toolStripSeparator2, menuAddFk, menuDropFk, toolStripSeparator1, menuRefresh, toolStripSeparator4, menuCheckFk });
            contextMenuTree.Name = "contextMenuTree";
            contextMenuTree.Size = new Size(228, 154);
            contextMenuTree.Opening += contextMenuTree_Opening;
            // 
            // menuCreateTable
            // 
            menuCreateTable.Name = "menuCreateTable";
            menuCreateTable.Size = new Size(227, 22);
            menuCreateTable.Text = "Создать таблицу";
            menuCreateTable.Click += menuCreateTable_Click;
            // 
            // menuDropTable
            // 
            menuDropTable.Name = "menuDropTable";
            menuDropTable.Size = new Size(227, 22);
            menuDropTable.Text = "Удалить таблицу";
            menuDropTable.Click += menuDropTable_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(224, 6);
            // 
            // menuAddFk
            // 
            menuAddFk.Name = "menuAddFk";
            menuAddFk.Size = new Size(227, 22);
            menuAddFk.Text = "Добавить внешний ключ";
            menuAddFk.Click += menuAddFk_Click;
            // 
            // menuDropFk
            // 
            menuDropFk.Name = "menuDropFk";
            menuDropFk.Size = new Size(227, 22);
            menuDropFk.Text = "Удалить внешний ключ";
            menuDropFk.Click += menuDropFk_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(224, 6);
            // 
            // menuRefresh
            // 
            menuRefresh.Name = "menuRefresh";
            menuRefresh.Size = new Size(227, 22);
            menuRefresh.Text = "Обновить";
            menuRefresh.Click += menuRefresh_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(224, 6);
            // 
            // menuCheckFk
            // 
            menuCheckFk.Name = "menuCheckFk";
            menuCheckFk.Size = new Size(227, 22);
            menuCheckFk.Text = "Проверить внешние ключи";
            menuCheckFk.Click += menuCheckFk_Click;
            // 
            // toolStripMain
            // 
            toolStripMain.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            toolStripMain.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain.Items.AddRange(new ToolStripItem[] { btnRefresh, btnCreateDb, btnDropDb, toolStripSeparator3, btnDisconnect, toolStripSeparator5, btnSettings });
            toolStripMain.Location = new Point(0, 0);
            toolStripMain.Name = "toolStripMain";
            toolStripMain.Size = new Size(305, 25);
            toolStripMain.TabIndex = 0;
            toolStripMain.Text = "toolStrip1";
            // 
            // btnRefresh
            // 
            btnRefresh.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnRefresh.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnRefresh.Image = (Image)resources.GetObject("btnRefresh.Image");
            btnRefresh.ImageTransparentColor = Color.Magenta;
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(61, 22);
            btnRefresh.Text = "Обновить";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnCreateDb
            // 
            btnCreateDb.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCreateDb.Image = (Image)resources.GetObject("btnCreateDb.Image");
            btnCreateDb.ImageTransparentColor = Color.Magenta;
            btnCreateDb.Name = "btnCreateDb";
            btnCreateDb.Size = new Size(70, 22);
            btnCreateDb.Text = "Создать БД";
            btnCreateDb.Click += btnCreateDb_Click;
            // 
            // btnDropDb
            // 
            btnDropDb.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnDropDb.Image = (Image)resources.GetObject("btnDropDb.Image");
            btnDropDb.ImageTransparentColor = Color.Magenta;
            btnDropDb.Name = "btnDropDb";
            btnDropDb.Size = new Size(70, 22);
            btnDropDb.Text = "Удалить БД";
            btnDropDb.Click += btnDropDb_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(6, 25);
            // 
            // btnDisconnect
            // 
            btnDisconnect.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnDisconnect.Image = (Image)resources.GetObject("btnDisconnect.Image");
            btnDisconnect.ImageTransparentColor = Color.Magenta;
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(80, 22);
            btnDisconnect.Text = "Отключиться";
            btnDisconnect.ToolTipText = "Отключиться";
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(6, 25);
            // 
            // btnSettings
            // 
            btnSettings.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSettings.DropDownItems.AddRange(new ToolStripItem[] { menuSettingsTheme, menuSettingsFont, menuSettingsLog, toolStripSeparator6, menuSettingsAbout });
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageTransparentColor = Color.Magenta;
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(75, 19);
            btnSettings.Text = "Настройки";
            btnSettings.ToolTipText = "Настройки";
            // 
            // menuSettingsTheme
            // 
            menuSettingsTheme.Name = "menuSettingsTheme";
            menuSettingsTheme.Size = new Size(182, 22);
            menuSettingsTheme.Text = "Тема: Светлая";
            menuSettingsTheme.Click += menuSettingsTheme_Click;
            // 
            // menuSettingsFont
            // 
            menuSettingsFont.Name = "menuSettingsFont";
            menuSettingsFont.Size = new Size(182, 22);
            menuSettingsFont.Text = "Размер шрифта";
            menuSettingsFont.Click += menuSettingsFont_Click;
            // 
            // menuSettingsLog
            // 
            menuSettingsLog.Name = "menuSettingsLog";
            menuSettingsLog.Size = new Size(182, 22);
            menuSettingsLog.Text = "Открыть лог ошибок";
            menuSettingsLog.Click += menuSettingsLog_Click;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabStructure);
            tabMain.Controls.Add(tabData);
            tabMain.Controls.Add(tabSql);
            tabMain.Controls.Add(tabProcesses);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(775, 661);
            tabMain.TabIndex = 0;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            // 
            // tabStructure
            // 
            tabStructure.Controls.Add(gridStructure);
            tabStructure.Location = new Point(4, 24);
            tabStructure.Name = "tabStructure";
            tabStructure.Padding = new Padding(3);
            tabStructure.Size = new Size(767, 633);
            tabStructure.TabIndex = 0;
            tabStructure.Text = "Структура";
            tabStructure.UseVisualStyleBackColor = true;
            // 
            // gridStructure
            // 
            gridStructure.AllowUserToAddRows = false;
            gridStructure.AllowUserToDeleteRows = false;
            gridStructure.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridStructure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridStructure.Dock = DockStyle.Fill;
            gridStructure.Location = new Point(3, 3);
            gridStructure.Name = "gridStructure";
            gridStructure.ReadOnly = true;
            gridStructure.RowHeadersVisible = false;
            gridStructure.Size = new Size(761, 627);
            gridStructure.TabIndex = 0;
            // 
            // tabData
            // 
            tabData.Controls.Add(gridData);
            tabData.Controls.Add(panelDataTop);
            tabData.Controls.Add(panelDataFilter);
            tabData.Location = new Point(4, 24);
            tabData.Name = "tabData";
            tabData.Padding = new Padding(3);
            tabData.Size = new Size(767, 633);
            tabData.TabIndex = 1;
            tabData.Text = "Данные";
            tabData.UseVisualStyleBackColor = true;
            // 
            // gridData
            // 
            gridData.AllowUserToAddRows = false;
            gridData.AllowUserToDeleteRows = false;
            gridData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridData.ContextMenuStrip = contextMenuGrid;
            gridData.Dock = DockStyle.Fill;
            gridData.Location = new Point(3, 38);
            gridData.Name = "gridData";
            gridData.ReadOnly = true;
            gridData.RowHeadersVisible = false;
            gridData.Size = new Size(761, 552);
            gridData.TabIndex = 0;
            gridData.CellFormatting += grid_CellFormatting;
            gridData.ColumnHeaderMouseClick += gridData_ColumnHeaderMouseClick;
            // 
            // contextMenuGrid
            // 
            contextMenuGrid.Items.AddRange(new ToolStripItem[] { menuGridCopyCell, menuGridCopyRow, sepGrid1, menuGridCopyInsert, menuGridCopyWhere });
            contextMenuGrid.Name = "contextMenuGrid";
            contextMenuGrid.Size = new Size(203, 98);
            contextMenuGrid.Opening += contextMenuGrid_Opening;
            // 
            // menuGridCopyCell
            // 
            menuGridCopyCell.Name = "menuGridCopyCell";
            menuGridCopyCell.Size = new Size(202, 22);
            menuGridCopyCell.Text = "Копировать значение";
            menuGridCopyCell.Click += menuGridCopyCell_Click;
            // 
            // menuGridCopyRow
            // 
            menuGridCopyRow.Name = "menuGridCopyRow";
            menuGridCopyRow.Size = new Size(202, 22);
            menuGridCopyRow.Text = "Копировать строку";
            menuGridCopyRow.Click += menuGridCopyRow_Click;
            // 
            // sepGrid1
            // 
            sepGrid1.Name = "sepGrid1";
            sepGrid1.Size = new Size(199, 6);
            // 
            // menuGridCopyInsert
            // 
            menuGridCopyInsert.Name = "menuGridCopyInsert";
            menuGridCopyInsert.Size = new Size(202, 22);
            menuGridCopyInsert.Text = "Копировать как INSERT";
            menuGridCopyInsert.Click += menuGridCopyInsert_Click;
            // 
            // menuGridCopyWhere
            // 
            menuGridCopyWhere.Name = "menuGridCopyWhere";
            menuGridCopyWhere.Size = new Size(202, 22);
            menuGridCopyWhere.Text = "Копировать как WHERE";
            menuGridCopyWhere.Click += menuGridCopyWhere_Click;
            // 
            // panelDataTop
            // 
            panelDataTop.Controls.Add(btnGoToPage);
            panelDataTop.Controls.Add(txtPageNumber);
            panelDataTop.Controls.Add(lblTotalRows);
            panelDataTop.Controls.Add(btnNextPage);
            panelDataTop.Controls.Add(lblPageInfo);
            panelDataTop.Controls.Add(btnPrevPage);
            panelDataTop.Dock = DockStyle.Bottom;
            panelDataTop.Location = new Point(3, 590);
            panelDataTop.Name = "panelDataTop";
            panelDataTop.Size = new Size(761, 40);
            panelDataTop.TabIndex = 1;
            // 
            // btnGoToPage
            // 
            btnGoToPage.Location = new Point(320, 8);
            btnGoToPage.Name = "btnGoToPage";
            btnGoToPage.Size = new Size(70, 25);
            btnGoToPage.TabIndex = 5;
            btnGoToPage.Text = "Перейти";
            btnGoToPage.UseVisualStyleBackColor = true;
            btnGoToPage.Click += btnGoToPage_Click;
            // 
            // txtPageNumber
            // 
            txtPageNumber.Location = new Point(250, 8);
            txtPageNumber.MaxLength = 6;
            txtPageNumber.Name = "txtPageNumber";
            txtPageNumber.Size = new Size(50, 21);
            txtPageNumber.TabIndex = 4;
            txtPageNumber.TextAlign = HorizontalAlignment.Center;
            txtPageNumber.KeyDown += txtPageNumber_KeyDown;
            // 
            // lblTotalRows
            // 
            lblTotalRows.AutoSize = true;
            lblTotalRows.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblTotalRows.Location = new Point(520, 12);
            lblTotalRows.Name = "lblTotalRows";
            lblTotalRows.Size = new Size(92, 15);
            lblTotalRows.TabIndex = 3;
            lblTotalRows.Text = "Всего строк: —";
            // 
            // btnNextPage
            // 
            btnNextPage.Enabled = false;
            btnNextPage.Location = new Point(410, 8);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(90, 25);
            btnNextPage.TabIndex = 2;
            btnNextPage.Text = "Вперёд >";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPageInfo.Location = new Point(110, 12);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(107, 15);
            lblPageInfo.TabIndex = 1;
            lblPageInfo.Text = "Страница — из —";
            // 
            // btnPrevPage
            // 
            btnPrevPage.Enabled = false;
            btnPrevPage.Location = new Point(10, 8);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(90, 25);
            btnPrevPage.TabIndex = 0;
            btnPrevPage.Text = "< Назад";
            btnPrevPage.UseVisualStyleBackColor = true;
            btnPrevPage.Click += btnPrevPage_Click;
            // 
            // panelDataFilter
            // 
            panelDataFilter.Controls.Add(txtFilter);
            panelDataFilter.Controls.Add(btnClearFilter);
            panelDataFilter.Controls.Add(lblFilter);
            panelDataFilter.Dock = DockStyle.Top;
            panelDataFilter.Location = new Point(3, 3);
            panelDataFilter.Name = "panelDataFilter";
            panelDataFilter.Size = new Size(761, 35);
            panelDataFilter.TabIndex = 2;
            // 
            // txtFilter
            // 
            txtFilter.Location = new Point(66, 8);
            txtFilter.Name = "txtFilter";
            txtFilter.Size = new Size(350, 21);
            txtFilter.TabIndex = 2;
            txtFilter.TextChanged += txtFilter_TextChanged;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Location = new Point(422, 8);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(80, 21);
            btnClearFilter.TabIndex = 1;
            btnClearFilter.Text = "Очистить";
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Location = new Point(11, 8);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(49, 15);
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Фильтр:";
            // 
            // tabSql
            // 
            tabSql.Controls.Add(gridSqlResult);
            tabSql.Controls.Add(panelSqlTop);
            tabSql.Controls.Add(lblSqlStatus);
            tabSql.Location = new Point(4, 24);
            tabSql.Name = "tabSql";
            tabSql.Padding = new Padding(3);
            tabSql.Size = new Size(767, 633);
            tabSql.TabIndex = 2;
            tabSql.Text = "SQL";
            tabSql.UseVisualStyleBackColor = true;
            // 
            // gridSqlResult
            // 
            gridSqlResult.AllowUserToAddRows = false;
            gridSqlResult.AllowUserToDeleteRows = false;
            gridSqlResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridSqlResult.Dock = DockStyle.Fill;
            gridSqlResult.Location = new Point(3, 203);
            gridSqlResult.Name = "gridSqlResult";
            gridSqlResult.ReadOnly = true;
            gridSqlResult.RowHeadersVisible = false;
            gridSqlResult.Size = new Size(761, 409);
            gridSqlResult.TabIndex = 1;
            gridSqlResult.CellFormatting += grid_CellFormatting;
            // 
            // panelSqlTop
            // 
            panelSqlTop.Controls.Add(btnCancelSql);
            panelSqlTop.Controls.Add(comboSqlHistory);
            panelSqlTop.Controls.Add(btnExplainAnalyze);
            panelSqlTop.Controls.Add(btnExplain);
            panelSqlTop.Controls.Add(btnRunSql);
            panelSqlTop.Controls.Add(textSql);
            panelSqlTop.Dock = DockStyle.Top;
            panelSqlTop.Location = new Point(3, 3);
            panelSqlTop.Name = "panelSqlTop";
            panelSqlTop.Size = new Size(761, 200);
            panelSqlTop.TabIndex = 0;
            // 
            // btnCancelSql
            // 
            btnCancelSql.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelSql.BackColor = Color.MistyRose;
            btnCancelSql.Enabled = false;
            btnCancelSql.Location = new Point(223, 170);
            btnCancelSql.Name = "btnCancelSql";
            btnCancelSql.Size = new Size(130, 30);
            btnCancelSql.TabIndex = 5;
            btnCancelSql.Text = "Остановить";
            btnCancelSql.UseVisualStyleBackColor = false;
            btnCancelSql.Click += btnCancelSql_Click;
            // 
            // comboSqlHistory
            // 
            comboSqlHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboSqlHistory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboSqlHistory.FormattingEnabled = true;
            comboSqlHistory.Location = new Point(631, 174);
            comboSqlHistory.MaxDropDownItems = 20;
            comboSqlHistory.Name = "comboSqlHistory";
            comboSqlHistory.Size = new Size(130, 23);
            comboSqlHistory.TabIndex = 4;
            comboSqlHistory.SelectedIndexChanged += comboSqlHistory_SelectedIndexChanged;
            // 
            // btnExplainAnalyze
            // 
            btnExplainAnalyze.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExplainAnalyze.Location = new Point(495, 170);
            btnExplainAnalyze.Name = "btnExplainAnalyze";
            btnExplainAnalyze.Size = new Size(130, 30);
            btnExplainAnalyze.TabIndex = 3;
            btnExplainAnalyze.Text = "Объяснить анализ";
            btnExplainAnalyze.UseVisualStyleBackColor = true;
            btnExplainAnalyze.Click += btnExplainAnalyze_Click;
            // 
            // btnExplain
            // 
            btnExplain.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExplain.Location = new Point(359, 170);
            btnExplain.Name = "btnExplain";
            btnExplain.Size = new Size(130, 30);
            btnExplain.TabIndex = 2;
            btnExplain.Text = "Объяснить";
            btnExplain.UseVisualStyleBackColor = true;
            // 
            // btnRunSql
            // 
            btnRunSql.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnRunSql.Location = new Point(0, 170);
            btnRunSql.Name = "btnRunSql";
            btnRunSql.Size = new Size(215, 30);
            btnRunSql.TabIndex = 1;
            btnRunSql.Text = "Выполнить";
            btnRunSql.UseVisualStyleBackColor = true;
            btnRunSql.Click += btnRunSql_Click;
            // 
            // textSql
            // 
            textSql.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textSql.Location = new Point(0, 0);
            textSql.Multiline = true;
            textSql.Name = "textSql";
            textSql.ScrollBars = ScrollBars.Vertical;
            textSql.Size = new Size(761, 170);
            textSql.TabIndex = 0;
            textSql.Text = "Sql запрос;";
            textSql.KeyDown += textSql_KeyDown;
            // 
            // lblSqlStatus
            // 
            lblSqlStatus.Dock = DockStyle.Bottom;
            lblSqlStatus.Location = new Point(3, 612);
            lblSqlStatus.Name = "lblSqlStatus";
            lblSqlStatus.Padding = new Padding(6, 0, 0, 0);
            lblSqlStatus.Size = new Size(761, 18);
            lblSqlStatus.TabIndex = 2;
            lblSqlStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabProcesses
            // 
            tabProcesses.Controls.Add(gridProcesses);
            tabProcesses.Controls.Add(panelProcessTop);
            tabProcesses.Location = new Point(4, 24);
            tabProcesses.Name = "tabProcesses";
            tabProcesses.Padding = new Padding(3);
            tabProcesses.Size = new Size(767, 633);
            tabProcesses.TabIndex = 3;
            tabProcesses.Text = "Процессы";
            tabProcesses.UseVisualStyleBackColor = true;
            // 
            // gridProcesses
            // 
            gridProcesses.AllowUserToAddRows = false;
            gridProcesses.AllowUserToDeleteRows = false;
            gridProcesses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridProcesses.Dock = DockStyle.Fill;
            gridProcesses.Location = new Point(3, 43);
            gridProcesses.MultiSelect = false;
            gridProcesses.Name = "gridProcesses";
            gridProcesses.ReadOnly = true;
            gridProcesses.RowHeadersVisible = false;
            gridProcesses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProcesses.Size = new Size(761, 587);
            gridProcesses.TabIndex = 1;
            gridProcesses.CellFormatting += gridProcesses_CellFormatting;
            gridProcesses.SelectionChanged += gridProcesses_SelectionChanged;
            // 
            // panelProcessTop
            // 
            panelProcessTop.Controls.Add(chkProcessAuto);
            panelProcessTop.Controls.Add(btnProcessKillConn);
            panelProcessTop.Controls.Add(btnProcessKillQuery);
            panelProcessTop.Controls.Add(btnProcessRefresh);
            panelProcessTop.Dock = DockStyle.Top;
            panelProcessTop.Location = new Point(3, 3);
            panelProcessTop.Name = "panelProcessTop";
            panelProcessTop.Size = new Size(761, 40);
            panelProcessTop.TabIndex = 0;
            // 
            // chkProcessAuto
            // 
            chkProcessAuto.AutoSize = true;
            chkProcessAuto.Location = new Point(430, 10);
            chkProcessAuto.Name = "chkProcessAuto";
            chkProcessAuto.Size = new Size(114, 19);
            chkProcessAuto.TabIndex = 3;
            chkProcessAuto.Text = "Авто-обновление";
            chkProcessAuto.UseVisualStyleBackColor = true;
            chkProcessAuto.CheckedChanged += chkProcessAuto_CheckedChanged;
            // 
            // btnProcessKillConn
            // 
            btnProcessKillConn.Enabled = false;
            btnProcessKillConn.Location = new Point(290, 6);
            btnProcessKillConn.Name = "btnProcessKillConn";
            btnProcessKillConn.Size = new Size(130, 28);
            btnProcessKillConn.TabIndex = 2;
            btnProcessKillConn.Text = "Убить соединение";
            btnProcessKillConn.UseVisualStyleBackColor = true;
            btnProcessKillConn.Click += btnProcessKillConn_Click;
            // 
            // btnProcessKillQuery
            // 
            btnProcessKillQuery.Enabled = false;
            btnProcessKillQuery.Location = new Point(150, 6);
            btnProcessKillQuery.Name = "btnProcessKillQuery";
            btnProcessKillQuery.Size = new Size(130, 28);
            btnProcessKillQuery.TabIndex = 1;
            btnProcessKillQuery.Text = "Убить запрос";
            btnProcessKillQuery.UseVisualStyleBackColor = true;
            btnProcessKillQuery.Click += btnProcessKillQuery_Click;
            // 
            // btnProcessRefresh
            // 
            btnProcessRefresh.Location = new Point(10, 6);
            btnProcessRefresh.Name = "btnProcessRefresh";
            btnProcessRefresh.Size = new Size(130, 28);
            btnProcessRefresh.TabIndex = 0;
            btnProcessRefresh.Text = "Обновить";
            btnProcessRefresh.UseVisualStyleBackColor = true;
            btnProcessRefresh.Click += btnProcessRefresh_Click;
            // 
            // menuSettingsAbout
            // 
            menuSettingsAbout.Name = "menuSettingsAbout";
            menuSettingsAbout.Size = new Size(182, 22);
            menuSettingsAbout.Text = "О приложении";
            menuSettingsAbout.Click += menuSettingsAbout_Click;
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new Size(179, 6);
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 661);
            Controls.Add(splitMain);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MinimumSize = new Size(800, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MySQL Manager";
            WindowState = FormWindowState.Maximized;
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            KeyDown += MainForm_KeyDown;
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel1.PerformLayout();
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            contextMenuTree.ResumeLayout(false);
            toolStripMain.ResumeLayout(false);
            toolStripMain.PerformLayout();
            tabMain.ResumeLayout(false);
            tabStructure.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridStructure).EndInit();
            tabData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridData).EndInit();
            contextMenuGrid.ResumeLayout(false);
            panelDataTop.ResumeLayout(false);
            panelDataTop.PerformLayout();
            panelDataFilter.ResumeLayout(false);
            panelDataFilter.PerformLayout();
            tabSql.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridSqlResult).EndInit();
            panelSqlTop.ResumeLayout(false);
            panelSqlTop.PerformLayout();
            tabProcesses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridProcesses).EndInit();
            panelProcessTop.ResumeLayout(false);
            panelProcessTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitMain;
        private ToolStrip toolStripMain;
        private ToolStripButton btnRefresh;
        private ToolStripButton btnCreateDb;
        private ToolStripButton btnDropDb;
        private TreeView treeViewDb;
        private TabControl tabMain;
        private TabPage tabStructure;
        private TabPage tabData;
        private TabPage tabSql;
        private DataGridView gridStructure;
        private DataGridView gridData;
        private Panel panelSqlTop;
        private Button btnRunSql;
        private TextBox textSql;
        private DataGridView gridSqlResult;
        private ContextMenuStrip contextMenuTree;
        private ToolStripMenuItem menuCreateTable;
        private ToolStripMenuItem menuDropTable;
        private ToolStripMenuItem menuRefresh;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem menuAddFk;
        private ToolStripMenuItem menuDropFk;
        private ToolStripSeparator toolStripSeparator2;
        private Panel panelDataTop;
        private Button btnNextPage;
        private Label lblPageInfo;
        private Button btnPrevPage;
        private Label lblTotalRows;
        private TextBox txtPageNumber;
        private Button btnGoToPage;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton btnDisconnect;
        private Button btnExplainAnalyze;
        private Button btnExplain;
        private ComboBox comboSqlHistory;
        private Button btnCancelSql;
        private ContextMenuStrip contextMenuGrid;
        private ToolStripMenuItem menuGridCopyCell;
        private ToolStripMenuItem menuGridCopyRow;
        private ToolStripMenuItem menuGridCopyInsert;
        private ToolStripMenuItem menuGridCopyWhere;
        private ToolStripSeparator sepGrid1;
        private Panel panelDataFilter;
        private TextBox txtFilter;
        private Button btnClearFilter;
        private Label lblFilter;
        private Label lblSqlStatus;
        private TabPage tabProcesses;
        private Panel panelProcessTop;
        private CheckBox chkProcessAuto;
        private Button btnProcessKillConn;
        private Button btnProcessKillQuery;
        private Button btnProcessRefresh;
        private DataGridView gridProcesses;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem menuCheckFk;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripDropDownButton btnSettings;
        private ToolStripMenuItem menuSettingsTheme;
        private ToolStripMenuItem menuSettingsFont;
        private ToolStripMenuItem menuSettingsLog;
        private ToolStripMenuItem menuSettingsAbout;
        private ToolStripSeparator toolStripSeparator6;
    }
}