using System.Text.Json;

namespace MySqlManager.Db;

public class AppSettings
{
    // свойства настроек
    public bool DarkTheme { get; set; } = false;
    public float FontSize { get; set; } = 9f;
    public bool ProcessAutoRefresh { get; set; } = false;

    // путь к файлу настроек
    private static string FilePath
    {
        get
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MySqlManager");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "settings.json");
        }
    }

    // singleton текущих настроек
    private static AppSettings? _current;

    // возвращает текущий экземпляр настроек, загружает при первом обращении
    public static AppSettings Current
    {
        get
        {
            if (_current == null)
                _current = Load();
            return _current;
        }
    }

    // загрузка и сохранение

    // загружает настройки из файла, при ошибке возвращает дефолтные
    private static AppSettings Load()
    {
        try
        {
            if (!File.Exists(FilePath))
                return new AppSettings();

            string json = File.ReadAllText(FilePath);
            var settings = JsonSerializer.Deserialize<AppSettings>(json);
            return settings ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    // сохраняет текущие настройки в файл, ошибки сохранения игнорируются
    public void Save()
    {
        try
        {
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(FilePath, json);
        }
        catch
        {
        }
    }
}