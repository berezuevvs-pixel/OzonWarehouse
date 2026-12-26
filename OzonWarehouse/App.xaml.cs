using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OzonWarehouse.Data;
using OzonWarehouse.Services;
using OzonWarehouse.Services.Abstractions;
using OzonWarehouse.ViewModels;

namespace OzonWarehouse;

public partial class App : Application
{
    public static ServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += (_, a) =>
        {
            MessageBox.Show(a.Exception.InnerException?.Message ?? a.Exception.Message, "Ошибка");
            a.Handled = true;
        };

        var services = new ServiceCollection();

        string dbPath = "OzonWarehouse.db";
        try
        {
            var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            using var doc = JsonDocument.Parse(File.ReadAllText(settingsPath));
            dbPath = doc.RootElement.GetProperty("DatabasePath").GetString() ?? dbPath;
        }
        catch { }

        if (!Path.IsPathRooted(dbPath))
            dbPath = Path.Combine(AppContext.BaseDirectory, dbPath);

        // Абсолютный путь — файл БД лежит рядом с exe (bin/Debug/...)
        services.AddDbContextFactory<WarehouseDbContext>(o => o.UseSqlite($"Data Source={dbPath}"));

        services.AddTransient<IWarehouseService, WarehouseService>();
        services.AddTransient<IProductService, ProductService>();
        services.AddTransient<IStockService, StockService>();
        services.AddTransient<IOrderService, OrderService>();
        services.AddTransient<IReportService, ReportService>();
        services.AddTransient<ISeedService, SeedService>();

        services.AddTransient<WarehouseViewModel>();
        services.AddTransient<ProductViewModel>();
        services.AddTransient<StockViewModel>();
        services.AddTransient<OrderViewModel>();
        services.AddTransient<ReportViewModel>();
        services.AddSingleton<MainWindow>();

        Services = services.BuildServiceProvider();

        // Создаём файл БД и таблицы при старте
        try
        {
            using var db = Services.GetRequiredService<IDbContextFactory<WarehouseDbContext>>().CreateDbContext();
            db.Database.EnsureCreated();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось создать/открыть SQLite:\n" + (ex.InnerException?.Message ?? ex.Message), "БД");
        }

        Services.GetRequiredService<MainWindow>().Show();
        base.OnStartup(e);
    }
}
