namespace HanaPOS.Models;

public class Vendor
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Tel { get; set; }
    public string? Manager { get; set; }
    public string? Tel2 { get; set; }
    public string? Address { get; set; }
    public string? Boss { get; set; }
    public string? BusinessNo { get; set; }
    public string? BusinessName { get; set; }
    public string? Corner { get; set; }
    public decimal? Pct { get; set; }
    public string? Option1 { get; set; }
    public string? Option2 { get; set; }
}
