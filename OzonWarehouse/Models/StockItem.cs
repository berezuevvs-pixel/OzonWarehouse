using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OzonWarehouse.Models;

public class StockItem
{
    [Key] public int Id { get; set; }
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; } = 5;

    [NotMapped] public Warehouse? Warehouse { get; set; }
    [NotMapped] public Product? Product { get; set; }
    [NotMapped] public bool IsLow => Quantity <= MinQuantity;
}
