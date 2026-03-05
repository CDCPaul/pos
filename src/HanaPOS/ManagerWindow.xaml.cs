using System.Windows;
using HanaPOS.ViewModels;
using HanaPOS.Views;

namespace HanaPOS;

/// <summary>
/// 매니저 프로그램 메인 윈도우 (Ref/Manager 슬라이드2 레이아웃)
/// </summary>
public partial class ManagerWindow : Window
{
    private readonly MainViewModel _mainVm;
    private object? _homeContent;

    public ManagerWindow()
    {
        InitializeComponent();
        _mainVm = ViewModelLocator.Main;
        DataContext = _mainVm;
        ShowContentHome();
    }

    public void ShowContentHome()
    {
        if (_homeContent == null)
        {
            var home = new HomeView { DataContext = _mainVm };
            _homeContent = home;
        }
        ContentArea.Content = _homeContent;
        StatusBar_Set("준비됨");
    }

    public void ShowEmployee()
    {
        var vm = ViewModelLocator.GetService<EmployeeViewModel>();
        ContentArea.Content = new EmployeeView { DataContext = vm };
        StatusBar_Set("직원/권한 관리");
    }

    public void ShowVendor()
    {
        var vm = ViewModelLocator.GetService<VendorViewModel>();
        ContentArea.Content = new VendorView { DataContext = vm };
        StatusBar_Set("공급업체 / 상품분류");
    }

    public void ShowPosConfig()
    {
        var vm = ViewModelLocator.GetService<PosConfigViewModel>();
        ContentArea.Content = new PosConfigView { DataContext = vm };
        StatusBar_Set("POS 설정");
    }

    public void ShowReceiptTitle()
    {
        var vm = ViewModelLocator.GetService<ReceiptTitleViewModel>();
        ContentArea.Content = new ReceiptTitleView { DataContext = vm };
        StatusBar_Set("영수증 타이틀");
    }

    public void ShowMasterPlu()
    {
        var vm = ViewModelLocator.GetService<MasterPluViewModel>();
        ContentArea.Content = new MasterPluView { DataContext = vm };
        StatusBar_Set("상품 마스터");
    }

    public void OpenPos()
    {
        var pos = new PosMainWindow();
        pos.Show();
        var customer = new CustomerDisplayWindow();
        customer.Owner = pos;
        customer.Left = pos.Left + pos.Width + 8;
        customer.Top = pos.Top;
        customer.Show();
    }

    private void MenuEmployee_Click(object sender, RoutedEventArgs e) => ShowEmployee();
    private void MenuVendor_Click(object sender, RoutedEventArgs e) => ShowVendor();
    private void MenuPosConfig_Click(object sender, RoutedEventArgs e) => ShowPosConfig();
    private void MenuReceiptTitle_Click(object sender, RoutedEventArgs e) => ShowReceiptTitle();
    private void MenuMasterPlu_Click(object sender, RoutedEventArgs e) => ShowMasterPlu();
    private void MenuClose_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
    private void MenuOpenPos_Click(object sender, RoutedEventArgs e) => OpenPos();

    private void StatusBar_Set(string msg) => _mainVm.StatusMessage = msg;
}
