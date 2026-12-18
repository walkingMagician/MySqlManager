using System.Text;

namespace MySqlManager.Db;

// лог ошибок %LocalAppData%\MySqlManager\logs\errors.log
// .jld если файл больше > 1мб
public static class ErrorLog
{
    private static readonly object _lock = new();
    private const long MaxFileSize = 1024 * 1024;

    // путь к файлу лога
    private static string LogFilePath
    {
        get
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MySqlManager", "logs");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "errors.log");
        }
    }

    // записывает строку в лог с ротацией файла
    public static void Write(string message)
    {
        try
        {
            lock (_lock)
            {
                string path = LogFilePath;

                // если файл слишком большой — переименовываем в .old
                if (File.Exists(path))
                {
                    var info = new FileInfo(path);
                    if (info.Length > MaxFileSize)
                    {
                        string oldPath = path + ".old";
                        if (File.Exists(oldPath)) File.Delete(oldPath);
                        File.Move(path, oldPath);
                    }
                }

                string line =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";

                File.AppendAllText(path, line, Encoding.UTF8);
            }
        }
        catch
        {
        }
    }

    // записывает исключение в лог
    public static void Write(Exception ex, string? context = null)
    {
        string prefix = string.IsNullOrWhiteSpace(context) ? "" : $"{context}: ";
        Write($"{prefix}{ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}");
    }
}