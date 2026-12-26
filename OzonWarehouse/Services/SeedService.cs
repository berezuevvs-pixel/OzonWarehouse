using Microsoft.EntityFrameworkCore;
using OzonWarehouse.Data;
using OzonWarehouse.Models;
using OzonWarehouse.Services.Abstractions;

namespace OzonWarehouse.Services;

public class SeedService : ISeedService
{
    private readonly IDbContextFactory<WarehouseDbContext> _factory;
    public SeedService(IDbContextFactory<WarehouseDbContext> factory) => _factory = factory;

    public (bool Success, string Message) SeedDemoData()
    {
        using var db = _factory.CreateDbContext();
        db.Database.EnsureCreated();

        if (db.Warehouses.Any())
            return (false, "В базе уже есть данные. Заполнение пропущено.\nФайл БД: " + db.Database.GetDbConnection().DataSource);

        // --- Склады ---
        var wh1 = new Warehouse { Name = "Ozon Хоругвино", Address = "ул. Складская, 1", City = "Москва", IsActive = true };
        var wh2 = new Warehouse { Name = "Ozon Софьино", Address = "промзона Софьино", City = "Московская обл.", IsActive = true };
        var wh3 = new Warehouse { Name = "Ozon Новосибирск", Address = "ул. Станционная, 30", City = "Новосибирск", IsActive = true };
        db.Warehouses.AddRange(wh1, wh2, wh3);
        db.SaveChanges();

        // --- Товары ---
        var p1 = new Product { Sku = "EL-001", Name = "Наушники Ozon Sound Pro", Category = "Электроника", Price = 3490, Unit = "шт" };
        var p2 = new Product { Sku = "EL-002", Name = "Смартфон Galaxy A55", Category = "Электроника", Price = 32990, Unit = "шт" };
        var p3 = new Product { Sku = "HM-101", Name = "Подушка ортопедическая", Category = "Дом", Price = 1290, Unit = "шт" };
        var p4 = new Product { Sku = "HM-102", Name = "Набор посуды 12 пр.", Category = "Дом", Price = 4590, Unit = "наб" };
        var p5 = new Product { Sku = "CL-201", Name = "Футболка базовая", Category = "Одежда", Price = 799, Unit = "шт" };
        var p6 = new Product { Sku = "CL-202", Name = "Кроссовки RunFast", Category = "Одежда", Price = 5490, Unit = "пар" };
        var p7 = new Product { Sku = "BK-301", Name = "Книга «Чистый код»", Category = "Книги", Price = 1490, Unit = "шт" };
        var p8 = new Product { Sku = "KD-401", Name = "Конструктор 500 дет.", Category = "Детям", Price = 2790, Unit = "шт" };
        db.Products.AddRange(p1, p2, p3, p4, p5, p6, p7, p8);
        db.SaveChanges();

        // --- Остатки на складах ---
        db.StockItems.AddRange(
            new StockItem { WarehouseId = wh1.Id, ProductId = p1.Id, Quantity = 120, MinQuantity = 20 },
            new StockItem { WarehouseId = wh1.Id, ProductId = p2.Id, Quantity = 45, MinQuantity = 10 },
            new StockItem { WarehouseId = wh1.Id, ProductId = p3.Id, Quantity = 200, MinQuantity = 30 },
            new StockItem { WarehouseId = wh1.Id, ProductId = p5.Id, Quantity = 8, MinQuantity = 15 },
            new StockItem { WarehouseId = wh2.Id, ProductId = p1.Id, Quantity = 80, MinQuantity = 20 },
            new StockItem { WarehouseId = wh2.Id, ProductId = p4.Id, Quantity = 60, MinQuantity = 10 },
            new StockItem { WarehouseId = wh2.Id, ProductId = p6.Id, Quantity = 35, MinQuantity = 10 },
            new StockItem { WarehouseId = wh2.Id, ProductId = p7.Id, Quantity = 3, MinQuantity = 5 },
            new StockItem { WarehouseId = wh3.Id, ProductId = p2.Id, Quantity = 25, MinQuantity = 10 },
            new StockItem { WarehouseId = wh3.Id, ProductId = p8.Id, Quantity = 90, MinQuantity = 15 },
            new StockItem { WarehouseId = wh3.Id, ProductId = p3.Id, Quantity = 150, MinQuantity = 30 },
            new StockItem { WarehouseId = wh3.Id, ProductId = p5.Id, Quantity = 40, MinQuantity = 15 }
        );
        db.SaveChanges();

        // --- Демо-заказ ---
        var order = new Order
        {
            OrderNumber = "OZ-DEMO-001",
            WarehouseId = wh1.Id,
            CreatedAt = DateTime.Now.AddDays(-1),
            StatusId = (int)OrderStatus.Shipped,
            CustomerName = "Иванов Иван",
            Phone = "+7 900 111-22-33",
            DeliveryAddress = "г. Москва, ул. Примерная, 1"
        };
        db.Orders.Add(order);
        db.SaveChanges();
        db.OrderItems.AddRange(
            new OrderItem { OrderId = order.Id, ProductId = p1.Id, Quantity = 2, Price = p1.Price },
            new OrderItem { OrderId = order.Id, ProductId = p3.Id, Quantity = 1, Price = p3.Price }
        );
        // списываем с остатков демо-заказа
        var s1 = db.StockItems.First(s => s.WarehouseId == wh1.Id && s.ProductId == p1.Id);
        var s3 = db.StockItems.First(s => s.WarehouseId == wh1.Id && s.ProductId == p3.Id);
        s1.Quantity -= 2;
        s3.Quantity -= 1;
        db.SaveChanges();

        var path = db.Database.GetDbConnection().DataSource;
        return (true,
            "Данные записаны в файл БД:\n" + path +
            "\n\n3 склада, 8 товаров, 12 остатков, 1 заказ.");
    }
}
