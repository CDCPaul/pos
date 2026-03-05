namespace HanaPOS.Models;

public class PosConfigItem
{
    public int Id { get; set; }
    public int PosNo { get; set; } = 1;
    // POS Configuration - 장치
    public bool PrinterYn { get; set; } = true;
    public bool CdpYn { get; set; }
    public bool BarcodeYn { get; set; } = true;
    public bool FixScannerYn { get; set; }
    public bool KitchenPrinterYn { get; set; }
    public string PosType { get; set; } = "SAMSUNG";  // SAMSUNG, WTP, CUT2
    public int Baudrate { get; set; } = 9600;
    public string? KitchFont { get; set; } = "X2";    // X1, X2
    public string? SearchNo { get; set; }
    public string? ServerSca { get; set; }
    public string? PrnServer { get; set; }
    public int KitchenQty { get; set; }
    public string? SystemNo { get; set; }
    // 화면
    public bool DualMonitorYn { get; set; } = true;
    public string Resolution { get; set; } = "1024x768";
    public string? CdpType { get; set; } = "2LINE 20CH";
    public string? SwfFile { get; set; }
    public string? CdCredit { get; set; }
    public string? HotKey { get; set; }
    // POS Option 1
    public bool VatYn { get; set; } = true;
    public decimal VatRate { get; set; } = 12;
    public string SaleType { get; set; } = "RETAIL";
    public bool ScaleYn { get; set; }
    public string? ScaleCode { get; set; }
    public string? ScaleVal { get; set; } = "20";
    public int ScaleLeng { get; set; } = 13;
    public string? EmailAddr { get; set; }
    public string? UpdateUrl { get; set; }
    public string? CCode { get; set; } = "99";
    public string? Region { get; set; }
    public string SaledateType { get; set; } = "SystemDate";
    public string? ReadyMor { get; set; }
    public string QueueType { get; set; } = "NO";
    public string? Barcoder { get; set; } = "240";
    public decimal FloatVal { get; set; } = 1.23m;
    public bool AFloatYn { get; set; }
    public bool AnnounceYn { get; set; }
    public bool AspYn { get; set; }
    // POS Option 2
    public string RefundType { get; set; } = "All";
    public bool TouchYn { get; set; } = true;
    public decimal MarginRate { get; set; } = 10;
    public string? NAdd { get; set; }
    public string? Etc1 { get; set; } = "Foodstamp";
    public string? Etc2 { get; set; } = "WIC";
    public string? Etc3 { get; set; } = "EBT";
    public bool SaftyYn { get; set; }
    public string? CancelRe { get; set; }
    public bool DetailYn { get; set; }
    public bool PrnLogoYn { get; set; }
    public string? ChangePr { get; set; } = "CHG";
    // Setup Point By Grade
    public decimal Grade1CashPct { get; set; } = 1;
    public decimal Grade1CreditPct { get; set; } = 1;
    public decimal Grade2CashPct { get; set; } = 1;
    public decimal Grade2CreditPct { get; set; } = 1;
    public decimal Grade3CashPct { get; set; } = 1;
    public decimal Grade3CreditPct { get; set; } = 1;
    // ETC
    public string? SeniorDc { get; set; } = "Y";
    public string? GuamStyle { get; set; } = "N";
    public string? OrNo { get; set; } = "Y";
    public bool BackupYn { get; set; }
    public string? MPw { get; set; } = "#";
}

public class ReceiptTitleItem
{
    public int Id { get; set; }
    public string Title1 { get; set; } = "RECEIPT";
    public string Title2 { get; set; } = "Thank You!";
    public string? Address { get; set; }
    public string? Tel { get; set; }
}
