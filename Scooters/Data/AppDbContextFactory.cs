using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Scooters.Data
{
    // Фабрика за създаване на AppDbContext по време на "design time" (например при
    // изпълнение на EF Core миграции с `dotnet ef`). EF инструментите не стартират
    // цялото приложение, затова им е нужен отделен начин да изградят контекста.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        // Създава и връща нов AppDbContext с конфигурирана SQLite връзка.
        // Параметърът args са аргументите от командния ред, подадени към EF инструментите.
        public AppDbContext CreateDbContext(string[] args)
        {
            // Builder, чрез който задаваме опциите на контекста
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            // Папка "Database" в текущата работна директория
            var dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Database");
            // Създаваме папката, ако още не съществува
            Directory.CreateDirectory(dataDir);
            // Пълен път до файла на SQLite базата
            var dbPath = Path.Combine(dataDir, "scooters.db");
            // Указваме на EF Core да използва SQLite с този файл
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
            // Връщаме нов контекст, изграден с подготвените опции
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
