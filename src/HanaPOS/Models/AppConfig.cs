using System.IO;

namespace HanaPOS.Models;

/// <summary>
/// 애플리케이션 설정 (Firebird 연결 등)
/// </summary>
public class AppConfig
{
    private readonly string _databasePath;

    public AppConfig()
    {
        var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(dataDir);
        _databasePath = Path.Combine(dataDir, "prdata.fdb");
    }

    /// <summary>
    /// Firebird DB 파일 경로 (절대 경로)
    /// </summary>
    public string DatabasePath => _databasePath;

    /// <summary>
    /// Firebird 연결 문자열
    /// DataSource+Port 분리: Windows 경로 C: 와 localhost: 혼동 방지
    /// </summary>
    public string ConnectionString =>
        $"Database={_databasePath.Replace("\\", "/")};DataSource=localhost;Port=3050;User=SYSDBA;Password=masterkey;Connection timeout=15;";
}
