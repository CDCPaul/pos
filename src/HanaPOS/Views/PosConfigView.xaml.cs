using System.Windows;
using System.Windows.Controls;

namespace HanaPOS.Views;

public partial class PosConfigView : UserControl
{
    public PosConfigView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is ViewModels.PosConfigViewModel vm)
                await vm.LoadCommand.ExecuteAsync(null);
        };
    }

    private void ReceiptTitle_Click(object sender, RoutedEventArgs e) =>
        (Window.GetWindow(this) as ManagerWindow)?.ShowReceiptTitle();

    private void Close_Click(object sender, RoutedEventArgs e) =>
        (Window.GetWindow(this) as ManagerWindow)?.ShowContentHome();
}
