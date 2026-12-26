namespace OzonWarehouse.Models;

public class OrderCheckResult
{
    public bool IsAvailable { get; set; }
    public List<string> Messages { get; set; } = new();
    public decimal TotalAmount { get; set; }
}
