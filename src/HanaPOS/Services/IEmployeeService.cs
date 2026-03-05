using HanaPOS.Models;

namespace HanaPOS.Services;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<int> SaveAsync(Employee employee);
    Task DeleteAsync(int id);
    Task<List<string>> GetPermitNamesAsync();
    Task<Dictionary<string, bool>> GetPermitsByGradeAsync(string grade);
    Task SavePermitsAsync(string grade, Dictionary<string, bool> permits);
}
