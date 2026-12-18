using MySqlManager.Forms;
using MySqlManager.Db;

namespace MySqlManager
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.ThreadException += (s, e) =>
            {
                ErrorLog.Write(e.Exception, "UI ThreadException");
                MessageBox.Show($"Необработанная ошибка:\n{e.Exception.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                if (ex != null) ErrorLog.Write(ex, "UnhandledException");
                MessageBox.Show($"Критическая ошибка:\n{ex?.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.Run(new ConnectionForm());
        }
    }
}