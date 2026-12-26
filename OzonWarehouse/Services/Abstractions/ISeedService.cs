namespace OzonWarehouse.Services.Abstractions;
public interface ISeedService
{
    (bool Success, string Message) SeedDemoData();
}
