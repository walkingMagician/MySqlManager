using MySql.Data.MySqlClient;
using System.Data;

namespace MySqlManager.Db;

public static class DbHelper
{
    // строка подключения без базы, заполняется в ConnectionForm
    public static string ConnectionString { get; set; } = "";

    // собирает строку подключения к конкретной бд, если database пустой — к дефолтной
    public static string BuildConnectionString(string? database = null)
    {
        if (string.IsNullOrWhiteSpace(ConnectionString))
            throw new InvalidOperationException("ConnectionString не задан.");

        var builder = new MySqlConnectionStringBuilder(ConnectionString);
        if (!string.IsNullOrEmpty(database))
            builder.Database = database;

        return builder.ConnectionString;
    }


    // открывает асинхронное подключение к бд
    public static async Task<MySqlConnection> OpenConnectionAsync(string? database = null, CancellationToken ct = default)
    {
        var conn = new MySqlConnection(BuildConnectionString(database));
        await conn.OpenAsync(ct).ConfigureAwait(false);
        return conn;
    }

    // выполняет select-запрос и возвращает datatable, не блокирует ui-поток
    public static async Task<DataTable> QueryAsync(string sql, string? database = null, CancellationToken ct = default)
    {
        using var conn = await OpenConnectionAsync(database, ct).ConfigureAwait(false);
        using var cmd = new MySqlCommand(sql, conn);
        using var adapter = new MySqlDataAdapter(cmd);

        var table = new DataTable();
        await Task.Run(() => adapter.Fill(table), ct).ConfigureAwait(false);
        return table;
    }

    // выполняет insert/update/ddl и возвращает число затронутых строк
    public static async Task<int> ExecuteAsync(string sql, string? database = null, CancellationToken ct = default)
    {
        using var conn = await OpenConnectionAsync(database, ct).ConfigureAwait(false);
        using var cmd = new MySqlCommand(sql, conn);
        return await cmd.ExecuteNonQueryAsync(ct).ConfigureAwait(false);
    }

    // получает список баз данных
    public static async Task<List<string>> GetDatabasesAsync(CancellationToken ct = default)
    {
        var list = new List<string>();
        using var conn = await OpenConnectionAsync(null, ct).ConfigureAwait(false);
        using var cmd = new MySqlCommand("SHOW DATABASES", conn);
        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
            list.Add(reader.GetString(0));
        return list;
    }

    // получает список таблиц в указанной базе
    public static async Task<List<string>> GetTablesAsync(string database, CancellationToken ct = default)
    {
        var list = new List<string>();
        using var conn = await OpenConnectionAsync(database, ct).ConfigureAwait(false);
        using var cmd = new MySqlCommand("SHOW TABLES", conn);
        using var reader = await cmd.ExecuteReaderAsync(ct).ConfigureAwait(false);
        while (await reader.ReadAsync(ct).ConfigureAwait(false))
            list.Add(reader.GetString(0));
        return list;
    }

    // проверяет существует ли таблица в текущей бд
    public static async Task<bool> TableExistsAsync(string database, string table, CancellationToken ct = default)
    {
        using var conn = await OpenConnectionAsync(null, ct).ConfigureAwait(false);
        using var cmd = new MySqlCommand(
            "SEELCT COUNT(*) FROM informayion_schema.TABLES " +
            "WHERE TABLE_SCHEMA = @db AND TABLE_NAME = @tbl", conn);

        cmd.Parameters.AddWithValue("@db", database);
        cmd.Parameters.AddWithValue("@tdl", table);
        object? result = await cmd.ExecuteScalarAsync(ct).ConfigureAwait(false);
        
        return result != null && Convert.ToInt64(result) > 0;
    }

}