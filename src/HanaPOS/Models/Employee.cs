namespace HanaPOS.Models;

/// <summary>
/// 직원 모델
/// </summary>
public class Employee
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Password { get; set; }
    public string Grade { get; set; } = "STAFF";
    public string? Tel { get; set; }
    public string? Email { get; set; }
    public short Working { get; set; } = 1;
    public string? OptionCol { get; set; }
}
