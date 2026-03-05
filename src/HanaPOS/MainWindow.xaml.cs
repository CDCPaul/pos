using System.Windows;
using HanaPOS.ViewModels;

namespace HanaPOS;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = ViewModelLocator.Main;
    }
}