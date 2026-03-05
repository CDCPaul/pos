using System.Windows;
using System.Windows.Controls;

namespace HanaPOS.Views;

public partial class VendorView : UserControl
{
    public VendorView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is ViewModels.VendorViewModel vm)
                await vm.LoadCommand.ExecuteAsync(null);
        };
    }

    private void Close_Click(object sender, RoutedEventArgs e) =>
        (Window.GetWindow(this) as ManagerWindow)?.ShowContentHome();
}
