using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HanaPOS.Services;
using System.Windows;

namespace HanaPOS.ViewModels;

/// <summary>
/// 메인 창 ViewModel
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly IDatabaseService _databaseService;

    [ObservableProperty]
    private string _title = "HanaPOS - Point of Sale";

    [ObservableProperty]
    private string _statusMessage = "준비됨";

    [ObservableProperty]
    private string _dbStatus = "DB 미연결";

    public MainViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    [RelayCommand]
    private async Task TestDbConnectionAsync()
    {
        StatusMessage = "DB 연결 테스트 중...";
        var ok = await _databaseService.TestConnectionAsync();
        DbStatus = ok ? "DB 연결됨" : "DB 연결 실패 (파일 확인)";
        StatusMessage = ok ? "연결 성공" : "연결 실패";

        if (!ok)
        {
            var dbPath = _databaseService.GetDatabasePath();
            MessageBox.Show(
                "Firebird DB에 연결할 수 없습니다.\n\n" +
                "1. Firebird Server가 실행 중인지 확인하세요.\n" +
                "2. 아래 경로에 prdata.fdb가 있는지 확인하세요:\n" +
                $"   {dbPath}\n" +
                "   (없으면 앱이 자동 생성 시도, 실패 시 해당 위치에 수동 생성)",
                "연결 실패",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
