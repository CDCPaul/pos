using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HanaPOS.Models;
using HanaPOS.Services;

namespace HanaPOS.ViewModels;

public partial class VendorViewModel : ObservableObject
{
    private readonly IVendorService _svc;

    [ObservableProperty] private string _vendorCode = "";
    [ObservableProperty] private string _vendorName = "";
    [ObservableProperty] private string _tel = "";
    [ObservableProperty] private string _manager = "";
    [ObservableProperty] private string _tel2 = "";
    [ObservableProperty] private string _address = "";
    [ObservableProperty] private string _boss = "";
    [ObservableProperty] private string _businessNo = "";
    [ObservableProperty] private string _businessName = "";
    [ObservableProperty] private string _option1 = "";
    [ObservableProperty] private string _option2 = "";
    [ObservableProperty] private int _selectedVendorId;

    [ObservableProperty] private ObservableCollection<Vendor> _vendors = [];
    [ObservableProperty] private Vendor? _selectedVendor;

    [ObservableProperty] private ObservableCollection<Class1Item> _class1List = [];
    [ObservableProperty] private ObservableCollection<Class2Item> _class2List = [];
    [ObservableProperty] private ObservableCollection<Class3Item> _class3List = [];
    [ObservableProperty] private Class1Item? _selectedClass1;
    [ObservableProperty] private Class2Item? _selectedClass2;
    [ObservableProperty] private Class3Item? _selectedClass3;

    [ObservableProperty] private string _class1Code = "";
    [ObservableProperty] private string _class1Name = "";
    [ObservableProperty] private string _class2Code = "";
    [ObservableProperty] private string _class2Name = "";
    [ObservableProperty] private string _class3Code = "";
    [ObservableProperty] private string _class3Name = "";

    public VendorViewModel(IVendorService svc) => _svc = svc;

    [RelayCommand]
    private async Task LoadAsync()
    {
        Vendors = new ObservableCollection<Vendor>(await _svc.GetVendorsAsync());
        Class1List = new ObservableCollection<Class1Item>(await _svc.GetClass1Async());
    }

    partial void OnSelectedClass1Changed(Class1Item? value)
    {
        if (value != null) { Class1Code = value.Code; Class1Name = value.Name; _ = LoadClass2Async(value.Id); }
        else { Class1Code = ""; Class1Name = ""; }
    }

    partial void OnSelectedClass2Changed(Class2Item? value)
    {
        if (value != null) { Class2Code = value.Code; Class2Name = value.Name; _ = LoadClass3Async(value.Id); }
        else { Class2Code = ""; Class2Name = ""; }
    }

    partial void OnSelectedClass3Changed(Class3Item? value)
    {
        if (value != null) { Class3Code = value.Code; Class3Name = value.Name; }
        else { Class3Code = ""; Class3Name = ""; }
    }

    partial void OnSelectedVendorChanged(Vendor? value)
    {
        if (value == null) return;
        VendorCode = value.Code;
        VendorName = value.Name;
        Tel = value.Tel ?? "";
        Manager = value.Manager ?? "";
        Tel2 = value.Tel2 ?? "";
        Address = value.Address ?? "";
        Boss = value.Boss ?? "";
        BusinessNo = value.BusinessNo ?? "";
        BusinessName = value.BusinessName ?? "";
        Option1 = value.Option1 ?? "";
        Option2 = value.Option2 ?? "";
        SelectedVendorId = value.Id;
    }

    private async Task LoadClass2Async(int class1Id)
    {
        Class2List = new ObservableCollection<Class2Item>(await _svc.GetClass2ByClass1Async(class1Id));
        Class3List = [];
        SelectedClass2 = null;
    }

    private async Task LoadClass3Async(int class2Id)
    {
        Class3List = new ObservableCollection<Class3Item>(await _svc.GetClass3ByClass2Async(class2Id));
        SelectedClass3 = null;
    }

    [RelayCommand]
    private async Task SaveVendorAsync()
    {
        if (string.IsNullOrWhiteSpace(VendorCode) || string.IsNullOrWhiteSpace(VendorName)) return;
        var v = new Vendor
        {
            Id = SelectedVendorId,
            Code = VendorCode.Trim(),
            Name = VendorName.Trim(),
            Tel = string.IsNullOrEmpty(Tel) ? null : Tel,
            Manager = string.IsNullOrEmpty(Manager) ? null : Manager,
            Tel2 = string.IsNullOrEmpty(Tel2) ? null : Tel2,
            Address = string.IsNullOrEmpty(Address) ? null : Address,
            Boss = string.IsNullOrEmpty(Boss) ? null : Boss,
            BusinessNo = string.IsNullOrEmpty(BusinessNo) ? null : BusinessNo,
            BusinessName = string.IsNullOrEmpty(BusinessName) ? null : BusinessName,
            Option1 = string.IsNullOrEmpty(Option1) ? null : Option1,
            Option2 = string.IsNullOrEmpty(Option2) ? null : Option2
        };
        await _svc.SaveVendorAsync(v);
        await LoadCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task DeleteVendorAsync()
    {
        if (SelectedVendorId == 0) return;
        await _svc.DeleteVendorAsync(SelectedVendorId);
        ClearVendor();
        await LoadCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private void ClearVendorForm()
    {
        ClearVendor();
        SelectedVendor = null;
    }

    private void ClearVendor()
    {
        SelectedVendorId = 0;
        VendorCode = "";
        VendorName = "";
        Tel = "";
        Manager = "";
        Tel2 = "";
        Address = "";
        Boss = "";
        BusinessNo = "";
        BusinessName = "";
        Option1 = "";
        Option2 = "";
    }

    [RelayCommand]
    private async Task SaveClass1Async()
    {
        if (string.IsNullOrWhiteSpace(Class1Code) || string.IsNullOrWhiteSpace(Class1Name)) return;
        var c = SelectedClass1 != null ? new Class1Item { Id = SelectedClass1.Id, Code = Class1Code, Name = Class1Name } : new Class1Item { Code = Class1Code, Name = Class1Name };
        await _svc.SaveClass1Async(c);
        await LoadCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task SaveClass2Async()
    {
        if (SelectedClass1 == null || string.IsNullOrWhiteSpace(Class2Code) || string.IsNullOrWhiteSpace(Class2Name)) return;
        var c = SelectedClass2 != null ? new Class2Item { Id = SelectedClass2.Id, Code = Class2Code, Name = Class2Name, Class1Id = SelectedClass1.Id } : new Class2Item { Code = Class2Code, Name = Class2Name, Class1Id = SelectedClass1.Id };
        await _svc.SaveClass2Async(c);
        await LoadClass2Async(SelectedClass1.Id);
    }

    [RelayCommand]
    private async Task SaveClass3Async()
    {
        if (SelectedClass2 == null || string.IsNullOrWhiteSpace(Class3Code) || string.IsNullOrWhiteSpace(Class3Name)) return;
        var c = SelectedClass3 != null ? new Class3Item { Id = SelectedClass3.Id, Code = Class3Code, Name = Class3Name, Class2Id = SelectedClass2.Id } : new Class3Item { Code = Class3Code, Name = Class3Name, Class2Id = SelectedClass2.Id };
        await _svc.SaveClass3Async(c);
        await LoadClass3Async(SelectedClass2.Id);
    }
}
