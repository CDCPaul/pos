using CommunityToolkit.Mvvm.ComponentModel;

namespace HanaPOS.Models;

public partial class PermitItem : ObservableObject
{
    [ObservableProperty] private string _name = "";
    [ObservableProperty] private bool _isChecked;
}
