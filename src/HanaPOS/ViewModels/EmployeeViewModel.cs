using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HanaPOS.Models;
using HanaPOS.Services;

namespace HanaPOS.ViewModels;

public partial class EmployeeViewModel : ObservableObject
{
    private readonly IEmployeeService _employeeService;
    private readonly MigrationService _migrationService;

    [ObservableProperty] private string _code = "";

    public EmployeeViewModel(IEmployeeService employeeService, MigrationService migrationService)
    {
        _employeeService = employeeService;
        _migrationService = migrationService;
    }
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _grade = "STAFF";
    [ObservableProperty] private string _tel = "";
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private bool _working = true;
    [ObservableProperty] private string _optionCol = "";

    [ObservableProperty] private int _selectedId;
    [ObservableProperty] private ObservableCollection<Employee> _employees = [];
    [ObservableProperty] private Employee? _selectedEmployee;
    [ObservableProperty] private ObservableCollection<PermitItem> _permits = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        try
        {
            var list = await _employeeService.GetAllAsync();
            Employees = new ObservableCollection<Employee>(list);
            var names = await _employeeService.GetPermitNamesAsync();
            Permits = new ObservableCollection<PermitItem>(names.Select(n => new PermitItem { Name = n }));
        }
        catch (Exception ex)
        {
            var msg = $"{ex.Message} {ex.InnerException?.Message ?? ""}";
            if (msg.Contains("EMPLOYEES", StringComparison.OrdinalIgnoreCase) || msg.Contains("Table unknown", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    await _migrationService.EnsureSchemaAsync();
                    var list = await _employeeService.GetAllAsync();
                    Employees = new ObservableCollection<Employee>(list);
                    var names = await _employeeService.GetPermitNamesAsync();
                    Permits = new ObservableCollection<PermitItem>(names.Select(n => new PermitItem { Name = n }));
                    return;
                }
                catch (Exception ex2)
                {
                    Services.AppLogger.Error("직원 목록 로드(마이그레이션 재시도 후)", ex2);
                    var logPath = Services.AppLogger.GetLogPath();
                    System.Windows.MessageBox.Show(
                        $"테이블 생성 후 다시 시도해 주세요.\n\n{ex2.Message}\n\n로그: {logPath}",
                        "오류", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
                    return;
                }
            }
            Services.AppLogger.Error("직원 목록 로드", ex);
            var path = Services.AppLogger.GetLogPath();
            System.Windows.MessageBox.Show(
                $"직원 목록 로드 실패: {ex.Message}\n\n로그: {path}",
                "오류", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private async Task LoadPermitsAsync()
    {
        if (string.IsNullOrEmpty(Grade)) return;
        var dict = await _employeeService.GetPermitsByGradeAsync(Grade);
        foreach (var p in Permits)
            p.IsChecked = dict.TryGetValue(p.Name, out var v) && v;
    }

    partial void OnGradeChanged(string value) => _ = LoadPermitsCommand.ExecuteAsync(null);
    partial void OnSelectedEmployeeChanged(Employee? value)
    {
        if (value == null) return;
        Code = value.Code;
        Name = value.Name;
        Password = value.Password ?? "";
        Grade = value.Grade;
        Tel = value.Tel ?? "";
        Email = value.Email ?? "";
        Working = value.Working != 0;
        OptionCol = value.OptionCol ?? "";
        SelectedId = value.Id;
        _ = LoadPermitsCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private void SelectAllPermits() { foreach (var p in Permits) p.IsChecked = true; }

    [RelayCommand]
    private void UnselectAllPermits() { foreach (var p in Permits) p.IsChecked = false; }

    [RelayCommand]
    private void Add()
    {
        ClearForm();
        SelectedEmployee = null;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Code) || string.IsNullOrWhiteSpace(Name))
            return;
        try
        {
        var emp = new Employee
        {
            Id = SelectedId,
            Code = Code.Trim(),
            Name = Name.Trim(),
            Password = string.IsNullOrEmpty(Password) ? null : Password,
            Grade = Grade,
            Tel = string.IsNullOrEmpty(Tel) ? null : Tel,
            Email = string.IsNullOrEmpty(Email) ? null : Email,
            Working = (short)(Working ? 1 : 0),
            OptionCol = string.IsNullOrEmpty(OptionCol) ? null : OptionCol
        };
        var id = await _employeeService.SaveAsync(emp);
        var dict = Permits.ToDictionary(p => p.Name, p => p.IsChecked);
        await _employeeService.SavePermitsAsync(Grade, dict);
        await LoadCommand.ExecuteAsync(null);
        SelectedEmployee = Employees.FirstOrDefault(e => e.Id == id);
        }
        catch (Exception ex)
        {
            Services.AppLogger.Error("직원 저장", ex);
            System.Windows.MessageBox.Show($"저장 실패: {ex.Message}", "오류", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (SelectedId == 0) return;
        try
        {
            await _employeeService.DeleteAsync(SelectedId);
            ClearForm();
            await LoadCommand.ExecuteAsync(null);
        }
        catch (Exception ex)
        {
            Services.AppLogger.Error("직원 삭제", ex);
            System.Windows.MessageBox.Show($"삭제 실패: {ex.Message}", "오류", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Warning);
        }
    }

    private void ClearForm()
    {
        SelectedId = 0;
        Code = "";
        Name = "";
        Password = "";
        Grade = "STAFF";
        Tel = "";
        Email = "";
        Working = true;
        OptionCol = "";
    }
}
