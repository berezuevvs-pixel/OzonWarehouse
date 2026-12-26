using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OzonWarehouse.Models;

public enum OrderStatus
{
    New = 0, Checking = 1, Confirmed = 2, Assembled = 3, Shipped = 4, Cancelled = 5
}

public class Order
{
    [Key] public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int StatusId { get; set; } = (int)OrderStatus.New;
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string? Comment { get; set; }

    [NotMapped] public OrderStatus Status => (OrderStatus)StatusId;
    [NotMapped] public string StatusName => StatusId switch
    {
        0 => "Новый", 1 => "Проверка", 2 => "Подтверждён",
        3 => "Собран", 4 => "Отгружен", 5 => "Отменён", _ => "—"
    };
    [NotMapped] public Warehouse? Warehouse { get; set; }
    [NotMapped] public List<OrderItem> Items { get; set; } = new();
}
