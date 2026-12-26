using OzonWarehouse.Models;
using OzonWarehouse.Services;
using Xunit;

namespace OzonWarehouse.Tests;

public class StockServiceTests
{
    private static (WarehouseService wh, ProductService pr, StockService st) CreateServices()
    {
        var factory = TestDbHelper.CreateFactory();
        return (new WarehouseService(factory), new ProductService(factory), new StockService(factory));
    }

    private static (int warehouseId, int productId) SeedWarehouseAndProduct(
        WarehouseService wh, ProductService pr)
    {
        wh.Add(new Warehouse { Name = "Склад-1", City = "Мск", IsActive = true });
        pr.Add(new Product { Sku = "P1", Name = "Товар", Price = 100 });
        var wid = wh.GetAll()[0].Id;
        var pid = pr.GetAll()[0].Id;
        return (wid, pid);
    }

    [Fact]
    public void AddStock_CreatesNewRow()
    {
        var (wh, pr, st) = CreateServices();
        var (wid, pid) = SeedWarehouseAndProduct(wh, pr);

        Assert.True(st.AddStock(wid, pid, 25));
        Assert.Equal(25, st.GetAvailableQuantity(wid, pid));
    }

    [Fact]
    public void AddStock_IncreasesExisting()
    {
        var (wh, pr, st) = CreateServices();
        var (wid, pid) = SeedWarehouseAndProduct(wh, pr);

        st.AddStock(wid, pid, 10);
        st.AddStock(wid, pid, 5);
        Assert.Equal(15, st.GetAvailableQuantity(wid, pid));
    }

    [Fact]
    public void WriteOff_ReducesQuantity()
    {
        var (wh, pr, st) = CreateServices();
        var (wid, pid) = SeedWarehouseAndProduct(wh, pr);

        st.AddStock(wid, pid, 20);
        Assert.True(st.WriteOff(wid, pid, 7));
        Assert.Equal(13, st.GetAvailableQuantity(wid, pid));
    }

    [Fact]
    public void WriteOff_WhenNotEnough_ReturnsFalse()
    {
        var (wh, pr, st) = CreateServices();
        var (wid, pid) = SeedWarehouseAndProduct(wh, pr);

        st.AddStock(wid, pid, 3);
        Assert.False(st.WriteOff(wid, pid, 10));
        Assert.Equal(3, st.GetAvailableQuantity(wid, pid));
    }

    [Fact]
    public void AddStock_ZeroOrNegative_ReturnsFalse()
    {
        var (wh, pr, st) = CreateServices();
        var (wid, pid) = SeedWarehouseAndProduct(wh, pr);

        Assert.False(st.AddStock(wid, pid, 0));
        Assert.False(st.AddStock(wid, pid, -5));
    }
}
