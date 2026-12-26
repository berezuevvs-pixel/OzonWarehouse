using Microsoft.EntityFrameworkCore;
using OzonWarehouse.Data;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.Services;

public class OrderService : IOrderService
{
    private readonly IDbContextFactory<WarehouseDbContext> _factory;
    private readonly IStockService _stock;
    private readonly IProductService _products;

    public OrderService(IDbContextFactory<WarehouseDbContext> factory, IStockService stock, IProductService products)
    {
        _factory = factory; _stock = stock; _products = products;
    }

    public List<Order> GetAll()
    {
        using var db = _factory.CreateDbContext();
        var orders = db.Orders.OrderByDescending(o => o.CreatedAt).ToList();
        var wh = db.Warehouses.ToList().ToDictionary(w => w.Id);
        foreach (var o in orders)
            if (wh.TryGetValue(o.WarehouseId, out var w)) o.Warehouse = w;
        return orders;
    }

    public Order? FindByNumber(string n)
    {
        using var db = _factory.CreateDbContext();
        return db.Orders.FirstOrDefault(o => o.OrderNumber == n);
    }

    public Order? FindById(int id)
    {
        using var db = _factory.CreateDbContext();
        return db.Orders.FirstOrDefault(o => o.Id == id);
    }

    public OrderCheckResult CheckAvailability(int warehouseId, List<(int ProductId, int Quantity)> items)
    {
        var result = new OrderCheckResult { IsAvailable = true };
        var products = _products.GetAll().ToDictionary(p => p.Id);
        decimal total = 0;
        foreach (var (pid, qty) in items)
        {
            if (qty <= 0) continue;
            products.TryGetValue(pid, out var p);
            string name = p?.Name ?? $"ID={pid}";
            int avail = _stock.GetAvailableQuantity(warehouseId, pid);
            if (avail < qty) { result.IsAvailable = false; result.Messages.Add($"«{name}»: нужно {qty}, доступно {avail} — НЕ ХВАТАЕТ"); }
            else result.Messages.Add($"«{name}»: нужно {qty}, доступно {avail} — OK");
            if (p != null) total += p.Price * qty;
        }
        result.TotalAmount = Math.Round(total, 2);
        return result;
    }

    public (bool Success, string Message, Order? Order) CreateOrder(
        int warehouseId, string customerName, string phone, string deliveryAddress,
        List<(int ProductId, int Quantity)> items, string? comment = null)
    {
        if (items == null || items.Count == 0 || items.All(i => i.Quantity <= 0))
            return (false, "Нет позиций для заказа.", null);
        var check = CheckAvailability(warehouseId, items);
        if (!check.IsAvailable)
            return (false, "Недостаточно товара:\n" + string.Join("\n", check.Messages), null);

        using var db = _factory.CreateDbContext();
        var order = new Order
        {
            OrderNumber = "OZ-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
            WarehouseId = warehouseId,
            CreatedAt = DateTime.Now,
            StatusId = (int)OrderStatus.Confirmed,
            CustomerName = customerName,
            Phone = phone,
            DeliveryAddress = deliveryAddress,
            Comment = comment
        };
        db.Orders.Add(order);
        db.SaveChanges();

        var products = db.Products.ToList().ToDictionary(p => p.Id);
        foreach (var (pid, qty) in items)
        {
            if (qty <= 0) continue;
            products.TryGetValue(pid, out var p);
            db.OrderItems.Add(new OrderItem { OrderId = order.Id, ProductId = pid, Quantity = qty, Price = p?.Price ?? 0 });
            if (!_stock.WriteOff(warehouseId, pid, qty))
                return (false, $"Не удалось списать товар ID={pid}.", null);
        }
        db.SaveChanges();
        order.Items = db.OrderItems.Where(i => i.OrderId == order.Id).ToList();
        return (true, $"Заказ {order.OrderNumber} оформлен. Сумма: {check.TotalAmount:N2} ₽", order);
    }

    public (bool Success, string Message) ChangeStatus(int orderId, OrderStatus newStatus)
    {
        using var db = _factory.CreateDbContext();
        var order = db.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) return (false, "Заказ не найден.");
        var current = (OrderStatus)order.StatusId;
        bool allowed = (current, newStatus) switch
        {
            (OrderStatus.Confirmed, OrderStatus.Assembled) => true,
            (OrderStatus.Assembled, OrderStatus.Shipped) => true,
            (OrderStatus.Confirmed, OrderStatus.Cancelled) => true,
            (OrderStatus.Assembled, OrderStatus.Cancelled) => true,
            (OrderStatus.New, OrderStatus.Cancelled) => true,
            _ => false
        };
        if (!allowed) return (false, "Такой переход статуса недоступен.");

        if (newStatus == OrderStatus.Cancelled &&
            (current == OrderStatus.Confirmed || current == OrderStatus.Assembled))
        {
            foreach (var item in db.OrderItems.Where(i => i.OrderId == orderId).ToList())
                _stock.AddStock(order.WarehouseId, item.ProductId, item.Quantity);
        }
        order.StatusId = (int)newStatus;
        db.SaveChanges();
        return (true, $"Статус изменён.");
    }
}
