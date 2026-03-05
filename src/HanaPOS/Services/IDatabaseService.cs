using FirebirdSql.Data.FirebirdClient;

namespace HanaPOS.Services;

/// <summary>
/// Firebird 데이터베이스 연결 서비스
/// </summary>
public interface IDatabaseService
{
    /// <summary>
    /// 연결 문자열 반환
    /// </summary>
    string GetConnectionString();

    /// <summary>
    /// DB 파일 경로 반환 (에러 메시지용)
    /// </summary>
    string GetDatabasePath();

    /// <summary>
    /// 새 연결 생성
    /// </summary>
    FbConnection CreateConnection();

    /// <summary>
    /// 연결 테스트
    /// </summary>
    Task<bool> TestConnectionAsync();

    /// <summary>
    /// DB 파일 없으면 생성
    /// </summary>
    Task EnsureDatabaseAsync();
}
