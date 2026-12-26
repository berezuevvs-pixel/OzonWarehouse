using OzonWarehouse.Models;
using OzonWarehouse.Services;
using Xunit;

namespace OzonWarehouse.Tests;

public class OrderServiceTests
{
    private static (int wid, int pid, OrderService orders, StockService stock) Setup()
    {
        var factory = TestDbHelper.CreateFactory();
        var wh = new WarehouseService(factory);
        var pr = new ProductService(factory);
        var stock = new StockService(factory);
        var orders = new OrderService(factory, stock, pr);

        wh.Add(new Warehouse { Name = "Склад", City = "Мск", IsActive = true });
        pr.Add(new Product { Sku = "X1", Name = "Товар X", Price = 500, Unit = "шт" });
        var wid = wh.GetAll()[0].Id;
        var pid = pr.GetAll()[0].Id;
        stock.AddStock(wid, pid, 100);
        return (wid, pid, orders, stock);
    }

    [Fact]
    public void CheckAvailability_WhenEnough_IsAvailable()
    {
        var (wid, pid, orders, _) = Setup();
        var result = orders.CheckAvailability(wid, new List<(int, int)> { (pid, 10) });
        Assert.True(result.IsAvailable);
        Assert.Equal(5000m, result.TotalAmount);
    }

    [Fact]
    public void CheckAvailability_WhenNotEnough_IsNotAvailable()
    {
        var (wid, pid, orders, _) = Setup();
        var result = orders.CheckAvailability(wid, new List<(int, int)> { (pid, 999) });
        Assert.False(result.IsAvailable);
    }

    [Fact]
    public void CreateOrder_WritesOffStock_AndCreatesOrder()
    {
        var (wid, pid, orders, stock) = Setup();

        var (ok, msg, order) = orders.CreateOrder(
            wid, "Петров Пётр", "+7900", "Адрес",
            new List<(int, int)> { (pid, 4) });

        Assert.True(ok, msg);
        Assert.NotNull(order);
        Assert.Equal(96, stock.GetAvailableQuantity(wid, pid)); // 100 - 4
        Assert.Single(orders.GetAll());
    }

    [Fact]
    public void CreateOrder_WhenNotEnough_DoesNotChangeStock()
    {
        var (wid, pid, orders, stock) = Setup();

        var (ok, _, _) = orders.CreateOrder(
            wid, "Клиент", "", "",
            new List<(int, int)> { (pid, 500) });

        Assert.False(ok);
        Assert.Equal(100, stock.GetAvailableQuantity(wid, pid));
        Assert.Empty(orders.GetAll());
    }

    [Fact]
    public void CreateOrder_EmptyCart_Fails()
    {
        var (wid, _, orders, _) = Setup();
        var (ok, msg, _) = orders.CreateOrder(wid, "Клиент", "", "", new List<(int, int)>());
        Assert.False(ok);
        Assert.Contains("позиц", msg.ToLower());
    }

    [Fact]
    public void ChangeStatus_ConfirmedToAssembled_Ok()
    {
        var (wid, pid, orders, _) = Setup();
        var (ok, _, order) = orders.CreateOrder(wid, "Клиент", "", "", new List<(int, int)> { (pid, 1) });
        Assert.True(ok);

        var (changed, msg) = orders.ChangeStatus(order!.Id, OrderStatus.Assembled);
        Assert.True(changed, msg);
        Assert.Equal((int)OrderStatus.Assembled, orders.FindById(order.Id)!.StatusId);
    }

    [Fact]
    public void ChangeStatus_Cancel_ReturnsStock()
    {
        var (wid, pid, orders, stock) = Setup();
        var (ok, _, order) = orders.CreateOrder(wid, "Клиент", "", "", new List<(int, int)> { (pid, 10) });
        Assert.True(ok);
        Assert.Equal(90, stock.GetAvailableQuantity(wid, pid));

        var (cancelled, msg) = orders.ChangeStatus(order!.Id, OrderStatus.Cancelled);
        Assert.True(cancelled, msg);
        Assert.Equal(100, stock.GetAvailableQuantity(wid, pid)); // вернулось
    }
}
