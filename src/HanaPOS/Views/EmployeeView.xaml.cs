using System.Windows;
using System.Windows.Controls;

namespace HanaPOS.Views;

public partial class EmployeeView : UserControl
{
    public EmployeeView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            if (DataContext is ViewModels.EmployeeViewModel vm)
                await vm.LoadCommand.ExecuteAsync(null);
        };
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        var w = Window.GetWindow(this) as ManagerWindow;
        w?.ShowContentHome();
    }
}
