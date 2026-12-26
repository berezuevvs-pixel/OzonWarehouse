using OzonWarehouse.Models;
namespace OzonWarehouse.Services.Abstractions;
public interface IProductService
{
    List<Product> GetAll();
    Product? FindBySku(string sku);
    Product? FindById(int id);
    List<Product> GetByCategory(string category);
    bool Add(Product p);
    bool Update(Product p);
    bool Delete(int id);
}
