using HanaPOS.Models;

namespace HanaPOS.Services;

public interface IPosConfigService
{
    Task<PosConfigItem?> GetByPosNoAsync(int posNo);
    Task SaveAsync(PosConfigItem config);
    Task<ReceiptTitleItem?> GetReceiptTitleAsync();
    Task SaveReceiptTitleAsync(ReceiptTitleItem item);
}
