using Microsoft.EntityFrameworkCore;
using OzonWarehouse.Data;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.Services;

public class WarehouseService : IWarehouseService
{
    private readonly IDbContextFactory<WarehouseDbContext> _factory;
    public WarehouseService(IDbContextFactory<WarehouseDbContext> factory) => _factory = factory;

    public List<Warehouse> GetAll()
    {
        using var db = _factory.CreateDbContext();
        return db.Warehouses.ToList();
    }

    public List<Warehouse> GetActive()
    {
        using var db = _factory.CreateDbContext();
        return db.Warehouses.Where(w => w.IsActive).ToList();
    }

    public Warehouse? FindById(int id)
    {
        using var db = _factory.CreateDbContext();
        return db.Warehouses.FirstOrDefault(w => w.Id == id);
    }

    public bool Add(Warehouse w)
    {
        if (string.IsNullOrWhiteSpace(w.Name)) return false;
        using var db = _factory.CreateDbContext();
        db.Warehouses.Add(w);
        db.SaveChanges();
        return true;
    }

    public bool Update(Warehouse w)
    {
        if (w.Id <= 0 || string.IsNullOrWhiteSpace(w.Name)) return false;
        using var db = _factory.CreateDbContext();
        var e = db.Warehouses.FirstOrDefault(x => x.Id == w.Id);
        if (e == null) return false;
        e.Name = w.Name; e.Address = w.Address; e.City = w.City; e.IsActive = w.IsActive;
        db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        using var db = _factory.CreateDbContext();
        var e = db.Warehouses.FirstOrDefault(x => x.Id == id);
        if (e == null) return false;
        if (db.StockItems.Any(s => s.WarehouseId == id && s.Quantity > 0)) return false;
        if (db.Orders.Any(o => o.WarehouseId == id)) return false;
        db.Warehouses.Remove(e);
        db.SaveChanges();
        return true;
    }
}
