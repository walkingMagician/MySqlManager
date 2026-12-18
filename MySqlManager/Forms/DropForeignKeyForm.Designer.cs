namespace MySqlManager.Forms
{
    partial class DropForeignKeyForm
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
            lblListLabel = new Label();
            listFks = new ListBox();
            lblHint = new Label();
            btnDrop = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblListLabel
            // 
            lblListLabel.AutoSize = true;
            lblListLabel.Location = new Point(20, 22);
            lblListLabel.Name = "lblListLabel";
            lblListLabel.Size = new Size(173, 15);
            lblListLabel.TabIndex = 0;
            lblListLabel.Text = "Существующие внешние ключи:";
            // 
            // listFks
            // 
            listFks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listFks.FormattingEnabled = true;
            listFks.Location = new Point(20, 45);
            listFks.Name = "listFks";
            listFks.Size = new Size(460, 169);
            listFks.TabIndex = 1;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblHint.AutoSize = true;
            lblHint.ForeColor = SystemColors.GrayText;
            lblHint.Location = new Point(20, 232);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(242, 15);
            lblHint.TabIndex = 2;
            lblHint.Text = "(выберите FK из списка и нажмите «Удалить»)";
            // 
            // btnDrop
            // 
            btnDrop.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDrop.BackColor = SystemColors.Control;
            btnDrop.Location = new Point(260, 255);
            btnDrop.Name = "btnDrop";
            btnDrop.Size = new Size(100, 25);
            btnDrop.TabIndex = 3;
            btnDrop.Text = "Удалить";
            btnDrop.UseVisualStyleBackColor = false;
            btnDrop.Click += btnDrop_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(370, 255);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 25);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // DropForeignKeyForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(504, 281);
            Controls.Add(btnCancel);
            Controls.Add(btnDrop);
            Controls.Add(lblHint);
            Controls.Add(listFks);
            Controls.Add(lblListLabel);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(450, 280);
            Name = "DropForeignKeyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Удаление внешнего ключа";
            Load += DropForeignKeyForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblListLabel;
        private ListBox listFks;
        private Label lblHint;
        private Button btnDrop;
        private Button btnCancel;
    }
}