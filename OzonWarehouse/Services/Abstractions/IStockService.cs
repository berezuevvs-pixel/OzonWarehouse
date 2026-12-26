using OzonWarehouse.Models;
namespace OzonWarehouse.Services.Abstractions;
public interface IStockService
{
    List<StockItem> GetByWarehouse(int warehouseId);
    int GetAvailableQuantity(int warehouseId, int productId);
    bool AddStock(int warehouseId, int productId, int quantity);
    bool WriteOff(int warehouseId, int productId, int quantity);
}
