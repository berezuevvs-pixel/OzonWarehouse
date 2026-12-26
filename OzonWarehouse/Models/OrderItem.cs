using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OzonWarehouse.Models;

public class OrderItem
{
    [Key] public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    [NotMapped] public decimal Total => Price * Quantity;
    [NotMapped] public Product? Product { get; set; }
}
