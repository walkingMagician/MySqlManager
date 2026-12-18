namespace MySqlManager.Forms
{
    partial class ConnectionForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConnectionForm));
            lblHost = new Label();
            txtHost = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnConnect = new Button();
            SuspendLayout();
            // 
            // lblHost
            // 
            lblHost.AutoSize = true;
            lblHost.Location = new Point(20, 25);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(34, 15);
            lblHost.TabIndex = 0;
            lblHost.Text = "Хост:";
            // 
            // txtHost
            // 
            txtHost.Location = new Point(130, 22);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(250, 21);
            txtHost.TabIndex = 1;
            txtHost.Text = "localhost";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(20, 65);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(37, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Порт:";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(130, 62);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(250, 21);
            txtPort.TabIndex = 3;
            txtPort.Text = "3306";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(20, 105);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(81, 15);
            lblUser.TabIndex = 4;
            lblUser.Text = "Пользователь:";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(130, 102);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(250, 21);
            txtUser.TabIndex = 5;
            txtUser.Text = "root";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(20, 145);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(49, 15);
            lblPassword.TabIndex = 6;
            lblPassword.Text = "Пароль:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(130, 142);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(250, 21);
            txtPassword.TabIndex = 7;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(130, 197);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(150, 32);
            btnConnect.TabIndex = 8;
            btnConnect.Text = "Подключиться";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // ConnectionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 241);
            Controls.Add(btnConnect);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(txtPort);
            Controls.Add(lblPort);
            Controls.Add(txtHost);
            Controls.Add(lblHost);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConnectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Подключение к MySQL";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHost;
        private TextBox txtHost;
        private Label lblPort;
        private TextBox txtPort;
        private Label lblUser;
        private TextBox txtUser;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnConnect;
    }
}
