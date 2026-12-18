using MySql.Data.MySqlClient;
using MySqlManager.Db;

namespace MySqlManager.Forms
{
    public partial class ConnectionForm : Form
    {
        public ConnectionForm()
        {
            InitializeComponent();
        }

        // подключение к бд
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (!uint.TryParse(txtPort.Text.Trim(), out uint port))
            {
                MessageBox.Show("Порт должен быть числом.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

			// формирование соединения
            var builder = new MySqlConnectionStringBuilder
            {
                Server = txtHost.Text.Trim(),
                Port = port,
                UserID = txtUser.Text.Trim(),
                Password = txtPassword.Text,
                CharacterSet = "utf8mb4",
                ConnectionTimeout = 10,
                DefaultCommandTimeout = 60,
                Pooling = true,
                MinimumPoolSize = 0,
                MaximumPoolSize = 20
            };

            string connectionString = builder.ConnectionString;

            try
            {
                btnConnect.Enabled = false;
                btnConnect.Text = "Подключение...";

                using var conn = new MySqlConnection(connectionString);
                await conn.OpenAsync();

                DbHelper.ConnectionString = connectionString;

                var main = new MainForm();
                main.Show();
                Hide();
            }
            catch (MySqlException ex)
            {
                string hint = ex.Number switch
                {
                    1045 => "\n\nПодсказка: неверный логин или пароль.",
                    1049 => "\n\nПодсказка: база данных не существует.",
                    2002 or 2003 or 2005 => "\n\nПодсказка: сервер MySQL недоступен. Проверьте хост и порт.",
                    1044 => "\n\nПодсказка: у пользователя нет прав на эту базу.",
                    _ => ""
                };

                ErrorLog.Write($"ConnectionForm: MySQL error {ex.Number} (SqlState={ex.SqlState}): {ex.Message}");

                MessageBox.Show(
                    $"Ошибка подключения:\n{ex.Message}\n\n" +
                    $"Код ошибки MySQL: {ex.Number}\n" +
                    $"SqlState: {ex.SqlState}{hint}",
                    "Ошибка подключения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                ErrorLog.Write($"ConnectionForm: Unexpected error: {ex}");

                MessageBox.Show($"Неожиданная ошибка:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConnect.Enabled = true;
                btnConnect.Text = "Подключиться";
            }
        }
    }
}