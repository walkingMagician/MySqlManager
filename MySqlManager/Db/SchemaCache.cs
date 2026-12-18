using System.Data;

namespace MySqlManager.Db;

// кэш структуры таблиц в памяти на сессию ключ — (database, table)
// сбросить через ddl/refresh через clear()
public static class SchemaCache
{
    private static readonly Dictionary<string, DataTable> _cache = new();

    // формирует ключ для кэша
    private static string MakeKey(string database, string table) => $"{database}\u0001{table}";

    // получаем структуру таблицы из кэша
    public static bool TryGet(string database, string table, out DataTable? structure)
    {
        return _cache.TryGetValue(MakeKey(database, table), out structure);
    }

    // сохранения структуры таблицы в кэш
    public static void Set(string database, string table, DataTable structure)
    {
        _cache[MakeKey(database, table)] = structure;
    }

    // очищает весь кэш
    public static void Clear()
    {
        _cache.Clear();
    }

    // удаляет структуру конкретной таблицы из кэша
    public static void Remove(string database, string table)
    {
        _cache.Remove(MakeKey(database, table));
    }
}