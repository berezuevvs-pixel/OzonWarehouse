using OzonWarehouse.Models;
using OzonWarehouse.Services;
using Xunit;

namespace OzonWarehouse.Tests;

public class WarehouseServiceTests
{
    [Fact]
    public void Add_ValidWarehouse_SucceedsAndAppearsInGetAll()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new WarehouseService(factory);

        var ok = svc.Add(new Warehouse
        {
            Name = "Тест-склад",
            Address = "ул. Тестовая, 1",
            City = "Москва",
            IsActive = true
        });

        Assert.True(ok);
        var list = svc.GetAll();
        Assert.Single(list);
        Assert.Equal("Тест-склад", list[0].Name);
    }

    [Fact]
    public void Add_EmptyName_ReturnsFalse()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new WarehouseService(factory);

        Assert.False(svc.Add(new Warehouse { Name = "  " }));
        Assert.Empty(svc.GetAll());
    }

    [Fact]
    public void Update_ChangesFields()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new WarehouseService(factory);
        svc.Add(new Warehouse { Name = "A", City = "X", IsActive = true });
        var id = svc.GetAll()[0].Id;

        var ok = svc.Update(new Warehouse { Id = id, Name = "B", City = "Y", Address = "addr", IsActive = false });
        Assert.True(ok);

        var w = svc.FindById(id);
        Assert.NotNull(w);
        Assert.Equal("B", w!.Name);
        Assert.Equal("Y", w.City);
        Assert.False(w.IsActive);
    }

    [Fact]
    public void GetActive_ExcludesInactive()
    {
        var factory = TestDbHelper.CreateFactory();
        var svc = new WarehouseService(factory);
        svc.Add(new Warehouse { Name = "Активный", IsActive = true });
        svc.Add(new Warehouse { Name = "Выключен", IsActive = false });

        var active = svc.GetActive();
        Assert.Single(active);
        Assert.Equal("Активный", active[0].Name);
    }
}
