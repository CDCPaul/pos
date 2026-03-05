using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HanaPOS.Models;
using HanaPOS.Services;

namespace HanaPOS.ViewModels;

public partial class ReceiptTitleViewModel : ObservableObject
{
    private readonly IPosConfigService _svc;

    [ObservableProperty] private string _title1 = "RECEIPT";
    [ObservableProperty] private string _title2 = "Thank You!";
    [ObservableProperty] private string _address = "";
    [ObservableProperty] private string _tel = "";

    public ReceiptTitleViewModel(IPosConfigService svc) => _svc = svc;

    [RelayCommand]
    private async Task LoadAsync()
    {
        var r = await _svc.GetReceiptTitleAsync();
        if (r != null)
        {
            Title1 = r.Title1;
            Title2 = r.Title2;
            Address = r.Address ?? "";
            Tel = r.Tel ?? "";
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var r = await _svc.GetReceiptTitleAsync() ?? new ReceiptTitleItem();
        r.Title1 = Title1;
        r.Title2 = Title2;
        r.Address = string.IsNullOrEmpty(Address) ? null : Address;
        r.Tel = string.IsNullOrEmpty(Tel) ? null : Tel;
        await _svc.SaveReceiptTitleAsync(r);
    }
}
