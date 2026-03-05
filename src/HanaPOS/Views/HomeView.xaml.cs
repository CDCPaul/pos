using System.Windows;
using System.Windows.Controls;

namespace HanaPOS.Views;

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();
    }

    private void OpenPos_Click(object sender, RoutedEventArgs e)
    {
        (Window.GetWindow(this) as ManagerWindow)?.OpenPos();
    }
}
