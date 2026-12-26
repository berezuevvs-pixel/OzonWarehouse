using Microsoft.EntityFrameworkCore;
using OzonWarehouse.Data;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.Services;

public class ProductService : IProductService
{
    private readonly IDbContextFactory<WarehouseDbContext> _factory;
    public ProductService(IDbContextFactory<WarehouseDbContext> factory) => _factory = factory;

    public List<Product> GetAll()
    {
        using var db = _factory.CreateDbContext();
        return db.Products.ToList();
    }

    public Product? FindBySku(string sku)
    {
        using var db = _factory.CreateDbContext();
        return db.Products.FirstOrDefault(p => p.Sku == sku);
    }

    public Product? FindById(int id)
    {
        using var db = _factory.CreateDbContext();
        return db.Products.FirstOrDefault(p => p.Id == id);
    }

    public List<Product> GetByCategory(string category)
    {
        using var db = _factory.CreateDbContext();
        return db.Products.Where(p => p.Category == category).ToList();
    }

    public bool Add(Product p)
    {
        if (string.IsNullOrWhiteSpace(p.Name) || string.IsNullOrWhiteSpace(p.Sku)) return false;
        using var db = _factory.CreateDbContext();
        if (db.Products.Any(x => x.Sku == p.Sku)) return false;
        db.Products.Add(p);
        db.SaveChanges();
        return true;
    }

    public bool Update(Product p)
    {
        if (p.Id <= 0 || string.IsNullOrWhiteSpace(p.Name) || string.IsNullOrWhiteSpace(p.Sku)) return false;
        using var db = _factory.CreateDbContext();
        var e = db.Products.FirstOrDefault(x => x.Id == p.Id);
        if (e == null) return false;
        if (db.Products.Any(x => x.Sku == p.Sku && x.Id != p.Id)) return false;
        e.Sku = p.Sku; e.Name = p.Name; e.Category = p.Category; e.Price = p.Price; e.Unit = p.Unit;
        db.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        using var db = _factory.CreateDbContext();
        var e = db.Products.FirstOrDefault(x => x.Id == id);
        if (e == null) return false;
        if (db.StockItems.Any(s => s.ProductId == id) || db.OrderItems.Any(i => i.ProductId == id)) return false;
        db.Products.Remove(e);
        db.SaveChanges();
        return true;
    }
}
