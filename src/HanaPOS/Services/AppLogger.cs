using System.IO;

namespace HanaPOS.Services;

/// <summary>
/// 앱 로그 기록 (크래시/에러 진단용)
/// </summary>
public static class AppLogger
{
    private static readonly string LogPath;
    private static readonly object Lock = new();

    static AppLogger()
    {
        var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(dir);
        LogPath = Path.Combine(dir, "HanaPOS.log");
    }

    public static void Log(string level, string message, Exception? ex = null)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
        if (ex != null)
            line += $"\n  {ex.GetType().Name}: {ex.Message}\n  {ex.StackTrace}";
        try { Console.WriteLine($"[{level}] {message}"); if (ex != null) Console.WriteLine($"  {ex.Message}"); } catch { }
        lock (Lock)
        {
            try { File.AppendAllText(LogPath, line + "\n\n"); }
            catch { }
        }
    }

    public static void Error(string message, Exception? ex = null) => Log("ERROR", message, ex);
    public static void Warn(string message, Exception? ex = null) => Log("WARN", message, ex);
    public static void Info(string message) => Log("INFO", message);

    public static string GetLogPath() => LogPath;
}
