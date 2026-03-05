using System.IO;
using FirebirdSql.Data.FirebirdClient;
using HanaPOS.Models;

namespace HanaPOS.Services;

/// <summary>
/// Firebird 데이터베이스 연결 서비스 구현
/// </summary>
public class DatabaseService : IDatabaseService
{
    private readonly AppConfig _config;

    public DatabaseService(AppConfig config)
    {
        _config = config;
    }

    public string GetConnectionString() => _config.ConnectionString;

    public string GetDatabasePath() => _config.DatabasePath;

    public FbConnection CreateConnection()
    {
        return new FbConnection(GetConnectionString());
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            // DB 파일이 없으면 새로 생성
            if (!File.Exists(_config.DatabasePath))
            {
                FbConnection.CreateDatabase(GetConnectionString(), overwrite: false);
            }

            await using var conn = CreateConnection();
            await conn.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task EnsureDatabaseAsync()
    {
        if (!File.Exists(_config.DatabasePath))
            FbConnection.CreateDatabase(GetConnectionString(), overwrite: false);
        await using var conn = CreateConnection();
        await conn.OpenAsync();
    }
}
