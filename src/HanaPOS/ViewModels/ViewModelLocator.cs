using HanaPOS.Models;
using HanaPOS.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HanaPOS.ViewModels;

/// <summary>
/// ViewModel DI 등록 (간단한 서비스 로케이터)
/// </summary>
public static class ViewModelLocator
{
    private static readonly ServiceProvider _serviceProvider;

    static ViewModelLocator()
    {
        var services = new ServiceCollection();

        // Config
        services.AddSingleton(new AppConfig());

        // Services
        services.AddSingleton<IDatabaseService, DatabaseService>();
        services.AddSingleton<MigrationService>();
        services.AddSingleton<IEmployeeService, EmployeeService>();
        services.AddSingleton<IVendorService, VendorService>();
        services.AddSingleton<IPosConfigService, PosConfigService>();

        // ViewModels
        services.AddTransient<MainViewModel>();
        services.AddTransient<EmployeeViewModel>();
        services.AddTransient<VendorViewModel>();
        services.AddTransient<PosConfigViewModel>();
        services.AddTransient<ReceiptTitleViewModel>();
        services.AddTransient<MasterPluViewModel>();

        _serviceProvider = services.BuildServiceProvider();
    }

    public static MainViewModel Main => _serviceProvider.GetRequiredService<MainViewModel>();

    public static T GetService<T>() where T : notnull => _serviceProvider.GetRequiredService<T>();
}
