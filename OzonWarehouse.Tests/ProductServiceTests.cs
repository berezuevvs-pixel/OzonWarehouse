using OzonWarehouse.Models;
using OzonWarehouse.Services;
using Xunit;

namespace OzonWarehouse.Tests;

public class ProductServiceTests
{
    [Fact]
    public void Add_ValidProduct_Succeeds()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new ProductService(factory);

        var ok = svc.Add(new Product
        {
            Sku = "T-001",
            Name = "Тестовый товар",
            Category = "Тест",
            Price = 999,
            Unit = "шт"
        });

        Assert.True(ok);
        Assert.Single(svc.GetAll());
        Assert.Equal("T-001", svc.FindBySku("T-001")!.Sku);
    }

    [Fact]
    public void Add_DuplicateSku_ReturnsFalse()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new ProductService(factory);

        svc.Add(new Product { Sku = "DUP", Name = "Первый", Price = 10 });
        var second = svc.Add(new Product { Sku = "DUP", Name = "Второй", Price = 20 });

        Assert.False(second);
        Assert.Single(svc.GetAll());
    }

    [Fact]
    public void Add_EmptyNameOrSku_ReturnsFalse()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new ProductService(factory);

        Assert.False(svc.Add(new Product { Sku = "", Name = "X", Price = 1 }));
        Assert.False(svc.Add(new Product { Sku = "X", Name = "", Price = 1 }));
    }

    [Fact]
    public void FindById_Unknown_ReturnsNull()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new ProductService(factory);
        Assert.Null(svc.FindById(999));
    }
}
