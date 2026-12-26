using OzonWarehouse.Models;
namespace OzonWarehouse.Services.Abstractions;
public interface IReportService
{
    StockReport GetStockReport(int warehouseId);
}
