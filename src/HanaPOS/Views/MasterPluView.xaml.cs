using System.Windows;
using System.Windows.Controls;

namespace HanaPOS.Views;

public partial class MasterPluView : UserControl
{
    public MasterPluView() => InitializeComponent();

    private void Close_Click(object sender, RoutedEventArgs e) =>
        (Window.GetWindow(this) as ManagerWindow)?.ShowContentHome();
}
