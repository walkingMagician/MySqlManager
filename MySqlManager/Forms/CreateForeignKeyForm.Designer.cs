using MySqlManager.Db;
using System.Data;

namespace MySqlManager.Forms
{
    partial class CreateForeignKeyForm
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
            lblFkName = new Label();
            lblFkNameHint = new Label();
            lblSeparator1 = new Label();
            lblLocalColumn = new Label();
            lblRefTable = new Label();
            txtFkName = new TextBox();
            lblSeparator2 = new Label();
            comboLocalColumn = new ComboBox();
            comboRefTable = new ComboBox();
            lblRefColumn = new Label();
            comboRefColumn = new ComboBox();
            lblOnDelete = new Label();
            lblOnUpdate = new Label();
            comboOnDelete = new ComboBox();
            comboOnUpdate = new ComboBox();
            btnCreate = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblFkName
            // 
            lblFkName.AutoSize = true;
            lblFkName.Location = new Point(20, 22);
            lblFkName.Name = "lblFkName";
            lblFkName.Size = new Size(51, 15);
            lblFkName.TabIndex = 0;
            lblFkName.Text = "Имя FK:";
            // 
            // lblFkNameHint
            // 
            lblFkNameHint.AutoSize = true;
            lblFkNameHint.ForeColor = SystemColors.GrayText;
            lblFkNameHint.Location = new Point(20, 66);
            lblFkNameHint.Name = "lblFkNameHint";
            lblFkNameHint.Size = new Size(216, 15);
            lblFkNameHint.TabIndex = 1;
            lblFkNameHint.Text = "(можно изменить, по умолчанию — авто)";
            // 
            // lblSeparator1
            // 
            lblSeparator1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSeparator1.BorderStyle = BorderStyle.Fixed3D;
            lblSeparator1.Location = new Point(20, 95);
            lblSeparator1.Name = "lblSeparator1";
            lblSeparator1.Size = new Size(460, 2);
            lblSeparator1.TabIndex = 2;
            // 
            // lblLocalColumn
            // 
            lblLocalColumn.AutoSize = true;
            lblLocalColumn.Location = new Point(20, 110);
            lblLocalColumn.Name = "lblLocalColumn";
            lblLocalColumn.Size = new Size(149, 15);
            lblLocalColumn.TabIndex = 3;
            lblLocalColumn.Text = "Колонка в текущей таблице:";
            // 
            // lblRefTable
            // 
            lblRefTable.AutoSize = true;
            lblRefTable.Location = new Point(20, 165);
            lblRefTable.Name = "lblRefTable";
            lblRefTable.Size = new Size(121, 15);
            lblRefTable.TabIndex = 4;
            lblRefTable.Text = "Ссылается на таблицу:";
            // 
            // txtFkName
            // 
            txtFkName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFkName.Location = new Point(20, 42);
            txtFkName.Name = "txtFkName";
            txtFkName.Size = new Size(460, 21);
            txtFkName.TabIndex = 5;
            // 
            // lblSeparator2
            // 
            lblSeparator2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSeparator2.BorderStyle = BorderStyle.Fixed3D;
            lblSeparator2.Location = new Point(20, 280);
            lblSeparator2.Name = "lblSeparator2";
            lblSeparator2.Size = new Size(460, 2);
            lblSeparator2.TabIndex = 6;
            // 
            // comboLocalColumn
            // 
            comboLocalColumn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboLocalColumn.DropDownStyle = ComboBoxStyle.DropDownList;
            comboLocalColumn.FormattingEnabled = true;
            comboLocalColumn.Location = new Point(20, 130);
            comboLocalColumn.Name = "comboLocalColumn";
            comboLocalColumn.Size = new Size(460, 23);
            comboLocalColumn.TabIndex = 7;
            comboLocalColumn.SelectedIndexChanged += comboLocalColumn_SelectedIndexChanged;
            // 
            // comboRefTable
            // 
            comboRefTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboRefTable.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRefTable.FormattingEnabled = true;
            comboRefTable.Location = new Point(20, 185);
            comboRefTable.Name = "comboRefTable";
            comboRefTable.Size = new Size(460, 23);
            comboRefTable.TabIndex = 8;
            comboRefTable.SelectedIndexChanged += comboRefTable_SelectedIndexChanged;
            // 
            // lblRefColumn
            // 
            lblRefColumn.AutoSize = true;
            lblRefColumn.Location = new Point(20, 220);
            lblRefColumn.Name = "lblRefColumn";
            lblRefColumn.Size = new Size(122, 15);
            lblRefColumn.TabIndex = 9;
            lblRefColumn.Text = "Ссылается на колонку:";
            // 
            // comboRefColumn
            // 
            comboRefColumn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboRefColumn.DropDownStyle = ComboBoxStyle.DropDownList;
            comboRefColumn.FormattingEnabled = true;
            comboRefColumn.Location = new Point(20, 240);
            comboRefColumn.Name = "comboRefColumn";
            comboRefColumn.Size = new Size(460, 23);
            comboRefColumn.TabIndex = 10;
            // 
            // lblOnDelete
            // 
            lblOnDelete.AutoSize = true;
            lblOnDelete.Location = new Point(20, 300);
            lblOnDelete.Name = "lblOnDelete";
            lblOnDelete.Size = new Size(76, 15);
            lblOnDelete.TabIndex = 11;
            lblOnDelete.Text = "ON DELETE:";
            // 
            // lblOnUpdate
            // 
            lblOnUpdate.AutoSize = true;
            lblOnUpdate.Location = new Point(280, 300);
            lblOnUpdate.Name = "lblOnUpdate";
            lblOnUpdate.Size = new Size(79, 15);
            lblOnUpdate.TabIndex = 12;
            lblOnUpdate.Text = "ON UPDATE:";
            // 
            // comboOnDelete
            // 
            comboOnDelete.DropDownStyle = ComboBoxStyle.DropDownList;
            comboOnDelete.FormattingEnabled = true;
            comboOnDelete.Location = new Point(20, 320);
            comboOnDelete.Name = "comboOnDelete";
            comboOnDelete.Size = new Size(200, 23);
            comboOnDelete.TabIndex = 13;
            // 
            // comboOnUpdate
            // 
            comboOnUpdate.DropDownStyle = ComboBoxStyle.DropDownList;
            comboOnUpdate.FormattingEnabled = true;
            comboOnUpdate.Location = new Point(280, 320);
            comboOnUpdate.Name = "comboOnUpdate";
            comboOnUpdate.Size = new Size(200, 23);
            comboOnUpdate.TabIndex = 14;
            // 
            // btnCreate
            // 
            btnCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCreate.Location = new Point(240, 355);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(110, 23);
            btnCreate.TabIndex = 15;
            btnCreate.Text = "Создать";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(370, 355);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 23);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // CreateForeignKeyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(504, 381);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(comboOnUpdate);
            Controls.Add(comboOnDelete);
            Controls.Add(lblOnUpdate);
            Controls.Add(lblOnDelete);
            Controls.Add(comboRefColumn);
            Controls.Add(lblRefColumn);
            Controls.Add(comboRefTable);
            Controls.Add(comboLocalColumn);
            Controls.Add(lblSeparator2);
            Controls.Add(txtFkName);
            Controls.Add(lblRefTable);
            Controls.Add(lblLocalColumn);
            Controls.Add(lblSeparator1);
            Controls.Add(lblFkNameHint);
            Controls.Add(lblFkName);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(480, 380);
            Name = "CreateForeignKeyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление внешнего ключа";
            Load += CreateForeignKeyForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFkName;
        private Label lblFkNameHint;
        private Label lblSeparator1;
        private Label lblLocalColumn;
        private Label lblRefTable;
        private TextBox txtFkName;
        private Label lblSeparator2;
        private ComboBox comboLocalColumn;
        private ComboBox comboRefTable;
        private Label lblRefColumn;
        private ComboBox comboRefColumn;
        private Label lblOnDelete;
        private Label lblOnUpdate;
        private ComboBox comboOnDelete;
        private ComboBox comboOnUpdate;
        private Button btnCreate;
        private Button btnCancel;
    }
}