using System.Data;
using MySql.Data.MySqlClient;

namespace MySqlManager.Db;

// проверка целостности внешних ключей поиск orphan-записей/сирот
public static class ForeignKeyChecker
{
    // описание одного fk
    public record FkInfo(
        string ConstraintName,
        string Table,
        string Column,
        string RefTable,
        string RefColumn);

    // результат проверки fk
    public record FkCheckResult(
        string ConstraintName,
        string Table,
        string Column,
        string RefTable,
        string RefColumn,
        long OrphanCount);

    // получает список всех fk в базе
    public static async Task<List<FkInfo>> GetForeignKeysAsync(string database, CancellationToken ct = default)
    {
        string sql = @"
            SELECT CONSTRAINT_NAME, TABLE_NAME, COLUMN_NAME,
                   REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME
            FROM information_schema.KEY_COLUMN_USAGE
            WHERE TABLE_SCHEMA = @db
              AND REFERENCED_TABLE_NAME IS NOT NULL
            ORDER BY TABLE_NAME, CONSTRAINT_NAME, ORDINAL_POSITION;";

        var list = new List<FkInfo>();

        using var conn = await DbHelper.OpenConnectionAsync(database, ct);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@db", database);

        using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            list.Add(new FkInfo(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4)));
        }

        return list;
    }

    // проверяет конкретный fk и возвращает число orphan-записей
    public static async Task<long> CountOrphansAsync(string database, FkInfo fk, CancellationToken ct = default)
    {
        string sql = $@"
            SELECT COUNT(*)
            FROM `{fk.Table}` c
            LEFT JOIN `{fk.RefTable}` p
                ON c.`{fk.Column}` = p.`{fk.RefColumn}`
            WHERE c.`{fk.Column}` IS NOT NULL
              AND p.`{fk.RefColumn}` IS NULL;";

        using var conn = await DbHelper.OpenConnectionAsync(database, ct);
        using var cmd = new MySqlCommand(sql, conn);

        object? result = await cmd.ExecuteScalarAsync(ct);
        if (result == null || result == DBNull.Value) return 0;

        return Convert.ToInt64(result);
    }

    // проверяет все fk в базе и возвращает список результатов
    public static async Task<List<FkCheckResult>> CheckAllAsync(string database, IProgress<int>? progress = null, CancellationToken ct = default)
    {
        var fks = await GetForeignKeysAsync(database, ct);
        var results = new List<FkCheckResult>();

        int index = 0;
        foreach (var fk in fks)
        {
            ct.ThrowIfCancellationRequested();
            progress?.Report(++index);

            long orphans = await CountOrphansAsync(database, fk, ct);
            results.Add(new FkCheckResult(
                fk.ConstraintName,
                fk.Table,
                fk.Column,
                fk.RefTable,
                fk.RefColumn,
                orphans));
        }

        return results;
    }
}