using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scooters.Data;
using Scooters.Models;
using Scooters.Services;

namespace Scooters
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Създаваме builder-а — той конфигурира всички услуги на приложението
            var builder = WebApplication.CreateBuilder(args);

            // Определяме пътя до папката Data и файла на SQLite базата данни
            // ContentRootPath е коренната папка на приложението — вътре пазим файла на SQLite
            var dataDir = Path.Combine(builder.Environment.ContentRootPath, "Database");
            Directory.CreateDirectory(dataDir); // Създаваме папката ако не съществува
            var dbPath = Path.Combine(dataDir, "scooters.db");

            // Регистрираме MVC (контролери + Razor views)
            builder.Services.AddControllersWithViews();

            // Сесии — необходими за кошницата
            // AddDistributedMemoryCache — кеш в паметта, който сесията използва за съхранение
            // AddHttpContextAccessor — достъп до HttpContext от услуги (напр. CartService)
            // AddSession — конфигурира самата сесия и нейната бисквитка
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Регистрираме ProductService — lifetime е Scoped (нов обект на всяка заявка)
            builder.Services.AddScoped<ProductService>();
            // ImageUploadService обработва качването на снимки; CartService — кошницата
            builder.Services.AddScoped<ImageUploadService>();
            builder.Services.AddScoped<CartService>();

            // Конфигурираме Entity Framework Core да използва SQLite база данни
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // Регистрираме PasswordHasher за хеширане на пароли на потребители
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            // Конфигурираме автентикация с бисквитки (cookie-based authentication)
            builder.Services
                .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";           // Пренасочване при нужда от вход
                    options.LogoutPath = "/Account/Logout";         // Път за изход
                    options.AccessDeniedPath = "/Home/StatusCode/403";    // При отказан достъп
                    // ExpireTimeSpan — колко дълго остава валиден входът (7 дни)
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                    // SlidingExpiration — активността подновява срока на бисквитката
                    options.SlidingExpiration = true;
                    options.Cookie.HttpOnly = true;
                    options.Cookie.Name = "VoltRide.Auth";
                });

            // Регистрираме авторизация с политики за достъп
            builder.Services.AddAuthorization(options =>
            {
                // Политика за достъп само за администратори
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            });

            // Изграждаме приложението
            var app = builder.Build();

            // Изпълняваме миграции и seed данни при стартиране
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Прилагаме всички чакащи миграции (създаваме/обновяваме таблиците)
                db.Database.Migrate();

                // Зареждаме начални данни ако базата е празна
                DbSeeder.Seed(db);

                // Обновяваме снимките за продукти без ImageUrl (еднократна корекция)
                var imageMap = new Dictionary<string, string>
                {
                    { "Spark Pro 350",   "/images/Бърз скутер.jfif" },
                    { "Thunder Max 500", "/images/Скоростна тротинетка.jfif" },
                    { "Eco Fold 200",    "/images/Ел. Тротинетка.jfif" },
                    { "Volt City 250",   "/images/G2-1200x1200.jpg" }
                };

                // За всеки продукт без снимка, търсим подходяща снимка по името му
                foreach (var product in db.Products.Where(p => p.ImageUrl == null))
                {
                    if (imageMap.TryGetValue(product.Name, out var url))
                    {
                        product.ImageUrl = url;
                    }
                }
                db.SaveChanges();
            }

            // Конфигурираме middleware pipeline (редът е важен!)
            // Всеки app.Use... добавя стъпка в обработката на всяка HTTP заявка.
            // Редът на регистрация определя и реда на изпълнение.

            // В production режим (не Development) се включват обработка на изключения,
            // HSTS и пренасочване към HTTPS
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
                app.UseHttpsRedirection();
            }

            // Разрешаваме достъп до статични файлове (CSS, JS, снимки от wwwroot)
            // Слага се рано — за да не минават статичните файлове през авторизация/сесии
            app.UseStaticFiles();

            // Показваме custom pages за 404, 403 и т.н.
            app.UseStatusCodePagesWithReExecute("/Home/StatusCode/{0}");

            // Активираме маршрутизирането
            // Routing определя кой endpoint (контролер/действие) съвпада със заявката
            app.UseRouting();

            // Активираме сесиите (трябва преди Authentication/Authorization)
            // Сесията трябва да е налична преди автентикацията/авторизацията, за да
            // работи кошницата (CartService), която чете/пише в нея
            app.UseSession();

            // Проверяваме кой е потребителят (автентикация) — трябва да е преди Authorization
            app.UseAuthentication();

            // Проверяваме дали потребителят има право (авторизация)
            app.UseAuthorization();

            // Основен маршрут: /Контролер/Действие/Id
            // По подразбиране отива на Home/Index
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Допълнителен маршрут за RoutingController
            app.MapControllerRoute(
                name: "routing",
                pattern: "{controller=Routing}/{*default}",
                defaults: new { controller = "Routing", action = "Default" });

            // Стартираме приложението
            app.Run();
        }
    }
}

