using System.IO;
using FirebirdSql.Data.FirebirdClient;
using HanaPOS.Models;

namespace HanaPOS.Services;

/// <summary>
/// DB 스키마 마이그레이션 서비스
/// </summary>
public class MigrationService
{
    private readonly IDatabaseService _db;

    public MigrationService(IDatabaseService db)
    {
        _db = db;
    }

    /// <summary>
    /// 스키마 및 마이그레이션 적용 (001, 002, ... 순차 실행)
    /// </summary>
    public async Task EnsureSchemaAsync()
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();

        var migrationsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Migrations");
        if (!Directory.Exists(migrationsDir))
        {
            AppLogger.Warn("EnsureSchema: Migrations 폴더 없음");
            return;
        }

        var sqlFiles = Directory.GetFiles(migrationsDir, "*.sql").OrderBy(f => Path.GetFileName(f)).ToArray();
        AppLogger.Info($"EnsureSchema: {sqlFiles.Length}개 마이그레이션, DB={_db.GetDatabasePath()}");

        foreach (var sqlPath in sqlFiles)
        {
            var sql = await File.ReadAllTextAsync(sqlPath);
            sql = System.Text.RegularExpressions.Regex.Replace(sql, @"/\*[\s\S]*?\*/", "");
            var statements = sql
                .Split(new[] { ";\r\n", ";\n", ";" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0 && !s.StartsWith("--"))
                .ToArray();

            var idx = 0;
            foreach (var stmt in statements)
            {
                if (string.IsNullOrWhiteSpace(stmt)) continue;
                idx++;
                var preview = stmt.Length > 60 ? stmt[..60] + "..." : stmt;
                try
                {
                    await using var cmd = new FbCommand(stmt, conn);
                    await cmd.ExecuteNonQueryAsync();
                }
                catch (FbException ex) when (
                    (ex.Message?.Contains("already exists", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (ex.Message?.Contains("duplicate value", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (ex.Message?.Contains("DEFINE GENERATOR failed", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (ex.Message?.Contains("violation of PRIMARY", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (ex.Message?.Contains("violation of UNIQUE", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (ex.Message?.Contains("attempt to define column", StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (ex.Message?.Contains("column already exists", StringComparison.OrdinalIgnoreCase) ?? false))
                {
                    AppLogger.Info($"EnsureSchema: 문장 {idx} 무시(이미 존재): {preview}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"EnsureSchema: 문장 {idx} 실패: {preview}", ex);
                    throw;
                }
            }
            AppLogger.Info($"EnsureSchema: {Path.GetFileName(sqlPath)} 완료, {idx}개 문장");
        }
    }

    private static async Task<bool> TableExistsAsync(FbConnection conn, string tableName)
    {
        var sql = """
            SELECT 1 FROM RDB$RELATIONS
            WHERE RDB$RELATION_NAME = @name AND RDB$SYSTEM_FLAG = 0
            """;
        await using var cmd = new FbCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", tableName.ToUpperInvariant());
        var obj = await cmd.ExecuteScalarAsync();
        return obj != null && obj != DBNull.Value;
    }
}
