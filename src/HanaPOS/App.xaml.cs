using System.Windows;
using HanaPOS.Services;
using HanaPOS.ViewModels;

namespace HanaPOS;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        AppLogger.Info("HanaPOS 시작");
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            var ex = (Exception)args.ExceptionObject;
            AppLogger.Error("앱 비정상 종료", ex);
        };
        DispatcherUnhandledException += (_, args) =>
        {
            AppLogger.Error("UI 스레드 예외", args.Exception);
            MessageBox.Show(
                $"오류가 발생했습니다.\n\n{args.Exception.Message}\n\n로그: {AppLogger.GetLogPath()}",
                "HanaPOS 오류",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            AppLogger.Error("Task 예외", args.Exception);
            args.SetObserved();
        };

        // 창을 먼저 띄워 사용자가 바로 보이도록 함
        var mainWindow = new ManagerWindow();
        MainWindow = mainWindow;
        mainWindow.Show();
        mainWindow.Activate();

        // DB 초기화는 창 로드 후 비동기로 수행 (블로킹 방지)
        _ = RunStartupInitAsync(mainWindow);
    }

    private async Task RunStartupInitAsync(Window mainWindow)
    {
        try
        {
            var db = ViewModelLocator.GetService<IDatabaseService>();
            await db.EnsureDatabaseAsync();

            var migration = ViewModelLocator.GetService<MigrationService>();
            await migration.EnsureSchemaAsync();

            // 상태 업데이트는 MainViewModel이 윈도우에 바인딩되어 있으므로
            // DB 연결 테스트 결과가 이미 표시됨
        }
        catch (Exception ex)
        {
            AppLogger.Error("DB 초기화", ex);
            mainWindow.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(
                    $"DB 초기화 중 오류가 발생했습니다.\n\n{ex.Message}\n\n로그: {AppLogger.GetLogPath()}",
                    "HanaPOS DB 오류",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            });
        }
    }
}

