using Microsoft.EntityFrameworkCore;
using OzonWarehouse.Data;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.Services;

public class ReportService : IReportService
{
    private readonly IDbContextFactory<WarehouseDbContext> _factory;
    private readonly IStockService _stock;
    public ReportService(IDbContextFactory<WarehouseDbContext> factory, IStockService stock)
    { _factory = factory; _stock = stock; }

    public StockReport GetStockReport(int warehouseId)
    {
        var items = _stock.GetByWarehouse(warehouseId);
        return new StockReport
        {
            Items = items,
            TotalPositions = items.Count,
            TotalQuantity = items.Sum(i => i.Quantity),
            LowStockCount = items.Count(i => i.IsLow)
        };
    }
}
