namespace OzonWarehouse.Models;

public class StockReport
{
    public List<StockItem> Items { get; set; } = new();
    public int TotalPositions { get; set; }
    public int TotalQuantity { get; set; }
    public int LowStockCount { get; set; }
}
