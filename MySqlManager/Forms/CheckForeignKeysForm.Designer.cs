namespace MySqlManager.Forms
{
    partial class CheckForeignKeysForm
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
            panelFkTop = new Panel();
            btnCheck = new Button();
            lblFkProgress = new Label();
            lblFkInfo = new Label();
            gridFk = new DataGridView();
            panelFkBottom = new Panel();
            btnClose = new Button();
            btnShowOrphans = new Button();
            panelFkTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridFk).BeginInit();
            panelFkBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelFkTop
            // 
            panelFkTop.Controls.Add(btnCheck);
            panelFkTop.Controls.Add(lblFkProgress);
            panelFkTop.Controls.Add(lblFkInfo);
            panelFkTop.Dock = DockStyle.Top;
            panelFkTop.Location = new Point(0, 0);
            panelFkTop.Name = "panelFkTop";
            panelFkTop.Size = new Size(734, 60);
            panelFkTop.TabIndex = 0;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(10, 32);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(120, 26);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "Проверить";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // lblFkProgress
            // 
            lblFkProgress.AutoSize = true;
            lblFkProgress.Location = new Point(140, 37);
            lblFkProgress.Name = "lblFkProgress";
            lblFkProgress.Size = new Size(0, 15);
            lblFkProgress.TabIndex = 1;
            // 
            // lblFkInfo
            // 
            lblFkInfo.AutoSize = true;
            lblFkInfo.Location = new Point(10, 8);
            lblFkInfo.Name = "lblFkInfo";
            lblFkInfo.Size = new Size(100, 15);
            lblFkInfo.TabIndex = 0;
            lblFkInfo.Text = "База: (не выбрана)";
            // 
            // gridFk
            // 
            gridFk.AllowUserToAddRows = false;
            gridFk.AllowUserToDeleteRows = false;
            gridFk.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridFk.Dock = DockStyle.Fill;
            gridFk.Location = new Point(0, 60);
            gridFk.MultiSelect = false;
            gridFk.Name = "gridFk";
            gridFk.ReadOnly = true;
            gridFk.RowHeadersVisible = false;
            gridFk.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFk.Size = new Size(734, 351);
            gridFk.TabIndex = 1;
            gridFk.SelectionChanged += gridFk_SelectionChanged;
            // 
            // panelFkBottom
            // 
            panelFkBottom.Controls.Add(btnClose);
            panelFkBottom.Controls.Add(btnShowOrphans);
            panelFkBottom.Dock = DockStyle.Bottom;
            panelFkBottom.Location = new Point(0, 371);
            panelFkBottom.Name = "panelFkBottom";
            panelFkBottom.Size = new Size(734, 40);
            panelFkBottom.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(630, 6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 28);
            btnClose.TabIndex = 1;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnShowOrphans
            // 
            btnShowOrphans.Enabled = false;
            btnShowOrphans.Location = new Point(10, 6);
            btnShowOrphans.Name = "btnShowOrphans";
            btnShowOrphans.Size = new Size(200, 28);
            btnShowOrphans.TabIndex = 0;
            btnShowOrphans.Text = "Показать сироты (SELECT)";
            btnShowOrphans.UseVisualStyleBackColor = true;
            btnShowOrphans.Click += btnShowOrphans_Click;
            // 
            // CheckForeignKeysForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 411);
            Controls.Add(panelFkBottom);
            Controls.Add(gridFk);
            Controls.Add(panelFkTop);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimumSize = new Size(600, 400);
            Name = "CheckForeignKeysForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Проверка внешних ключей";
            FormClosing += CheckForeignKeysForm_FormClosing;
            Load += CheckForeignKeysForm_Load;
            panelFkTop.ResumeLayout(false);
            panelFkTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridFk).EndInit();
            panelFkBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFkTop;
        private Button btnCheck;
        private Label lblFkProgress;
        private Label lblFkInfo;
        private DataGridView gridFk;
        private Panel panelFkBottom;
        private Button btnClose;
        private Button btnShowOrphans;
    }
}