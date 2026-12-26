using OzonWarehouse.Models;
namespace OzonWarehouse.Services.Abstractions;
public interface IWarehouseService
{
    List<Warehouse> GetAll();
    List<Warehouse> GetActive();
    Warehouse? FindById(int id);
    bool Add(Warehouse w);
    bool Update(Warehouse w);
    bool Delete(int id);
}
