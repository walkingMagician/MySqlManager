namespace MySqlManager.Forms
{
    partial class CreateTableForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateTableForm));
            lblTableName = new Label();
            txtTableName = new TextBox();
            gridColumns = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colType = new DataGridViewComboBoxColumn();
            colLength = new DataGridViewTextBoxColumn();
            colNotNull = new DataGridViewCheckBoxColumn();
            colPk = new DataGridViewCheckBoxColumn();
            colAi = new DataGridViewCheckBoxColumn();
            colDefault = new DataGridViewTextBoxColumn();
            btnAddColumn = new Button();
            btnRemoveColumn = new Button();
            btnCreate = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)gridColumns).BeginInit();
            SuspendLayout();
            // 
            // lblTableName
            // 
            lblTableName.AutoSize = true;
            lblTableName.Location = new Point(20, 25);
            lblTableName.Name = "lblTableName";
            lblTableName.Size = new Size(77, 15);
            lblTableName.TabIndex = 0;
            lblTableName.Text = "Имя таблицы:";
            // 
            // txtTableName
            // 
            txtTableName.Location = new Point(130, 22);
            txtTableName.Name = "txtTableName";
            txtTableName.Size = new Size(300, 21);
            txtTableName.TabIndex = 1;
            // 
            // gridColumns
            // 
            gridColumns.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridColumns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridColumns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridColumns.Columns.AddRange(new DataGridViewColumn[] { colName, colType, colLength, colNotNull, colPk, colAi, colDefault });
            gridColumns.Location = new Point(20, 60);
            gridColumns.Name = "gridColumns";
            gridColumns.Size = new Size(700, 334);
            gridColumns.TabIndex = 2;
            // 
            // colName
            // 
            colName.HeaderText = "Имя";
            colName.Name = "colName";
            // 
            // colType
            // 
            colType.FlatStyle = FlatStyle.Flat;
            colType.HeaderText = "Тип";
            colType.Items.AddRange(new object[] { "INT", "BIGINT", "VARCHAR", "TEXT", "DATETIME", "DATE", "DECIMAL", "BOOLEAN", "FLOAT" });
            colType.Name = "colType";
            // 
            // colLength
            // 
            colLength.HeaderText = "Длина";
            colLength.Name = "colLength";
            // 
            // colNotNull
            // 
            colNotNull.HeaderText = "NOT NULL";
            colNotNull.Name = "colNotNull";
            // 
            // colPk
            // 
            colPk.HeaderText = "Pri Key";
            colPk.Name = "colPk";
            // 
            // colAi
            // 
            colAi.HeaderText = "Auto Inc";
            colAi.Name = "colAi";
            // 
            // colDefault
            // 
            colDefault.HeaderText = "DEFAULT";
            colDefault.Name = "colDefault";
            // 
            // btnAddColumn
            // 
            btnAddColumn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAddColumn.Location = new Point(20, 400);
            btnAddColumn.Name = "btnAddColumn";
            btnAddColumn.Size = new Size(140, 30);
            btnAddColumn.TabIndex = 3;
            btnAddColumn.Text = "Добавить колонку";
            btnAddColumn.UseVisualStyleBackColor = true;
            btnAddColumn.Click += btnAddColumn_Click;
            // 
            // btnRemoveColumn
            // 
            btnRemoveColumn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRemoveColumn.Location = new Point(170, 400);
            btnRemoveColumn.Name = "btnRemoveColumn";
            btnRemoveColumn.Size = new Size(140, 30);
            btnRemoveColumn.TabIndex = 4;
            btnRemoveColumn.Text = "Удалить колонку";
            btnRemoveColumn.UseVisualStyleBackColor = true;
            btnRemoveColumn.Click += btnRemoveColumn_Click;
            // 
            // btnCreate
            // 
            btnCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCreate.Location = new Point(450, 400);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(130, 30);
            btnCreate.TabIndex = 5;
            btnCreate.Text = "Создать";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(590, 400);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(130, 30);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // CreateTableForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(734, 461);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(btnRemoveColumn);
            Controls.Add(btnAddColumn);
            Controls.Add(gridColumns);
            Controls.Add(txtTableName);
            Controls.Add(lblTableName);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(600, 400);
            Name = "CreateTableForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Создание таблицы";
            ((System.ComponentModel.ISupportInitialize)gridColumns).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTableName;
        private TextBox txtTableName;
        private DataGridView gridColumns;
        private Button btnAddColumn;
        private Button btnRemoveColumn;
        private Button btnCreate;
        private Button btnCancel;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewComboBoxColumn colType;
        private DataGridViewTextBoxColumn colLength;
        private DataGridViewCheckBoxColumn colNotNull;
        private DataGridViewCheckBoxColumn colPk;
        private DataGridViewCheckBoxColumn colAi;
        private DataGridViewTextBoxColumn colDefault;
    }
}