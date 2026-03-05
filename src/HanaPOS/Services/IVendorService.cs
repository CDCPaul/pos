using HanaPOS.Models;

namespace HanaPOS.Services;

public interface IVendorService
{
    Task<List<Vendor>> GetVendorsAsync();
    Task<int> SaveVendorAsync(Vendor v);
    Task DeleteVendorAsync(int id);
    Task<List<Class1Item>> GetClass1Async();
    Task<int> SaveClass1Async(Class1Item c);
    Task DeleteClass1Async(int id);
    Task<List<Class2Item>> GetClass2ByClass1Async(int class1Id);
    Task<int> SaveClass2Async(Class2Item c);
    Task DeleteClass2Async(int id);
    Task<List<Class3Item>> GetClass3ByClass2Async(int class2Id);
    Task<int> SaveClass3Async(Class3Item c);
    Task DeleteClass3Async(int id);
}
