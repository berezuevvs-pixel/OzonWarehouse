using Microsoft.EntityFrameworkCore;
using OzonWarehouse.Data;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.Services;

public class StockService : IStockService
{
    private readonly IDbContextFactory<WarehouseDbContext> _factory;
    public StockService(IDbContextFactory<WarehouseDbContext> factory) => _factory = factory;

    public List<StockItem> GetByWarehouse(int warehouseId)
    {
        using var db = _factory.CreateDbContext();
        var items = db.StockItems.Where(s => s.WarehouseId == warehouseId).ToList();
        var products = db.Products.ToList().ToDictionary(p => p.Id);
        var warehouses = db.Warehouses.ToList().ToDictionary(w => w.Id);
        foreach (var item in items)
        {
            if (products.TryGetValue(item.ProductId, out var p)) item.Product = p;
            if (warehouses.TryGetValue(item.WarehouseId, out var w)) item.Warehouse = w;
        }
        return items;
    }

    public int GetAvailableQuantity(int warehouseId, int productId)
    {
        using var db = _factory.CreateDbContext();
        return db.StockItems.FirstOrDefault(s => s.WarehouseId == warehouseId && s.ProductId == productId)?.Quantity ?? 0;
    }

    public bool AddStock(int warehouseId, int productId, int quantity)
    {
        if (quantity <= 0) return false;
        using var db = _factory.CreateDbContext();
        var item = db.StockItems.FirstOrDefault(s => s.WarehouseId == warehouseId && s.ProductId == productId);
        if (item == null)
        {
            db.StockItems.Add(new StockItem { WarehouseId = warehouseId, ProductId = productId, Quantity = quantity, MinQuantity = 5 });
        }
        else item.Quantity += quantity;
        db.SaveChanges();
        return true;
    }

    public bool WriteOff(int warehouseId, int productId, int quantity)
    {
        if (quantity <= 0) return false;
        using var db = _factory.CreateDbContext();
        var item = db.StockItems.FirstOrDefault(s => s.WarehouseId == warehouseId && s.ProductId == productId);
        if (item == null || item.Quantity < quantity) return false;
        item.Quantity -= quantity;
        db.SaveChanges();
        return true;
    }
}
