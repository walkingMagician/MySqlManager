using System.Text;

namespace MySqlManager.Db;

public static class SqlHistory
{
    private const int MaxItems = 200; // максимальное кол-во записи в файл
    private static readonly List<string> _items = new();
    private static bool _loaded = false;

    // путь к файлу истории
    private static string FilePath
    {
        get
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MySqlManager");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "sql_history.txt");
        }
    }

    // текущий список истории от старых к новым
    public static IReadOnlyList<string> Items
    {
        get
        {
            EnsureLoaded();
            return _items;
        }
    }

    // добавляет запрос в историю пустые дубликаты и use-запросы игнорируются
    public static void Add(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql)) return;

        sql = sql.Trim();
        if (sql.Length == 0) return;

        if (sql.StartsWith("USE ", StringComparison.OrdinalIgnoreCase)) return;

        EnsureLoaded();

        if (_items.Count > 0 && _items[^1] == sql) return;

        int existing = _items.IndexOf(sql);
        if (existing >= 0) _items.RemoveAt(existing);

        _items.Add(sql);

        while (_items.Count > MaxItems)
            _items.RemoveAt(0);

        Save();
    }

    // загружает историю из файла при первом обращении
    private static void EnsureLoaded()
    {
        if (_loaded) return;
        _loaded = true;

        try
        {
            if (!File.Exists(FilePath)) return;

            // каждая запись — одна строка
            // внутри запроса \n заменён на \u2028 - ошибка comboBox
            foreach (var rawLine in File.ReadAllLines(FilePath, Encoding.UTF8))
            {
                string decoded = rawLine.Replace('\u2028', '\n').Trim();
                if (decoded.Length == 0) continue;

                if (_items.Count > 0 && _items[^1] == decoded) continue;
                _items.Add(decoded);
            }

            while (_items.Count > MaxItems)
                _items.RemoveAt(0);
        }
        catch
        {
            _items.Clear();
        }
    }

    // сохраняет историю в файл
    private static void Save()
    {
        try
        {
            var sb = new StringBuilder();
            foreach (var item in _items)
            {
                sb.AppendLine(item.Replace('\n', '\u2028'));
            }
            File.WriteAllText(FilePath, sb.ToString(), Encoding.UTF8);
        }
        catch
        {
        }
    }
}